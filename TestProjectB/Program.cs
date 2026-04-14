var endpointConfiguration = new EndpointConfiguration("TestProjectB");
endpointConfiguration.EnableInstallers();
endpointConfiguration.SendFailedMessagesTo("error");
endpointConfiguration.UseSerialization<SystemJsonSerializer>();
endpointConfiguration.UseTransport<LearningTransport>();
endpointConfiguration.UsePersistence<NonDurablePersistence>();

var endpointInstance = await Endpoint.Start(endpointConfiguration);

Console.WriteLine("TestProjectB started. Press Enter to stop endpoint...");
Console.ReadLine();

await endpointInstance.Stop();
