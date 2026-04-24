using Microsoft.EntityFrameworkCore;
using MyPetClinic.Domain.Entities;
using MyPetClinic.Domain.Entities.Agendamentos;

namespace MyPetClinic.Infrastructure.Data;

public class MyPetClinicDbContext : DbContext
{
    public MyPetClinicDbContext(DbContextOptions<MyPetClinicDbContext> options)
        : base(options)
    {
    }

    public DbSet<Pet> Pets { get; set; }
    public DbSet<Agendamento> Agendamentos { get; set; }
}