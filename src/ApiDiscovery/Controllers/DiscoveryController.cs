using ApiDiscovery.Services;
using Microsoft.AspNetCore.Mvc;

namespace ApiDiscovery.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DiscoveryController : ControllerBase
{
    private readonly IServiceRegistry _registry;

    public DiscoveryController(IServiceRegistry registry)
    {
        _registry = registry;
    }

    [HttpGet]
    public ActionResult<IEnumerable<ServiceInfo>> GetAll()
    {
        return Ok(_registry.GetAllServices());
    }

    [HttpGet("{serviceName}")]
    public ActionResult<ServiceInfo> Get(string serviceName)
    {
        var service = _registry.GetService(serviceName);
        if (service == null)
            return NotFound(new { message = $"Service '{serviceName}' not found" });

        return Ok(service);
    }

    [HttpPost("register")]
    public ActionResult Register([FromBody] ServiceInfo service)
    {
        if (string.IsNullOrEmpty(service.Name))
            return BadRequest(new { message = "Service name is required" });

        _registry.Register(service);
        return Ok(new { message = $"Service '{service.Name}' registered successfully" });
    }

    [HttpDelete("{serviceName}")]
    public ActionResult Deregister(string serviceName)
    {
        var service = _registry.GetService(serviceName);
        if (service == null)
            return NotFound(new { message = $"Service '{serviceName}' not found" });

        _registry.Deregister(serviceName);
        return Ok(new { message = $"Service '{serviceName}' deregistered successfully" });
    }

    [HttpPost("{serviceName}/heartbeat")]
    public ActionResult Heartbeat(string serviceName)
    {
        var service = _registry.GetService(serviceName);
        if (service == null)
            return NotFound(new { message = $"Service '{serviceName}' not found" });

        _registry.Heartbeat(serviceName);
        return Ok(new { message = "Heartbeat received" });
    }
}
