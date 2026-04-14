using MessageContracts;

namespace TestProjectB;

public class ReplySaga : Saga<ReplySagaData>,
    IAmStartedByMessages<StartReplySagaCommand>,
    IHandleMessages<ContinueReplySagaCommand>
{
    protected override void ConfigureHowToFindSaga(SagaPropertyMapper<ReplySagaData> mapper)
    {
        mapper.MapSaga(saga => saga.CorrelationToken)
            .ToMessage<StartReplySagaCommand>(message => message.CorrelationToken)
            .ToMessage<ContinueReplySagaCommand>(message => message.CorrelationToken);
    }

    public Task Handle(StartReplySagaCommand message, IMessageHandlerContext context)
    {
        Console.WriteLine($"[ReplySaga] Received {nameof(StartReplySagaCommand)} for token {message.CorrelationToken}");
        Data.CorrelationToken = message.CorrelationToken;
        return context.SendLocal(new ContinueReplySagaCommand(message.CorrelationToken));
    }

    public Task Handle(ContinueReplySagaCommand message, IMessageHandlerContext context)
    {
        Console.WriteLine($"[ReplySaga] Received {nameof(ContinueReplySagaCommand)} for token {message.CorrelationToken}");
        MarkAsComplete();
        return ReplyToOriginator(context, new SharedSagaReply(Guid.Empty, message.CorrelationToken));
    }
}

public class ReplySagaData : ContainSagaData
{
    public Guid CorrelationToken { get; set; }
}

public record ContinueReplySagaCommand(Guid CorrelationToken) : ICommand;
