
namespace Finance.Domain
{
    public class ChangeReceiptSearchViewModel
    {
        public long? ChangeReceiptId { get; set; }
        public string? ChangeReceiptRefNo { get; set; }
        public string? ReceiptFor { get; set; }
        public string? DepositBookNo { get; set; }
        public string? MemberNo { get; set; }
        public string? ReceiptCurrenyValue { get; set; }
        public string? ReceiptCurrency { get; set; }
        public DateTime? ReceiptDate { get; set; }
        public decimal? TotalReceiptAmount { get; set; }
        public string? ChangeReceiptStatusValue { get; set; }
        public string? ChangeReceiptStatus { get; set; }
        public string? OfficerName { get; set; }
    }
}
