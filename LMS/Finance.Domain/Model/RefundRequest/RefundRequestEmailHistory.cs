using Galaxy.Domain.Models;
using Galaxy.Workflow.Runtime.Domain.Models;

namespace Finance.Domain
{
    public class RefundRequestEmailHistory : BaseEntity
    {
        public RefundRequestEmailHistory()
        {

        }
        public RefundRequestEmailHistory(WorkflowElementStepEmailHistory workflowElementStepEmailHistory, string currentUser, long parentId)
        {
            CommunicationTrackingId = workflowElementStepEmailHistory.CommunicationTrackingId;
            SentBy = currentUser;
            SentDate = workflowElementStepEmailHistory.SentDate;
            RefundRequestId = parentId;
        }
        public long Id { get; set; }
        public long RefundRequestId { get; set; }
        public Guid? CommunicationTrackingId { get; set; }
        public string SentBy { get; set; }
        public DateTime? SentDate { get; set; }
        public virtual RefundRequest? RefundRequest { get; set; }
        public virtual User? SendUser { get; set; }
        public virtual CommunicationTracking? CommunicationTracking { get; set; }

    }

}
