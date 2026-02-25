using Finance.Domain;
using Galaxy.Workflow.Runtime.Domain.Models;
using LMS.Dto;

namespace Finance.Interfaces
{
    public interface ICreditMemoWorkFlowService
    {
        Task<Workflows> InitiateWorkflow(CreditMemo entity);
        Task CompleteWorkFlow(CreditMemo creditMemo, CreditMemoNotes creditMemoNotes);
        Task<AssignedOfficerDetails> SelfAssignCreditMemo(AssignedOfficerDetails assignedOfficerDetails);
        Task<AssignedOfficerDetails> ReAssignCreditMemo(AssignedOfficerDetails assignedOfficerDetails);
        Task<AssignedOfficerSection> GetAllCreditMemoAssignedOfficerHistoryById(long creditMemoId);
        Task InsertCreditMemoStatusHistory(CreditMemo creditMemo);
    }
}
