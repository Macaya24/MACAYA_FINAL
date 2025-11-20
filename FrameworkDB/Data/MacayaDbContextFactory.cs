using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using System.IO;

namespace FrameworkDB.Data;

public class MacayaDbContextFactory : IDesignTimeDbContextFactory<MacayaDbContext>
{
    public MacayaDbContext CreateDbContext(string[] args)
    {
        var configuration = new ConfigurationBuilder()
            .SetBasePath(Path.Combine(Directory.GetCurrentDirectory(), "../MacayaWPF"))
            .AddJsonFile("appsettings.json")
            .Build();

        var connectionString = configuration.GetConnectionString("DefaultConnection");

        var optionsBuilder = new DbContextOptionsBuilder<MacayaDbContext>();
        optionsBuilder.UseSqlServer(connectionString);

        return new MacayaDbContext(optionsBuilder.Options);
    }
}
