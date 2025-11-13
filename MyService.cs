namespace DecoratorDI;

internal class MyService : IMyService
{
    public void Invoke()
    {
        Console.WriteLine("MyService");
    }
}