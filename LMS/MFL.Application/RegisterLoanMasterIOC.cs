using Microsoft.Extensions.DependencyInjection;

namespace LoanMasterModule.Application
{
    public static class RegisterLoanMasterIOC
    {
        public static void RegisterLoanMasterServices(this IServiceCollection services)
        {
            services.AddScoped<ILoanMasterDraftService, LoanMasterDraftService>();
            services.AddScoped<ILoanApplicationsService, LoanApplicationsService>();
            services.AddScoped<ILoanAccountService, LoanAccountService>();
        }
    }
}
