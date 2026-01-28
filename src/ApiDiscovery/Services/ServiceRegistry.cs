using System.Collections.Concurrent;

namespace ApiDiscovery.Services;

public class ServiceInfo
{
    public string Name { get; set; } = string.Empty;
    public string Host { get; set; } = string.Empty;
    public int Port { get; set; }
    public DateTime RegisteredAt { get; set; }
    public DateTime LastHeartbeat { get; set; }
}

public interface IServiceRegistry
{
    void Register(ServiceInfo service);
    void Deregister(string serviceName);
    ServiceInfo? GetService(string serviceName);
    IEnumerable<ServiceInfo> GetAllServices();
    void Heartbeat(string serviceName);
}

public class ServiceRegistry : IServiceRegistry
{
    private readonly ConcurrentDictionary<string, ServiceInfo> _services = new();

    public void Register(ServiceInfo service)
    {
        service.RegisteredAt = DateTime.UtcNow;
        service.LastHeartbeat = DateTime.UtcNow;
        _services.AddOrUpdate(service.Name, service, (_, _) => service);
    }

    public void Deregister(string serviceName)
    {
        _services.TryRemove(serviceName, out _);
    }

    public ServiceInfo? GetService(string serviceName)
    {
        _services.TryGetValue(serviceName, out var service);
        return service;
    }

    public IEnumerable<ServiceInfo> GetAllServices()
    {
        return _services.Values.ToList();
    }

    public void Heartbeat(string serviceName)
    {
        if (_services.TryGetValue(serviceName, out var service))
        {
            service.LastHeartbeat = DateTime.UtcNow;
        }
    }
}
