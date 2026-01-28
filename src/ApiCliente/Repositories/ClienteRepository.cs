using System.Collections.Concurrent;
using ApiCliente.Models;

namespace ApiCliente.Repositories;

public interface IClienteRepository
{
    IEnumerable<Cliente> GetAll();
    Cliente? GetById(int id);
    Cliente Create(Cliente cliente);
    Cliente? Update(int id, Cliente cliente);
    bool Delete(int id);
}

public class ClienteRepository : IClienteRepository
{
    private readonly ConcurrentDictionary<int, Cliente> _clientes = new();
    private int _nextId = 1;

    public ClienteRepository()
    {
        // Seed with sample data
        Create(new Cliente { Nombre = "Juan", Apellido = "Pérez", Telefono = "987654321" });
    }

    public IEnumerable<Cliente> GetAll()
    {
        return _clientes.Values.ToList();
    }

    public Cliente? GetById(int id)
    {
        _clientes.TryGetValue(id, out var cliente);
        return cliente;
    }

    public Cliente Create(Cliente cliente)
    {
        cliente.Id = Interlocked.Increment(ref _nextId) - 1;
        _clientes.TryAdd(cliente.Id, cliente);
        return cliente;
    }

    public Cliente? Update(int id, Cliente cliente)
    {
        if (!_clientes.ContainsKey(id))
            return null;

        cliente.Id = id;
        _clientes[id] = cliente;
        return cliente;
    }

    public bool Delete(int id)
    {
        return _clientes.TryRemove(id, out _);
    }
}
