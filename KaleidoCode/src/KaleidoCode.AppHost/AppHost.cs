using Aspire.Hosting;

var builder = DistributedApplication.CreateBuilder(args);

var api = builder.AddDotnetProject("api", "../KaleidoCode");

var maf = builder.AddDotnetProject("maf", "../AgentStack");

var graphql = builder.AddDotnetProject("graphql","../GraphQLStack");

var es = builder.AddDotnetProject("es","../OpenSearchStack");

var sk = builder.AddDotnetProject("sk","../SemanticKernelStack");

var km = builder.AddDotnetProject("km","../KernelMemoryStack");

builder.Build().Run();
