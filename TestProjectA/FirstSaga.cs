using MessageContracts;

namespace TestProjectA;

public class FirstSaga : Saga<FirstSagaData>,
    IAmStartedByMessages<StartFirstSaga>,
    IHandleMessages<SharedSagaReply>
{
    protected override void ConfigureHowToFindSaga(SagaPropertyMapper<FirstSagaData> mapper)
    {
        mapper.ConfigureNotFoundHandler<SharedSagaNotFoundHandler<FirstSaga>>();
        mapper.MapSaga(saga => saga.WorkflowId)
            .ToMessage<StartFirstSaga>(message => message.WorkflowId)
            .ToMessage<SharedSagaReply>(message => message.CorrelationToken);
    }

    public Task Handle(StartFirstSaga message, IMessageHandlerContext context)
    {
        Console.WriteLine($"[FirstSaga] Received {nameof(StartFirstSaga)} for workflow {message.WorkflowId}");
        Data.WorkflowId = message.WorkflowId;
        Data.CorrelationToken = Guid.NewGuid();

        if (message.UseReplySaga)
        {
            return context.Send(new StartReplySagaCommand(Data.CorrelationToken));
        }

        return context.Send(new SharedSagaCommand(message.WorkflowId, Data.CorrelationToken));
    }

    public Task Handle(SharedSagaReply message, IMessageHandlerContext context)
    {
        Console.WriteLine($"[FirstSaga] Received {nameof(SharedSagaReply)} for workflow {message.WorkflowId}");
        MarkAsComplete();
        return Task.CompletedTask;
    }
}

public class FirstSagaData : ContainSagaData
{
    public Guid WorkflowId { get; set; }

    public Guid CorrelationToken { get; set; }
}
