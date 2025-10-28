var builder = Host.CreateApplicationBuilder(args);
builder.Services.AddHostedService<Worker.WorkerService>();

var host = builder.Build();
host.Run();
