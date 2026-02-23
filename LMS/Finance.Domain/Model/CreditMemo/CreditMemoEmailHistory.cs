using Galaxy.Domain.Models;
using Galaxy.Workflow.Runtime.Domain.Models;

namespace Finance.Domain
{
    public class CreditMemoEmailHistory : BaseEntity
    {
        public CreditMemoEmailHistory() { }
        public CreditMemoEmailHistory(WorkflowElementStepEmailHistory workflowElementStepEmailHistory, string currentUser, long parentId, string statusValue)
        {
            CommunicationTrackingId = workflowElementStepEmailHistory.CommunicationTrackingId;
            SentBy = currentUser;
            SentDate = workflowElementStepEmailHistory.SentDate;
            CreditMemoId = parentId;
        }
        public long Id { get; set; }
        public long CreditMemoId { get; set; }
        public Guid? CommunicationTrackingId { get; set; }
        public string SentBy { get; set; }
        public DateTime? SentDate { get; set; }
        public virtual CreditMemo? CreditMemo { get; set; }
        public virtual CommunicationTracking? CommunicationTracking { get; set; }
        public virtual User? SendUser { get; set; }
    }
}
