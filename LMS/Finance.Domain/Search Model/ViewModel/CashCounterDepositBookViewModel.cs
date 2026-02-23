namespace Finance.Domain
{
    public class CashCounterDepositBookViewModel
    {
        public long? Id { get; set; }
        public long? CashCounterId { get; set; }
        public string? DepositBookNo { get; set; }
        public string? CashierName { get; set; }
        public DateTime EffectiveDate { get; set; }
        public decimal TotalReceiptAmount { get; set; }
        public int? TotalReceiptCount { get; set; }
        public string? StatusValue { get; set; }
        public string? StatusDescription { get; set; }
        public string? ReceiptStatusValue { get; set; }
    }
}
