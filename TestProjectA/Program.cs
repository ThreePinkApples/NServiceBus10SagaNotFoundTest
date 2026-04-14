using TestProjectA;

var endpointConfiguration = new EndpointConfiguration("TestProjectA");
endpointConfiguration.EnableInstallers();
endpointConfiguration.SendFailedMessagesTo("error");
endpointConfiguration.UseSerialization<SystemJsonSerializer>();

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
