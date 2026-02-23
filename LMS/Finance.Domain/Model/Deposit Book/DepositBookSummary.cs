using Galaxy.Domain.Models;
using System.Collections.ObjectModel;

namespace Finance.Domain
{
    public class DepositBookSummary : BaseEntity
    {
        public long Id { get; set; }
        public long DepositBookId { get; set; }
        public int ReceiptModeId { get; set; } 
        public string ReceiptModeValue { get; set; }
        public int CurrencyId { get; set; }
        public string CurrencyValue { get; set; }
        public decimal OpeningAmount { get; set; }
        public decimal ClosingAmount { get; set; }
        public decimal ComputedAmount { get; set; }
        public decimal MismatchAmount { get; set; }
        public string? ChequeReconciled { get; set; }
        public decimal CollectedByFinance { get; set; }
        public virtual DepositBook? depositBook { get; set; }
        public virtual ConfigValue? receiptMode { get; set; }
        public virtual ConfigValue? currency { get; set; }
        public virtual Collection<DepositBookSummaryDenomination>? depositBookSummaryDenominations {  get; set; }
        public virtual Collection<DepositBookChequeDetail>? depositBookChequeDetails {  get; set; }
    }
}
