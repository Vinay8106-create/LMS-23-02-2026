namespace Finance.Domain
{
    public class ReceiptSearchViewModel
    {
        public long? ReceiptId { get; set; }
        public string? ReceiptNo { get; set; }
        public string? ReceiptFor { get; set; }
        public string? DepositBookNo { get; set; }
        public string? MemberNo { get; set; }
        public string? ReceiptCurrencyValue { get; set; }
        public string? ReceiptCurrency { get; set; }
        public DateTime? ReceiptDate { get; set; }
        public decimal? TotalReceiptAmount { get; set; }
        public string? ReceiptStatusValue { get; set; }
        public string? ReceiptStatus { get; set; }
        public string? UserLogin { get; set; }
    }
}
