using Common.HttpClient;
using Microsoft.Extensions.DependencyInjection;

namespace LMS.S2SLogic
{
    public static class S2SLog
    {
        public static void RegisterS2SLogic(this IServiceCollection services)
        {
            services.RegisterHttpServiceClient();
            services.AddScoped<IS2SLogic, S2SLogic>();
            services.AddScoped<AdminS2SLogic>();
            services.AddScoped<CustomerS2SLogic>();
            services.AddScoped<OrganizationS2SLogic>();
        }
    }
}
