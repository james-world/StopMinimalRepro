#:sdk Aspire.AppHost.Sdk@13.2.2

var builder = DistributedApplication.CreateBuilder(args);

// A single Redis container — stays running until stopped.
// Used to verify whether `aspire stop` correctly cleans up containers.
var redis = builder.AddContainer("redis", "redis", "7-alpine")
    .WithEndpoint(targetPort: 6379, name: "tcp", scheme: "tcp");

builder.Build().Run();
