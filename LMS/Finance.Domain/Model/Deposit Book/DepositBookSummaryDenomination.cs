using Galaxy.Domain.Models;

namespace Finance.Domain
{
    public class DepositBookSummaryDenomination  : BaseEntity
    {
        public long Id { get; set; }
        public long DepositBookSummaryId { get; set; }
        public int DenominationId { get; set; }
        public string DenominationValue { get; set; }
        public int DenominationCount { get; set; }
        public decimal TotalAmount { get; set; }
        public string? ForClosingAmount { get; set; }
        public virtual DepositBookSummary? DepositBookSummary { get; set; }
        public virtual ConfigValue? denomination { get; set; }
    }
}
