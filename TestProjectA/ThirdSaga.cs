using MessageContracts;

namespace TestProjectA;

public class ThirdSaga : Saga<ThirdSagaData>,
    IAmStartedByMessages<StartThirdSaga>,
    IHandleMessages<SharedSagaReply>
{
    protected override void ConfigureHowToFindSaga(SagaPropertyMapper<ThirdSagaData> mapper)
    {
        mapper.ConfigureNotFoundHandler<SharedSagaNotFoundHandler<ThirdSaga>>();
        mapper.MapSaga(saga => saga.CorrelationToken)
            .ToMessage<StartThirdSaga>(message => message.CorrelationToken)
            .ToMessage<SharedSagaReply>(message => message.CorrelationToken);
    }

    public Task Handle(StartThirdSaga message, IMessageHandlerContext context)
    {
        Console.WriteLine($"[ThirdSaga] Received {nameof(StartThirdSaga)} for token {message.CorrelationToken}");
        Data.CorrelationToken = message.CorrelationToken;

        if (message.UseReplySaga)
        {
            return context.Send(new StartReplySagaCommand(message.CorrelationToken));
        }

        return context.Send(new SharedSagaCommand(Guid.NewGuid(), message.CorrelationToken));
    }

    public Task Handle(SharedSagaReply message, IMessageHandlerContext context)
    {
        Console.WriteLine($"[ThirdSaga] Received {nameof(SharedSagaReply)} for token {message.CorrelationToken}");
        MarkAsComplete();
        return Task.CompletedTask;
    }
}

public class ThirdSagaData : ContainSagaData
{
    public Guid CorrelationToken { get; set; }
}
