var builder = DistributedApplication.CreateBuilder(args);

builder.AddProject<Projects.Tanulo2_ApiService>("tanulo2");

builder.Build().Run();
