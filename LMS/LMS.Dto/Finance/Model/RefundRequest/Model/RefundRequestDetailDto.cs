using Galaxy.Dto;

namespace LMS.Dto
{
    public class RefundRequestDetailDto
    {
        public long Id { get; set; }
        public long RefundRequestId { get; set; }
        public long CreditMemoId { get; set; }
        public decimal CreditMemoAmount { get; set; }
        public int CurrencyId { get; set; }
        public string CurrencyValue { get; set; }
        public decimal ConversionRate { get; set; }
        public decimal ConversionAmount { get; set; }
        public int ConversionCurrencyId { get; set; }
        public string ConversionCurrencyValue { get; set; }
        public string? Currency { get; set; }
        public string? ConversionCurrency { get; set; }
        public string? CreditMemoRefNo { get; set; }
        public long? RemittanceNo { get; set; }
        public DateOnly? CreditMemoDate { get; set; }
        public decimal AvailableAmount { get; set; }
        public decimal RefundAmount { get; set; }
        public int Version { get; set; }
        public AppMessage Msg { get; set; } = new AppMessage();

    }
    public class RefundRequestDetails
    {
        public List<RefundRequestDetailDto> Items { get; set; } = new List<RefundRequestDetailDto>();
        public decimal TotalRefundAmount { get; set; }
        public AppMessage Msg { get; set; } = new AppMessage();
    }
}
