using Microsoft.AspNetCore.Mvc;
using OrdersApi.Services;

namespace OrdersApi.Controllers;

[ApiController]
[Route("api/lifetime-demo")]
public class LifetimeDemoController(
    ISingletonDemo singleton1,
    ISingletonDemo singleton2,
    IScopedDemo scoped1,
    IScopedDemo scoped2,
    ITransientDemo transient1,
    ITransientDemo transient2) : ControllerBase
{
    [HttpGet]
    public IActionResult Get()
    {
        return Ok(new
        {
            Singleton = Compare(singleton1, singleton2),
            Scoped = Compare(scoped1, scoped2),
            Transient = Compare(transient1, transient2)
        });
    }

    private static object Compare(ILifetimeDemo a, ILifetimeDemo b) => new
    {
        Instance1Id = a.InstanceId,
        Instance2Id = b.InstanceId,
        SameInstance = a.InstanceId == b.InstanceId,
        ReferenceEquals = ReferenceEquals(a, b)
    };
}
