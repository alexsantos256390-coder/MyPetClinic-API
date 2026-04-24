using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;
using MyPetClinic.Application.UseCases;
using MyPetClinic.Domain.Repositories;
using MyPetClinic.Infrastructure.Repositories;
using MyPetClinic.Infrastructure.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(
            new JsonStringEnumConverter());
    });

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<MyPetClinicDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")
    )
);

// Repositories
builder.Services.AddScoped<IPetRepository, PetRepository>();
builder.Services.AddScoped<IAgendamentoRepository, AgendamentoRepository>();

// UseCases
builder.Services.AddScoped<CriarPetUseCase>();
builder.Services.AddScoped<ListarPetsUseCase>();
builder.Services.AddScoped<DeletarPetUseCase>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();


// ?? AQUI: Middleware global de erro
app.UseMiddleware<ExceptionMiddleware>();


app.MapControllers();

app.Run();