using NServiceBus;
namespace MessageContracts;

public record SharedSagaCommand(Guid WorkflowId, Guid CorrelationToken) : ICommand;

public record StartReplySagaCommand(Guid CorrelationToken) : ICommand;

public record SharedSagaReply(Guid WorkflowId, Guid CorrelationToken) : IMessage;
