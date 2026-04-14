namespace TestProjectA;

public class SharedSagaNotFoundHandler : ISagaNotFoundHandler
{
    public Task Handle(object message, IMessageProcessingContext context)
    {
        Console.WriteLine($"Saga not found for message type: {message.GetType().Name}");
        return Task.CompletedTask;
    }
}
