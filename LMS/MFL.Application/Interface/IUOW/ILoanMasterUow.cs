using Galaxy.Application;
using Galaxy.Workflow.Runtime.Application;
using Galaxy.Workflow.Template.Application;

namespace LoanMasterModule.Application {
    public interface ILoanMasterDraftUow : IUow, IWorkflowRuntimeUow, IWorkflowTemplateUow {
        ILoanMasterCheckListDraftRepo LoanMasterCheckListDraftRepo { get; }
        ILoanMasterDocumentDraftRepo LoanMasterDocumentDraftRepo { get; }
        ILoanMasterDraftAssignedOfficerRepo LoanMasterDraftAssignedOfficerRepo { get; }
        ILoanMasterDraftDetailRepo LoanMasterDraftDetailRepo { get; }
        ILoanMasterDraftNotesRepo LoanMasterDraftNotesRepo { get; }
        ILoanMasterDraftRepo LoanMasterDraftRepo { get; }
        ILoanMasterDraftStatusHistoryRepo LoanMasterDraftStatusHistoryRepo { get; }
        ILoanMasterFeeDraftRepo LoanMasterFeeDraftRepo { get; }
        ILoanMasterAmountTypeDraftRepo LoanMasterAmountTypeDraftRepo { get; }
        ILoanMasterDraftSearchRepo LoanMasterDraftSearchRepo { get; }
        ILoanMasterDraftEmailHistoryRepo LoanMasterDraftEmailHistoryRepo { get; }
        ILoanMasterRepo LoanMasterRepo { get; }
        ILoanMasterSearchRepo LoanMasterSearchRepo { get; }
        ILoanMasterAmountTypeRepo LoanMasterAmountTypeRepo { get; }
        ILoanMasterCheckListRepo LoanMasterCheckListRepo { get; }
        ILoanMasterDetailRepo LoanMasterDetailRepo { get; }
        ILoanMasterDocumentRepo LoanMasterDocumentRepo { get; }
        ILoanMasterFeeRepo LoanMasterFeeRepo { get; }

        // Loan Applications Repositories
        ILoanEligibilityCustomerRepo LoanEligibilityCustomerRepo { get; }
        ILoanEligibilityCheckRepo LoanEligibilityCheckRepo { get; }
        ILoanApplicationSearchRepo LoanApplicationSearchRepo { get; }




    }
}
