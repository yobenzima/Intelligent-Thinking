using Aspire.Hosting;

using Projects;

var builder = DistributedApplication.CreateBuilder(args);

var tAuditNowApi = builder.AddProject<Projects.AuditNow_Services_API>("auditnow-api");
var tAuditNowWeb = builder.AddProject<Projects.AuditNow_Web>("auditnow-web")
    .WithReference(tAuditNowApi)
    .WaitFor(tAuditNowApi);

builder.Build().Run();
