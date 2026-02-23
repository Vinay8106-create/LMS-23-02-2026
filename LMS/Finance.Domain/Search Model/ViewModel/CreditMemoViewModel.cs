
namespace Finance.Domain
{
    public class CreditMemoViewModel
    {
        public long Id { get; set; }
        public long? RemittanceId { get; set; }
        public string? CustomerName { get; set; }
        public string? CreditMemoRefNo { get; set; }
        public DateOnly? CreditMemoDate { get; set; }
        public decimal? CreditMemoAmount { get; set; }
        public decimal? AvailableAmount { get; set; }
        public string? CurrencyDescription { get; set; }
        public string? CurrencyValue { get; set; }
        public string? CreditMemoStatusDescription { get; set; }
        public string? CreditMemoStatusValue { get; set; }
    }
}
