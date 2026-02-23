using Galaxy.Domain.Models;

namespace Finance.Domain
{
    public class RefundRequestNotes : BaseEntity
    {
        public long Id { get; set; }
        public long RefundRequestId { get; set; }
        public string Notes { get; set; }
        public int RefundRequestStatusId { get; set; } 
        public string RefundRequestStatusValue { get; set; }
        public string EnteredBy { get; set; }
        public DateTime EnteredDate { get; set; }
        public virtual RefundRequest? RefundRequest { get; set; }
        public virtual User? EnteredByUSer { get; set; }
        public virtual ConfigValue? RefundRequestStatus { get; set; }

    }

}
