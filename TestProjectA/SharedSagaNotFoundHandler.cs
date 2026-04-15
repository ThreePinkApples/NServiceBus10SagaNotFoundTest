namespace TestProjectA;

public class SharedSagaNotFoundHandler<TSaga> : ISagaNotFoundHandler
{
    public Task Handle(object message, IMessageProcessingContext context)
    {
        context.Extensions.Get<SagaProcessingContext>().MarkAsNotFound<TSaga>();

        Console.WriteLine($"Saga not found for message type: {message.GetType().Name}");
        return Task.CompletedTask;
    }
}

public class SagaProcessingContext
{
    public Dictionary<Type, bool> Sagas = [];

    public void MarkAsNotFound<TSaga>()
    {
        Sagas[typeof(TSaga)] = false;
    }

    public void RegisterSaga(Type sagaType)
    {
        Sagas[sagaType] = true;
    }
}