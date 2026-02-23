using Galaxy.Dto;

namespace LMS.Dto
{
    public class ChangeReceiptDetailDto : ICommonReceiptDetailDto
    {
        public long Id { get; set; }
        public long? ChangeReceiptId { get; set; }
        public long? OriginalReceiptId { get; set; }
        public long? OriginalReceiptDetailId { get; set; }
        public string? ReceiptModeValue { get; set; }
        public string? ReceiptModeDescription { get; set; }
        public decimal? ReceiptAmount { get; set; }
        public string? BankName { get; set; }
        public int? LocationId { get; set; }
        public string? LocationValue { get; set; }
        public string? LocationDescription { get; set; }
        public string? BankBranchCode { get; set; }
        public string? ChequeNumber { get; set; }
        public DateTime? ChequeDate { get; set; }
        public string? TransactionNumber { get; set; }
        public string? CardTypeValue { get; set; }
        public string? CardTypeDescription { get; set; }
        public string? ReceiptDetailStatusValue { get; set; }
        public string? ReceiptDetailStatusDescription { get; set; }
        public decimal? ChequeBounceCharge { get; set; }
        public decimal? ReceivedAmount { get; set; }
        public long? EmployerId { get; set; }
        public long? CustomerId { get; set; }
        public string? EmployerRefNo { get; set; }
        public string? EmployerName { get; set; }
        public string? CustomerNo { get; set; }
        public string? CustomerName { get; set; }
        public decimal? TotalReceiptDetailAmount { get; set; }
        public string? CustomerAccountNo { get; set; }
        public string? EmployementModeValue { get; set; }
        public string? EmployementModeDescription { get; set; }
        public DateOnly? EmployerStartDate { get; set; }
        public decimal? CreditMemoAvailableAmount { get; set; }
        public AppMessage Msg { get; set; } = new AppMessage();
    }

    public class ChangeReceiptDetails
    {
        public decimal? TotalReceiptDetailAmount { get; set; }
        public List<ChangeReceiptDetailDto> Items { get; set; } = new List<ChangeReceiptDetailDto>();
        public AppMessage Msg { get; set; } = new AppMessage();
    }
}
