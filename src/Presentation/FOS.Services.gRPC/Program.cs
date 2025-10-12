using FOS.Persistence;
using FOS.Application.UseCases;
using FOS.Services.gRPC;
using FOS.Services.gRPC.Services;

var builder = WebApplication.CreateBuilder(args);

//Dependencias
builder.Services.AddGrpc();
builder.Services.AddGrpcReflection();
builder.Services.AddPersistenceService(builder.Configuration);
builder.Services.AddApplicationServices();
builder.Services.AddPresentationServices();

// Agregar servicios de Controllers
//builder.Services.AddControllers();
//builder.Services.AddEndpointsApiExplorer();
//builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configurar Swagger en desarrollo
//if (app.Environment.IsDevelopment())
//{
//    app.UseSwagger();
//    app.UseSwaggerUI();
//}

app.UseHttpsRedirection();
//app.UseAuthorization();

//app.MapControllers();

app.MapGrpcService<OrderGrpcService>();
app.MapGrpcService<CustomerGrpcService>();
app.MapGet("/", () => "endpoints a través del cliente GRPC");
app.MapGrpcReflectionService();

app.Run();
