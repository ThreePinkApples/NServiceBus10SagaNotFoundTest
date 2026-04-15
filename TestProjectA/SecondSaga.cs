using MessageContracts;

namespace TestProjectA;

public class SecondSaga : Saga<SecondSagaData>,
    IAmStartedByMessages<StartSecondSaga>,
    IHandleMessages<SharedSagaReply>
{
    protected override void ConfigureHowToFindSaga(SagaPropertyMapper<SecondSagaData> mapper)
    {
        mapper.ConfigureNotFoundHandler<SharedSagaNotFoundHandler<SecondSaga>>();
        mapper.MapSaga(saga => saga.WorkflowId)
            .ToMessage<StartSecondSaga>(message => message.WorkflowId)
            .ToMessage<SharedSagaReply>(message => message.CorrelationToken);
    }

    public Task Handle(StartSecondSaga message, IMessageHandlerContext context)
    {
        Console.WriteLine($"[SecondSaga] Received {nameof(StartSecondSaga)} for workflow {message.WorkflowId}");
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
        Console.WriteLine($"[SecondSaga] Received {nameof(SharedSagaReply)} for workflow {message.WorkflowId}");
        MarkAsComplete();
        return Task.CompletedTask;
    }
}

public class SecondSagaData : ContainSagaData
{
    public Guid WorkflowId { get; set; }

    public Guid CorrelationToken { get; set; }
}
