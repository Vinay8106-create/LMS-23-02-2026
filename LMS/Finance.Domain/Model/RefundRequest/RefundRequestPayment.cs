using Galaxy.Domain.Models;
using System.Collections.ObjectModel;

namespace Finance.Domain
{
    public class RefundRequestPayment : BaseEntity
    {
        public long Id { get; set; }
        public long RefundRequestId { get; set; }
        public decimal RefundAmount { get; set; }
        public int PaymentStatusId { get; set; } 
        public string PaymentStatusValue { get; set; }
        public virtual RefundRequest? RefundRequest { get; set; }
        public virtual ConfigValue? PaymentStatus { get; set; }
        public virtual Collection<RefundRequestPaymentBank>? RefundRequestPaymentBanks { get; set; }

    }

}
