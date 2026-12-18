using IoTData;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

var app = builder.Build();

Database.Initialize();

app.MapControllers();

app.Run();