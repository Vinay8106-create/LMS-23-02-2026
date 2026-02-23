using ITGAcc.Integration.Application;
using ITGAcc.Integration.Infra;
using ITGAccounts.S2SLogic;
using LMS.Utility.Wrapper;
using Microsoft.Extensions.DependencyInjection;

namespace LMS.Utility
{
    public static class RegisterIOCUtility
    {
        public static void RegisterWorkFlowUtilityServices(this IServiceCollection services)
        {
            services.AddScoped<IWorkFlowWrapper, WorkflowWrapper>();
        }
        public static void RegisterRefNoUtilityServices(this IServiceCollection services)
        {
            services.AddScoped<IRefNoWrapper, RefNoWrapper>();
        }
        public static void RegisterLedgerUtilityServices(this IServiceCollection services)
        {
            services.AddScoped<ILedgerWrapper, LedgerWrapper>();
        }
        public static void RegisterBaseLedgerTransactionService(this IServiceCollection services)
        {

            services.AddScoped<IAccountsS2SLogic, AccountsS2SLogic>();
            services.AddScoped<IBaseAccountsUow, BaseAccountsUow>();
            services.AddScoped<IAccBaseLedgerService, AccBaseLedgerService>();
            services.AddScoped<IAccLedgerRepo, AccLedgerRepo>();
            services.AddScoped<IAccBaseLedgerTransactionService, AccBaseLedgerTransactionService>();

        }
    }
}
