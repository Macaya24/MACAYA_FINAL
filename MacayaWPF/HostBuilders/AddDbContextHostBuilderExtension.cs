using FrameworkDB.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace MacayaWPF.HostBuilders;

public static class AddDbContextHostBuilderExtension
{
    public static IHostBuilder AddDbContext(this IHostBuilder hostBuilder)
    {
        hostBuilder.ConfigureServices((context, services) =>
        {
            var connectionString = context.Configuration.GetConnectionString("DefaultConnection");
            
            services.AddDbContext<MacayaDbContext>(options =>
            {
                options.UseSqlServer(connectionString);
            });

            services.AddSingleton<MacayaDbContextFactory>();
        });

        return hostBuilder;
    }
}
