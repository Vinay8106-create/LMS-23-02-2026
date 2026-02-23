using Finance.Interfaces;
using Master.Application;
using Microsoft.Extensions.DependencyInjection;

namespace Finance.Application
{
    public static class RegisterFinanceIOC
    {
        public static void RegisterFinanceServices(this IServiceCollection services)
        {
            services.AddScoped<ICashCounterService, CashCounterService>();
            services.AddScoped<IDepositBookService, DepositBookService>();
            services.AddScoped<IAssignedCashierService, AssignedCashierService>();
            services.AddScoped<IReceiptHelper, ReceiptHelper>();
            services.AddScoped<IReceiptService, ReceiptService>();
            services.AddScoped<ICreditMemoService, CreditMemoService>();
            services.AddScoped<IAddressService, AddressService>();
            services.AddScoped<FinanceTemplateService>();
            services.AddScoped<IAllocationService, AllocationService>();

            //services.AddScoped<IWorkFlowWrapper, WorkflowWrapper>();
            //services.RegisterBaseAccountsServices();
        }
    }
}
