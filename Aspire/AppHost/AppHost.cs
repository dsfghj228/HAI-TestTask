var builder = DistributedApplication.CreateBuilder(args);

var apiService = builder.AddProject<Projects.Back>("back");

builder.AddNpmApp("front", "../../front")
    .WithNpmPackageInstallation()
    .WithReference(apiService)
    .WaitFor(apiService)
    .WithHttpEndpoint(port: 3006);

var app = builder.Build();
app.Run();
