using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace MyPetClinic.Infrastructure.Data;

public class MyPetClinicDbContextFactory
    : IDesignTimeDbContextFactory<MyPetClinicDbContext>
{
    public MyPetClinicDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<MyPetClinicDbContext>();

        optionsBuilder.UseSqlServer(
            "Server=localhost;Database=MyPetClinic;Trusted_Connection=True;TrustServerCertificate=True;"
        );

        return new MyPetClinicDbContext(optionsBuilder.Options);
    }
}