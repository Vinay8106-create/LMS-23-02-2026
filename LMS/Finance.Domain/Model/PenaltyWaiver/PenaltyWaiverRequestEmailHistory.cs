using Galaxy.Domain.Models;
using Galaxy.Workflow.Runtime.Domain.Models;

namespace Finance.Domain
{
    public class PenaltyWaiverRequestEmailHistory : BaseEntity
    {
        public long Id { get; set; }
        public long PenaltyWaiverRequestId { get; set; }
        public Guid? EmailTrackingId { get; set; }
        public int StatusId { get; set; } 
        public string StatusValue { get; set; }
        public virtual ConfigValue? Status { get; set; }
        public string SentBy { get; set; }
        public DateTime? SentOn { get; set; }

        public virtual PenaltyWaiverRequest PenaltyWaiverRequest { get; set; }
    }
}
