using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Ingenium.Infrastructure.Data;

namespace Ingenium.Infrastructure;

public class IngeniumDbContextFactory : IDesignTimeDbContextFactory<IngeniumDbContext>
{
    public IngeniumDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<IngeniumDbContext>();
        
        // Use your actual connection string here
        var connectionString = "Host=localhost;Database=IngeniumDb;Username=postgres;Password=Omerta0!";

        optionsBuilder.UseNpgsql(connectionString, x => x.UseVector());

        return new IngeniumDbContext(optionsBuilder.Options);
    }
}