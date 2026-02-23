using Galaxy.Dto;

namespace LMS.Dto
{
    public class ChangeRemittanceDto : ICommonRemittanceDto
    {
        public long Id { get; set; }
        public long? ChangeReceiptId { get; set; }
        public long? OriginalReceiptId { get; set; }
        public long? OriginalRemittanceId { get; set; }
        public string? ChangeRemittanceRefNo { get; set; }
        public string? RemittanceCodeValue { get; set; }
        public string? RemittanceCodeDescription { get; set; }
        public long? CustomerId { get; set; }
        public string? CustomerName { get; set; }
        public string? CustomerNo { get; set; }
        public int? Month { get; set; }
        public int? Year { get; set; }
        public string? PolicyNo { get; set; }
        public string? RemittanceStatusValue { get; set; }
        public string? AllocationStatusValue { get; set; }
        public string? RemittanceStatusDescription { get; set; }
        public string? AllocationStatusDescription { get; set; }
        public decimal? RemittanceAmount { get; set; }
        public string? RemittanceCurrencyValue { get; set; }
        public string? RemittanceCurrencyDescription { get; set; }
        public string? ReceiptCurrenyValue { get; set; }
        public string? ReceiptCurrenyDescription { get; set; }
        public decimal? ConversionRate { get; set; }
        public decimal? PolicyAmount { get; set; }
        public decimal? TaxAmount { get; set; }
        public decimal? ConversionAmount { get; set; }
        public long? MovedToAccount { get; set; }
        public long InsurancePolicyId { get; set; }
        //public decimal? InvoiceAmount { get; set; }
        //public string? InvoiceCurrencyValue { get; set; }
        //public string? InvoiceCurrency { get; set; }
        //public string? InvoiceNo { get; set; }
        public string? BouncedChequeNo { get; set; }
        public DateOnly? ConversionDate { get; set; }
        public DDL invoiceItems { get; set; }
        public AppMessage Msg { get; set; } = new AppMessage() { ErrorMessage = new List<uMessageDto>(), InfoMessage = new uMessageDto() };
        public DDL PolicyItems { get; set; }

    }

    public class ChangeRemittances
    {
        public decimal? TotalRemittanceAmount { get; set; }
        public List<ChangeRemittanceDto> Items { get; set; } = new List<ChangeRemittanceDto>();
        public AppMessage Msg { get; set; } = new AppMessage() { ErrorMessage = new List<uMessageDto>(), InfoMessage = new uMessageDto() };
    }
}
