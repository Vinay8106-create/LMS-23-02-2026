using Galaxy.Application;
using Galaxy.Workflow.Runtime.Application;
using Galaxy.Workflow.Template.Application;
using Master.Application;

namespace LoanMasterModule.Application
{
    public interface ILoanApplicationUow : IUow, IMasterUow, IWorkflowRuntimeUow, IWorkflowTemplateUow
    {
        ILoanApplicationAssignedOfficerRepo LoanApplicationAssignedOfficerRepo { get; }
        ILoanApplicationRepo LoanApplicationRepo { get; }
        ILoanApplicationEmailHistoryRepo LoanApplicationEmailHistoryRepo { get; }
        ILoanApplicationStatusHistoryRepo LoanApplicationStatusHistoryRepo { get; }
        ILoanApplicationCheckListRepo LoanApplicationCheckListRepo { get; }
        ILoanApplicationDocumentsRepo LoanApplicationDocumentsRepo { get; }
        ILoanApplicationFeesRepo LoanApplicationFeesRepo { get; }
        ILoanApplicationNotesRepo LoanApplicationNotesRepo { get; }


        ILoanApplicantRepo LoanApplicantRepo { get; }
        ILoanApplicantEducationRepo LoanApplicantEducationRepo { get; }
        ILoanApplicantEmploymentRepo LoanApplicantEmploymentRepo { get; }


        ILoanAccountRepo LoanAccountRepo { get; }


        ILoanEducationApplicationDetailRepo LoanEducationApplicationDetailRepo { get; }
        ILoanHousingApplicationDetailRepo LoanHousingApplicationDetailRepo { get; }
        ILoanMedicalApplicationDetailRepo LoanMedicalApplicationDetailRepo { get; }
        ILoanPersonalApplicationDetailRepo LoanPersonalApplicationDetailRepo { get; }
        ILoanVehicleApplicationDetailRepo LoanVehicleApplicationDetailRepo { get; }
        ILoanBusinessApplicationDetailRepo LoanBusinessApplicationDetailRepo { get; }
        ILoanAgricultureApplicationDetailRepo LoanAgricultureApplicationDetailRepo { get; }
    }
}