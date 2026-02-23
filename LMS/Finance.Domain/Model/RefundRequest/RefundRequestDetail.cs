using Galaxy.Domain.Models;

namespace Finance.Domain
{
    public class RefundRequestDetail : BaseEntity
    {
        public long Id { get; set; }
        public long RefundRequestId { get; set; }
        public long? CreditMemoId { get; set; }
        public decimal? CreditMemoAmount { get; set; }
        public int CurrencyId { get; set; } 
        public string CurrencyValue { get; set; }
        public decimal ConversionRate { get; set; }
        public decimal ConversionAmount { get; set; }
        public decimal? AvailableAmount { get; set; }
        public decimal RefundAmount { get; set; }
        public bool IsInwadsOrOutWards { get; set; }
        public virtual CreditMemo? CreditMemo { get; set; }
        public virtual RefundRequest? RefundRequest { get; set; }
        public virtual ConfigValue? Currency { get; set; }

    }

}
