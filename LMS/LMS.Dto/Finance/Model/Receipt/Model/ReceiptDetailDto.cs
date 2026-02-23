using Galaxy.Dto;

namespace LMS.Dto
{
    public class ReceiptDetailDto : ICommonReceiptDetailDto
    {
        public long Id { get; set; }
        public long? ReceiptId { get; set; }
        public string? ReceiptModeValue { get; set; }
        public string? ReceiptModeDescription { get; set; }
        public string? CustomerNo { get; set; }
        public string? CustomerName { get; set; }
        public decimal? ReceiptAmount { get; set; }
        public long? CustomerId { get; set; }
        public string? CardTypeValue { get; set; }
        public string? CardTypeDescription { get; set; }
        public string? TransactionNumber { get; set; }
        public string? ChequeNumber { get; set; }
        public DateTime? ChequeDate { get; set; }
        public string? BankName { get; set; }
        public string? BankBranchCode { get; set; }
        public string? LocationValue { get; set; }
        public string? LocationDescription { get; set; }
        public string? ReceiptDetailStatusValue { get; set; }
        public string? ReceiptDetailStatusDescription { get; set; }
        public decimal? ReceivedAmount { get; set; }
        public string? CustomerAccountNo { get; set; }
        public decimal? TotalReceiptDetailAmount { get; set; }
        public decimal? CreditMemoAvailableAmount { get; set; }
        public DDL CreditMemosDDL { get; set; }
        public string? Narration { get; set; }
        public AppMessage Msg { get; set; } = new AppMessage();
    }

    public class ReceiptDetails
    {
        public decimal? TotalReceiptDetailAmount { get; set; }
        public List<ReceiptDetailDto> Items { get; set; }
        public AppMessage Msg { get; set; } = new AppMessage();
    }
}
