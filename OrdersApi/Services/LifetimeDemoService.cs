namespace OrdersApi.Services;

public interface ILifetimeDemo
{
    Guid InstanceId { get; }
}

public interface ISingletonDemo : ILifetimeDemo { }

public interface IScopedDemo : ILifetimeDemo { }

public interface ITransientDemo : ILifetimeDemo { }

public class LifetimeDemoService : ISingletonDemo, IScopedDemo, ITransientDemo
{
    public Guid InstanceId { get; } = Guid.NewGuid();
}
