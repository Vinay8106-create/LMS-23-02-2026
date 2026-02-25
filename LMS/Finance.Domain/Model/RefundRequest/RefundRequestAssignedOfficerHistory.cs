using Galaxy.Domain.Models;
using Galaxy.Workflow.Runtime.Domain.Models;

namespace Finance.Domain
{
    public class RefundRequestAssignedOfficerHistory : BaseEntity
    {
        private Galaxy.Workflow.Runtime.Domain.Models.WorkflowElementStepAssignedHistory latestOfficerHistory;
        private string currentUser;
        public RefundRequestAssignedOfficerHistory()
        {

        }
        public RefundRequestAssignedOfficerHistory(WorkflowElementStepAssignedHistory workflowElementStepAssignedHistory, string currentUser, long id, string statusValue, string branchValue)
        {
            RefundRequestId = id;
            this.latestOfficerHistory = latestOfficerHistory;
            AssignedTo = workflowElementStepAssignedHistory.AssignedTo;
            RefundRequestStatusValue = statusValue;
            AssignedBy = currentUser;
            AssignedDate = workflowElementStepAssignedHistory.AssignedDatetime;
            BranchValue = branchValue;
        }
        public long Id { get; set; }
        public long RefundRequestId { get; set; }
        public string AssignedTo { get; set; }
        public int RefundRequestStatusId { get; set; }
        public string RefundRequestStatusValue { get; set; }
        public string AssignedBy { get; set; }
        public DateTime AssignedDate { get; set; }
        public int BranchId { get; set; }
        public string BranchValue { get; set; }
        public decimal? TatInHours { get; set; }
        public virtual RefundRequest? RefundRequest { get; set; }
        public virtual ConfigValue? RefundRequestStatus { get; set; }
        public virtual ConfigValue? Branch { get; set; }
        public virtual User? AssignedByUser { get; set; }
        public virtual User? AssignedToUser { get; set; }
    }
}
