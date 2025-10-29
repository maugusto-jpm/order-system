using Microsoft.EntityFrameworkCore;
using Shared.Messaging;
using Worker.Data;
using Worker.Services;
using DotNetEnv;

// Carrega variáveis do arquivo .env apenas se não estiverem definidas
var envPath = Path.Combine(Directory.GetCurrentDirectory(), "../../.env");
if (File.Exists(envPath))
{
    LoadOptions.NoClobber().Load(envPath);
}

var builder = Host.CreateApplicationBuilder(args);

var dbConnection = builder.Configuration.GetConnectionString("DefaultConnection") ??
                   builder.Configuration["API__DATABASE__CONNECTION"] ??
                   throw new InvalidOperationException("Database connection string is required");

builder.Services.AddDbContext<WorkerDbContext>(opt =>
    opt.UseNpgsql(dbConnection));

if (builder.Environment.IsDevelopment())
{
    var azuriteUrl = builder.Configuration["AZURITE_URL"];
    builder.Services.AddSingleton<IMessageProcessor>(sp => new AzuriteServiceBusProvider(azuriteUrl));
}
else
{
    var serviceBusConnectionString = builder.Configuration["SERVICEBUS_CONNECTIONSTRING"] ??
        throw new InvalidOperationException("SERVICEBUS_CONNECTIONSTRING is required in production");

    builder.Services.AddSingleton<IMessageProcessor>(sp => new AzureServiceBusProvider(serviceBusConnectionString));
}

builder.Services.AddScoped<PedidoMessageProcessor>();
builder.Services.AddHostedService<Worker.PedidoWorker>();

var app = builder.Build();
await app.RunAsync();
