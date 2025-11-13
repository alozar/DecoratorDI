using Microsoft.Extensions.DependencyInjection;

namespace DecoratorDI;

internal class ApplicationLogic
{
    private readonly IMyService _myService;

    public ApplicationLogic(
        [FromKeyedServices(DecoratorType.Audit)] IMyService myService)
    {
        _myService = myService;
    }

    public void Run()
    {
        _myService.Invoke();
    }
}