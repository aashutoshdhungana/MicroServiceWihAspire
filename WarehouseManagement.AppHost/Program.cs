var builder = DistributedApplication.CreateBuilder(args);

var rabbitMQPassword = builder.AddParameter("RabbitMQPassword", true);
var rabbitMQ = builder.AddRabbitMQ("RabbitMQ", password: rabbitMQPassword)
    .WithManagementPlugin()
    .WithDataVolume("rabbitMQVolume");

var password = builder.AddParameter("SqlServerPassword", true);
var sqlServer = builder.AddSqlServer("sql-server", password, port: 1433)
    .WithDataVolume("sql-server-volume");

var inventoryDb = sqlServer.AddDatabase("InventoryDb");
var receivingDb = sqlServer.AddDatabase("ReceivingDb");

builder.AddProject<Projects.ApiGateway>("apigateway", "https")
    .WithExternalHttpEndpoints();

builder.AddProject<Projects.InventoryService_Api>("inventoryservice-api", "http")
    .WithReference(rabbitMQ)
    .WithReference(inventoryDb);

builder.AddProject<Projects.ReceivingService_Api>("receivingservice-api", "http")
    .WithReference(rabbitMQ)
    .WithReference(receivingDb);

builder.Build().Run();
