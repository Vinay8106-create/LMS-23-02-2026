using Galaxy.Application;
using Master.Application;
using Microsoft.Extensions.DependencyInjection;

namespace Master.Infra
{
    public static class IOC
    {
        public static void RegisterInfra(this IServiceCollection service)
        {
            service.AddScoped<IMasterUow, MasterUow>();
            service.AddScoped<IUow>(x => x.GetRequiredService<IMasterUow>());
        }
    }
}