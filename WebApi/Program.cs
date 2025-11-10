using Application;
using Persistence;
using Shared;
using WebApi.Extensions;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

// Añadimos los servicios de la capa Application
builder.Services.AddApplicationLayer();

// Añadimos los servicios de la capa Infrastructure.Shared
builder.Services.AddSharedInfrastructure(builder.Configuration);

// Añadimos los servicios de la capa Persistence
builder.Services.AddPersistenceInfrastructure(builder.Configuration);

// Añadimos la configuración de versionado de la API
builder.Services.AddApiVersioningExtension();


builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

// Registrar el middleware de manejo de errores personalizado
// a la aplicación para que intercepte las excepciones no controladas
app.UseErrorHandlerMiddleware();
app.MapControllers();

app.Run();
