using Microsoft.EntityFrameworkCore;
using Shared.Messaging;
using Worker.Data;
using Worker.Services;

var builder = Host.CreateApplicationBuilder(args);

var dbConnection = builder.Configuration["API__DATABASE__CONNECTION"];

builder.Services.AddDbContext<WorkerDbContext>(opt =>
    opt.UseNpgsql(dbConnection));

// Configurar mensageria baseado no ambiente
if (builder.Environment.IsDevelopment())
{
    builder.Services.AddSingleton<IMessageProcessor, AzuriteServiceBusProvider>();
}
else
{
    var serviceBusConnectionString = builder.Configuration["SERVICEBUS_CONNECTIONSTRING"];
    builder.Services.AddSingleton<IMessageProcessor>(sp => new AzureServiceBusProvider(serviceBusConnectionString));
}

builder.Services.AddScoped<PedidoMessageProcessor>();
builder.Services.AddHostedService<Worker.PedidoWorker>();

var app = builder.Build();
await app.RunAsync();
