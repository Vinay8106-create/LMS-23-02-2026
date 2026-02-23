using Galaxy.Dto;

namespace LMS.Dto
{
    public class RemittanceDto : ICommonRemittanceDto
    {
        public long Id { get; set; }
        public long ReceiptId { get; set; }
        public long? LoanAccountId { get; set; }
        public long? LoanApplicationId { get; set; }
        public string? ReceiptRefNo { get; set; }
        public string? RemittanceRefNo { get; set; }
        public long? CustomerId { get; set; }
        public string? RemittanceCodeValue { get; set; }
        public string? CustomerName { get; set; }
        public string? CustomerNo { get; set; }
        public string? RemittanceCodeDescription { get; set; }
        public decimal? TaxAmount { get; set; }
        public int? Month { get; set; }
        public int? Year { get; set; }
        public decimal? RemittanceAmount { get; set; }
        public string? RemittanceCurrencyValue { get; set; }
        public string? RemittanceCurrencyDescription { get; set; }
        public decimal? ConversionRate { get; set; }
        public decimal? ConversionAmount { get; set; }
        public string? RemittanceStatusValue { get; set; }
        public string? RemittanceStatusDescription { get; set; }
        public string? AllocationStatusValue { get; set; }
        public string? AllocationStatusDescription { get; set; }
        public string? ReceiptCurrenyValue { get; set; }
        public string? ReceiptCurrenyDescription { get; set; }
        public string? Narration { get; set; }
        public bool CanEditRemittance { get; set; }
        public DateOnly? ConversionDate { get; set; }
        public string? ChangeRemittanceRefNo { get; set; }
        public AppMessage Msg { get; set; } = new AppMessage() { ErrorMessage = new List<uMessageDto>(), InfoMessage = new uMessageDto() };
    }
    public class Remittances
    {
        public decimal? TotalRemittanceAmount { get; set; }
        public List<RemittanceDto> Items { get; set; } = [];
        public AppMessage Msg { get; set; } = new AppMessage();
    }

    public class RemittanceConversionRateResponse
    {
        public decimal ConversionRate { get; set; }
        public DateOnly? ConversionDate { get; set; }
    }
}
