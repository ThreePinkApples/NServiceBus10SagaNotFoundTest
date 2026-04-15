using Microsoft.Extensions.DependencyInjection;
using NServiceBus.Pipeline;
using TestProjectA;

var endpointConfiguration = new EndpointConfiguration("TestProjectA");
endpointConfiguration.EnableInstallers();
endpointConfiguration.SendFailedMessagesTo("error");
endpointConfiguration.UseSerialization<SystemJsonSerializer>();


endpointConfiguration.Pipeline.Register(typeof(CaptureSagasBehavior), "Captures sagas to be activated");
endpointConfiguration.Pipeline.Register(typeof(ThrowIfNoSagaWasActivatedBehavior), "Detects and throw if no saga was found for the given message");

var transport = endpointConfiguration.UseTransport<LearningTransport>();
transport.Routing().RouteToEndpoint(typeof(MessageContracts.SharedSagaCommand), "TestProjectB");
transport.Routing().RouteToEndpoint(typeof(MessageContracts.StartReplySagaCommand), "TestProjectB");

endpointConfiguration.UsePersistence<NonDurablePersistence>();

var endpointInstance = await Endpoint.Start(endpointConfiguration);

Console.WriteLine("TestProjectA CLI started.");
Console.WriteLine("Commands: first, second, third, first-saga, second-saga, third-saga, exit");

while (true)
{
    Console.Write("> ");
    var command = Console.ReadLine()?.Trim().ToLowerInvariant();

    if (command is "exit" or "quit")
    {
        break;
    }

    if (command == "first")
    {
        var workflowId = Guid.NewGuid();
        await endpointInstance.SendLocal(new StartFirstSaga(workflowId));
        Console.WriteLine($"Started FirstSaga for workflow {workflowId}");
        continue;
    }

    if (command == "first-saga")
    {
        var workflowId = Guid.NewGuid();
        await endpointInstance.SendLocal(new StartFirstSaga(workflowId, true));
        Console.WriteLine($"Started FirstSaga via TestProjectB reply saga for workflow {workflowId}");
        continue;
    }

    if (command == "second")
    {
        var workflowId = Guid.NewGuid();
        await endpointInstance.SendLocal(new StartSecondSaga(workflowId));
        Console.WriteLine($"Started SecondSaga for workflow {workflowId}");
        continue;
    }

    if (command == "second-saga")
    {
        var workflowId = Guid.NewGuid();
        await endpointInstance.SendLocal(new StartSecondSaga(workflowId, true));
        Console.WriteLine($"Started SecondSaga via TestProjectB reply saga for workflow {workflowId}");
        continue;
    }

    if (command == "third")
    {
        var correlationToken = Guid.NewGuid();
        await endpointInstance.SendLocal(new StartThirdSaga(correlationToken));
        Console.WriteLine($"Started ThirdSaga for token {correlationToken}");
        continue;
    }

    if (command == "third-saga")
    {
        var correlationToken = Guid.NewGuid();
        await endpointInstance.SendLocal(new StartThirdSaga(correlationToken, true));
        Console.WriteLine($"Started ThirdSaga via TestProjectB reply saga for token {correlationToken}");
        continue;
    }

    Console.WriteLine("Unknown command. Use: first, second, third, first-saga, second-saga, third-saga, exit");
}

await endpointInstance.Stop();

public class CaptureSagasBehavior : Behavior<IInvokeHandlerContext>
{
    public override Task Invoke(IInvokeHandlerContext context, Func<Task> next)
    {
        var sagaProcessingContext = context.Extensions.Get<SagaProcessingContext>();

        if (context.MessageHandler.Instance is Saga)
        {
            sagaProcessingContext.RegisterSaga(context.MessageHandler.HandlerType);
        }

        return next();
    }
}

public class ThrowIfNoSagaWasActivatedBehavior : Behavior<IIncomingLogicalMessageContext>
{
    public override async Task Invoke(IIncomingLogicalMessageContext context, Func<Task> next)
    {
        var sagaProcessingContext = context.Extensions.GetOrCreate<SagaProcessingContext>();

        await next();

        var messageTypeBeingProcessed = context.Message.MessageType.Name;

        if (sagaProcessingContext.Sagas.Values.Any(found => !found))
        {
            throw new Exception($"None of the sagas: {string.Join(", ", sagaProcessingContext.Sagas.Keys.Select(saga => saga.Name))} was activated for message {messageTypeBeingProcessed}");
        }
        else
        {
            Console.WriteLine($"At least one saga was activated for {messageTypeBeingProcessed}");
        }
    }
}