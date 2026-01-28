.PHONY: build run stop clean logs rebuild test test-direct test-empresa test-cliente test-discovery test-all health

# Build all services
build:
	podman-compose build

# Run all services
run:
	podman-compose up -d

# Run with logs
run-logs:
	podman-compose up

# Stop all services
stop:
	podman-compose down

# Clean up containers and images
clean:
	podman-compose down --rmi all --volumes

# View logs
logs:
	podman-compose logs -f

# Rebuild and run
rebuild: clean build run

# Build individual services
build-gateway:
	podman-compose build apigateway

build-discovery:
	podman-compose build apidiscovery

build-empresa:
	podman-compose build apiempresa

build-cliente:
	podman-compose build apicliente

# Test endpoints via gateway
test:
	@echo "Testing API Gateway endpoints..."
	@echo "\n=== Testing Empresa API via Gateway ==="
	curl -s http://localhost:5050/api/empresa | jq . || echo "Failed to reach empresa API"
	@echo "\n=== Testing Cliente API via Gateway ==="
	curl -s http://localhost:5050/api/cliente | jq . || echo "Failed to reach cliente API"
	@echo "\n=== Testing Discovery API via Gateway ==="
	curl -s http://localhost:5050/api/discovery | jq . || echo "Failed to reach discovery API"

# Test direct access (should be blocked)
test-direct:
	@echo "Testing direct access (should return 403 Forbidden)..."
	@echo "\n=== Direct access to Empresa API ==="
	curl -s http://localhost:8087/api/empresa | jq . || echo "Request blocked or failed"
	@echo "\n=== Direct access to Cliente API ==="
	curl -s http://localhost:8085/api/cliente | jq . || echo "Request blocked or failed"

# Test Empresa API CRUD operations
test-empresa:
	@echo "Testing Empresa API..."
	@echo "\n=== GET all empresas ==="
	curl -s http://localhost:5050/api/empresa | jq . || echo "Failed"
	@echo "\n=== POST create empresa ==="
	curl -s -X POST http://localhost:5050/api/empresa \
		-H "Content-Type: application/json" \
		-d '{"nombre": "Test Empresa", "ruc": "12345678901", "direccion": "Av. Test 123"}' | jq . || echo "Failed"
	@echo "\n=== GET empresa by ID (1) ==="
	curl -s http://localhost:5050/api/empresa/1 | jq . || echo "Failed"
	@echo "\n=== PUT update empresa (1) ==="
	curl -s -X PUT http://localhost:5050/api/empresa/1 \
		-H "Content-Type: application/json" \
		-d '{"nombre": "Empresa Actualizada", "ruc": "98765432101", "direccion": "Av. Updated 456"}' | jq . || echo "Failed"
	@echo "\n=== DELETE empresa (1) ==="
	curl -s -X DELETE http://localhost:5050/api/empresa/1 | jq . || echo "Failed"

# Test Cliente API CRUD operations
test-cliente:
	@echo "Testing Cliente API..."
	@echo "\n=== GET all clientes ==="
	curl -s http://localhost:5050/api/cliente | jq . || echo "Failed"
	@echo "\n=== POST create cliente ==="
	curl -s -X POST http://localhost:5050/api/cliente \
		-H "Content-Type: application/json" \
		-d '{"nombre": "Juan", "apellido": "Perez", "telefono": "987654321"}' | jq . || echo "Failed"
	@echo "\n=== GET cliente by ID (1) ==="
	curl -s http://localhost:5050/api/cliente/1 | jq . || echo "Failed"
	@echo "\n=== PUT update cliente (1) ==="
	curl -s -X PUT http://localhost:5050/api/cliente/1 \
		-H "Content-Type: application/json" \
		-d '{"nombre": "Carlos", "apellido": "Garcia", "telefono": "912345678"}' | jq . || echo "Failed"
	@echo "\n=== DELETE cliente (1) ==="
	curl -s -X DELETE http://localhost:5050/api/cliente/1 | jq . || echo "Failed"

# Test Discovery API operations
test-discovery:
	@echo "Testing Discovery API..."
	@echo "\n=== GET all registered services ==="
	curl -s http://localhost:5050/api/discovery | jq . || echo "Failed"
	@echo "\n=== GET service by name (apiempresa) ==="
	curl -s http://localhost:5050/api/discovery/apiempresa | jq . || echo "Failed"
	@echo "\n=== GET service by name (apicliente) ==="
	curl -s http://localhost:5050/api/discovery/apicliente | jq . || echo "Failed"

# Run all API tests
test-all: test test-empresa test-cliente test-discovery
	@echo "\n=== All tests completed ==="

# Health check
health:
	@echo "Checking service health..."
	@echo "Gateway: $$(curl -s -o /dev/null -w '%{http_code}' http://localhost:5050/api/empresa)"
	@echo "Discovery: $$(curl -s -o /dev/null -w '%{http_code}' http://localhost:5002/swagger/index.html)"
	@echo "Empresa: $$(curl -s -o /dev/null -w '%{http_code}' http://localhost:8087/swagger/index.html)"
	@echo "Cliente: $$(curl -s -o /dev/null -w '%{http_code}' http://localhost:8085/swagger/index.html)"
