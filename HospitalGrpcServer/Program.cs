
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddGrpc();

var app = builder.Build();

app.MapGrpcService<AppointmentServiceImpl>();
app.MapGet("/", () => "gRPC Server Running");

app.Run();