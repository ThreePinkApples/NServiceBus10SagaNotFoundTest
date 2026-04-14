using MessageContracts;

namespace TestProjectB;

public class SharedSagaCommandHandler : IHandleMessages<SharedSagaCommand>
{
    public Task Handle(SharedSagaCommand message, IMessageHandlerContext context)
    {
        Console.WriteLine($"[SharedSagaCommandHandler] Received {nameof(SharedSagaCommand)} for workflow {message.WorkflowId}, token {message.CorrelationToken}");
        return context.Reply(new SharedSagaReply(message.WorkflowId, message.CorrelationToken));
    }
}
