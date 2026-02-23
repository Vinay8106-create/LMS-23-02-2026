using Galaxy.Domain.Models;

namespace Finance.Domain
{
    public class RefundRequestStatusHistory : BaseEntity
    {
        public long Id { get; set; }
        public long RefundRequestId { get; set; }
        public int RefundRequestStatusId { get; set; }
        public string RefundRequestStatusValue { get; set; } 
        public string ChangedBy { get; set; }
        public DateTime ChangedDate { get; set; }
        public decimal? TatInHours { get; set; }
        public virtual RefundRequest? RefundRequest { get; set; }
        public virtual ConfigValue? RefundRequestStatus { get; set; }
        public virtual User? ChangedUser { get; set; }

    }

}
