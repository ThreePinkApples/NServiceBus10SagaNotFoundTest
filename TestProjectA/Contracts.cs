namespace TestProjectA;

public record StartFirstSaga(Guid WorkflowId, bool UseReplySaga = false) : ICommand;

public record StartSecondSaga(Guid WorkflowId, bool UseReplySaga = false) : ICommand;

public record StartThirdSaga(Guid CorrelationToken, bool UseReplySaga = false) : ICommand;
