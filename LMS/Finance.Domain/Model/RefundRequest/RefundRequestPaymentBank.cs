using Galaxy.Domain.Models;

namespace Finance.Domain
{
    public class RefundRequestPaymentBank : BaseEntity
    {
        public long Id { get; set; }
        public long RefundRequestPaymentId { get; set; }
        public long FromBankId { get; set; }
        public long ToBankId { get; set; }
        public bool IsInOrOutward   { get; set; }
        public int PaymentModeId { get; set; } 
        public string PaymentModeValue { get; set; }
        public string? CheckNo { get; set; }
        public decimal RefundAmount { get; set; }
        public int StatusId { get; set; } 
        public string StatusValue { get; set; }
        public virtual RefundRequestPayment? RefundRequestPayment { get; set; }
        public virtual ConfigValue? PaymentMode { get; set; }
        public virtual ConfigValue? Status { get; set; }

    }

}
