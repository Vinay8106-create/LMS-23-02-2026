using Galaxy.Domain.Models;
using Galaxy.Workflow.Runtime.Domain.Models;
using LMS.Constants;

namespace Finance.Domain
{
    public class CreditMemoAssignedOfficerHistory : BaseEntity
    {
        public CreditMemoAssignedOfficerHistory() { }

        public CreditMemoAssignedOfficerHistory(WorkflowElementStepAssignedHistory workflowElementStepAssignedHistory, string userloginId, long ParentId, string statusValue)
        {
            CreditMemoId = ParentId;
            AssignedTo = workflowElementStepAssignedHistory.AssignedTo;
            CreditMemoStatusValue = statusValue;
            AssignedBy = userloginId;
            AssignedDate = workflowElementStepAssignedHistory.AssignedDatetime;

        }
        public long Id { get; set; }
        public long CreditMemoId { get; set; }
        public string AssignedTo { get; set; }
        public int CreditMemoStatusId { get; set; } = FinanceConstants.CreditMemoConstant.Status.Id;
        public string CreditMemoStatusValue { get; set; }
        public string AssignedBy { get; set; }
        public DateTime AssignedDate { get; set; }
        public int BranchId { get; set; }
        public string? BranchValue { get; set; }
        public decimal? TatInHours { get; set; }
        public virtual CreditMemo? CreditMemo { get; set; }
        public virtual ConfigValue? CreditMemoStatus { get; set; }
        public virtual User? AssignedUser { get; set; }
        public virtual ConfigValue? Branch { get; set; }
    }
}
