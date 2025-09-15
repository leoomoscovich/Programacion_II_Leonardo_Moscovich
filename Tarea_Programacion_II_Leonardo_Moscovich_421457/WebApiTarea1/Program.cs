using Negocio.Core.services; // iFacturaService, IPersonaService, FacturaService, PersonaService (en Negocio.Core)
using Tarea_Programacion_II_Leonardo_Moscovich_421457.Data; // iPersonaRepository, iFacturaRepository, iArticuloRepository, repos concretos

var builder = WebApplication.CreateBuilder(args);

// Controllers y Swagger
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();



// Repositorios (del proyecto anterior)
builder.Services.AddScoped<iPersonaRepository, PersonaRepository>();
builder.Services.AddScoped<iFacturaRepository, FacturaRepository>();
builder.Services.AddScoped<iArticuloRepository, ArticuloRepository>();

// Servicios (de Negocio.Core)
builder.Services.AddScoped<IPersonaService, PersonaService>();
builder.Services.AddScoped<iFacturaService, FacturaService>();


var app = builder.Build();


if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization(); 

app.MapControllers();

app.Run();

