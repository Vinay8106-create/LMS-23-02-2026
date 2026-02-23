using Finance.Interfaces;
using Galaxy.Application;
using Galaxy.Workflow.Runtime.Application;
using Galaxy.Workflow.Template.Application;
using ITGAcc.Integration.Application;
using ITGAcc.Integration.Infra;
using Lms.WorkFlow;
using Microsoft.Extensions.DependencyInjection;

namespace Finance.Infra
{
    public static class IOC
    {
        public static void RegisterFinanceInfra(this IServiceCollection service)
        {
            service.AddScoped<FinanceUow>();
            service.AddScoped<IFinanceUow>(x => x.GetRequiredService<FinanceUow>());
            service.AddScoped<IUow>(x => x.GetRequiredService<FinanceUow>());
        }
        public static void RegisterDependentInfra(this IServiceCollection service)
        {
            service.AddScoped<IBaseAccountsUow, BaseAccountsUow>();
            service.AddScoped<ApplicationWorkflowUow>();
            service.AddScoped<IWorkflowTemplateUow>(x => x.GetRequiredService<ApplicationWorkflowUow>());
            service.AddScoped<IWorkflowRuntimeUow>(x => x.GetRequiredService<ApplicationWorkflowUow>());
            //service.AddScoped<IWorkFlowWrapper, WorkflowWrapper>();
            //service.AddScoped<IRefNoWrapper, RefNoWrapper>();
        }
    }
}