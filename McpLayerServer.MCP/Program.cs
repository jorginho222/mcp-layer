using McpLayerServer.Application;
using McpLayerServer.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddSingleton<IGetBeerRepository, GetBeerRepository>();
builder.Services.AddSingleton<GetBeerUseCase>();

// Typed HttpClients: these repositories are transient, so their consumers must not be singletons.
builder.Services.AddHttpClient<IGetRepository<PostDto>, PostRepository>();
builder.Services.AddTransient<GetPostUseCase>();
builder.Services.AddHttpClient<IGetRepository<QuotationDTO>, QuotationRepository>();
builder.Services.AddTransient<GetQuotationUseCase>();
builder.Services.AddHttpClient<IGetRepository<PolicyDTO>, PolicyRepository>();
builder.Services.AddTransient<GetPolicyUseCase>();

builder.Services.AddSingleton<IGetRepository<ProductDTO>, ProductRepository>();
builder.Services.AddSingleton<ISaveRepository<ProductDTO>, ProductRepository>();
builder.Services.AddSingleton<GetProductUseCase>();
builder.Services.AddSingleton<AddProductUseCase>();

// Configure all logs to go to stderr (stdout is used for the MCP protocol messages).
builder.Logging.AddConsole(o => o.LogToStandardErrorThreshold = LogLevel.Trace);

// Add the MCP services: the transport to use (stdio) and the tools to register.
builder.Services
    .AddMcpServer()
    .WithStdioServerTransport()
    .WithTools<RandomNumberTools>()
    .WithTools<BeerTools>()
    .WithTools<PostsTool>()
    .WithTools<ProductTools>()
    .WithTools<QuotationTools>()
    .WithTools<PolicyTools>();

await builder.Build().RunAsync();
