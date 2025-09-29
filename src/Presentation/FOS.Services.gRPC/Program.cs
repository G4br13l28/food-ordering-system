using FOS.Persistence;
using FOS.Application.UseCases;

var builder = WebApplication.CreateBuilder(args);

//Dependencias
builder.Services.AddPersistenceService(builder.Configuration);
builder.Services.AddApplicationServices();

var app = builder.Build();

app.MapGet("/", () => "Hello World!");

app.Run();
