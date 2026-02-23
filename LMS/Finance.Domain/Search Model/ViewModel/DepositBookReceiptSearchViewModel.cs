

namespace Finance.Domain
{
    public class DepositBookReceiptSearchViewModel
    {
        public long? ReceiptId { get; set; }
        public long? CashCounterDepositBookId { get; set; }
        public string? ReceiptNo { get; set; }
        public string? ReceiptCurrencyValue { get; set; }
        public string? ReceiptCurrency { get; set; }
        public DateTime? ReceiptDate { get; set; }
        public decimal? TotalReceiptAmount { get; set; }
        public string? ReceiptStatusValue { get; set; }
        public string? ReceiptStatus { get; set; }
    }
}
