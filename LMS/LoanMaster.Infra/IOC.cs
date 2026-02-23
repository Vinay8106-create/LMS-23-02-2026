using Galaxy.Application;
using Galaxy.Workflow.Runtime.Application;
using Galaxy.Workflow.Template.Application;
using LMS.Utility;
using LMS.Utility.Wrapper;
using LoanMasterModule.Application;
using Master.Application;
using Microsoft.Extensions.DependencyInjection;

namespace LoanMasterModule.Infra {
    public static class IOC {
        public static void RegisterLoanMasterInfra(this IServiceCollection service) {
            service.AddScoped<LoanMasterDraftUow>();
            service.AddScoped<ILoanMasterDraftUow>(x => x.GetRequiredService<LoanMasterDraftUow>());
            service.AddScoped<IUow>(x => x.GetRequiredService<LoanMasterDraftUow>());
            service.AddScoped<IWorkflowTemplateUow>(x => x.GetRequiredService<ILoanMasterDraftUow>());
            service.AddScoped<IWorkflowRuntimeUow>(x => x.GetRequiredService<ILoanMasterDraftUow>());
            service.AddScoped<IWorkFlowWrapper, WorkflowWrapper>();
            service.AddScoped<LoanApplicationUow>();
            service.AddScoped<ILoanApplicationUow>(x => x.GetRequiredService<LoanApplicationUow>());
            service.AddScoped<IUow>(x => x.GetRequiredService<LoanApplicationUow>());
            service.AddScoped<IWorkflowTemplateUow>(x => x.GetRequiredService<ILoanApplicationUow>());
            service.AddScoped<IWorkflowRuntimeUow>(x => x.GetRequiredService<ILoanApplicationUow>());
            service.AddScoped<IWorkFlowWrapper, WorkflowWrapper>();
            service.AddScoped<IMasterUow>(x => x.GetRequiredService<ILoanApplicationUow>());
        }
    }
}

