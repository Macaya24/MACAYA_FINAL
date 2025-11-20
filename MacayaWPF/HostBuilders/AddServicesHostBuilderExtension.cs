using FrameworkDB.Commands;
using FrameworkDB.Queries;
using MacayaWPF.Stores;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace MacayaWPF.HostBuilders;

public static class AddServicesHostBuilderExtension
{
    public static IHostBuilder AddServices(this IHostBuilder hostBuilder)
    {
        hostBuilder.ConfigureServices((context, services) =>
        {
            services.AddSingleton<SmartPhoneStore>();
            
            services.AddTransient<CreateSmartPhoneCommandHandler>();
            services.AddTransient<UpdateSmartPhoneCommandHandler>();
            services.AddTransient<DeleteSmartPhoneCommandHandler>();
            services.AddTransient<GetAllSmartPhonesQueryHandler>();
            services.AddTransient<GetSmartPhoneByIdQueryHandler>();
        });

        return hostBuilder;
    }
}
