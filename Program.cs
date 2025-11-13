using DecoratorDI;
using Microsoft.Extensions.DependencyInjection;

var services = new ServiceCollection();
services.AddKeyedTransient<IMyService, MyService>(DecoratorType.None);
services.AddKeyedTransient<IMyService, MyAuditService>(DecoratorType.Audit);

services.AddTransient<ApplicationLogic>();

using ServiceProvider serviceProvider =
    services.BuildServiceProvider();
ApplicationLogic appLogic =
    serviceProvider.GetRequiredService<ApplicationLogic>();
appLogic.Run();