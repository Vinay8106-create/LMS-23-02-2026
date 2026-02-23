using Galaxy.Domain.Models;

namespace Finance.Domain
{
    public class CashCounterEmailHistory : BaseEntity
    {
        public long Id { get; set; }
        public long CashCounterId { get; set; }
        public Guid? CommunicationTrackingId { get; set; }
        public string SentBy { get; set; }
        public DateTime SentDate { get; set; }

        public virtual CashCounter? CashCounter { get; set; } 

    }
}