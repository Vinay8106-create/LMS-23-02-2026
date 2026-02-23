using Galaxy.Domain.Models;
using Galaxy.Workflow.Runtime.Domain.Models;

namespace Finance.Domain
{
    public class DepositBookEmailHistory : BaseEntity
    {
        public DepositBookEmailHistory() { }

        public DepositBookEmailHistory(CommunicationTracking communicationTracking,string currentUser, long parentId, string statusValue)
        {
            CommunicationTrackingId = communicationTracking.Id;
            SentBy = currentUser;
            SentDate = communicationTracking.SentDate ?? DateTime.UtcNow;
            StatusValue = statusValue;
            DepositBookId = parentId;
        }
        public long Id { get; set; }
        public long DepositBookId { get; set; }
        public Guid CommunicationTrackingId { get; set; }
        public int StatusId { get; set; }
        public string StatusValue { get; set; }
        public string SentBy { get; set; } 
        public DateTime? SentDate { get; set; }
        public virtual ConfigValue? status { get; set; }
        public virtual DepositBook? depositBook { get; set; }
        public virtual User? SendUser { get; set; }
    }
}
