using Microsoft.Extensions.DependencyInjection;

namespace DecoratorDI;

internal class MyAuditService : IMyService
{
    private readonly IMyService _myService;

    public MyAuditService(
        [FromKeyedServices(DecoratorType.None)] IMyService myService)
    {
        _myService = myService;
    }

    public void Invoke()
    {
        Console.WriteLine("MyAuditService start");
        _myService.Invoke();
        Console.WriteLine("MyAuditService end");
    }
}