using Galaxy.Dto;

namespace LMS.Dto
{
    public class CreditMemoHeaderInformationDto
    {
        public long Id { get; set; }
        public string? CreditMemoRefNo { get; set; }
        public long CustomerId { get; set; }
        public string CustomerRefNo { get; set; }
        public string CustomerName { get; set; }
        public long RemittanceId { get; set; }
        public long? RemittanceNo { get; set; }
        public DateOnly? CreditMemoDate { get; set; }
        public DateOnly? RemittanceDate { get; set; }
        public decimal? CreditMemoAmount { get; set; }
        public decimal? AvailableAmount { get; set; }
        public decimal? RemittanceAmount { get; set; }
        public decimal? CreditMemoAvailableAmount { get; set; }
        public int? CurrencyId { get; set; }
        public string? CurrencyValue { get; set; }
        public string? CurrencyDescription { get; set; }
        public int? CreditMemoStatusId { get; set; }
        public string? CreditMemoStatusValue { get; set; }
        public string? CreditMemoStatusDescription { get; set; }
        public bool IsReloadParent { get; set; }
        public bool IsReloadStatusPanel { get; set; }
        public bool IsReladAssignedOfficerPanel { get; set; }
        public bool IsReloadEmailHistroyPanel { get; set; }
        public bool IsReloadAccess { get; set; }
        public bool IsReloadReciept { get; set; }
        public bool IsReloadRefund { get; set; }
        public int Version { get; set; }
        public string? CurrentAssignedOfficer { get; set; }
        public AppMessage Msg { get; set; } = new AppMessage();
    }

    public class CreditMemoRefundRequestDto
    {
        public long CreditMemoId { get; set; }
        public long? RefundRequestId { get; set; }
        public string? RefundRequestRefNo { get; set; }
        public DateTime? RefundDate { get; set; }
        public decimal? RefundAmount { get; set; }
        public int? CurrencyId { get; set; }
        public string? CurrencyValue { get; set; }
        public string? CurrencyDescription { get; set; }
        public int? RefundStatusId { get; set; }
        public string? RefundStatusValue { get; set; }
        public string? RefundStatusDescription { get; set; }
        public int Version { get; set; }


    }
    public class CreditMemoRefundRequestsDto
    {
        public List<CreditMemoRefundRequestDto> RefundRequests { get; set; }
        public AppMessage Msg { get; set; } = new AppMessage();
    }
    public class CreditMemoReceiptDto
    {
        public long CreditMemoId { get; set; }
        public long? ReceiptId { get; set; }
        public string? ReceiptRefNo { get; set; }
        public DateOnly? ReceiptDate { get; set; }
        public decimal? ReceiptAmount { get; set; }
        public int? CurrencyId { get; set; }
        public string? CurrencyValue { get; set; }
        public string? CurrencyDescription { get; set; }
        public string? ReceiptStatusId { get; set; }
        public string? ReceiptStatusValue { get; set; }
        public string? ReceiptStatusDescription { get; set; }
        public int Version { get; set; }


    }

    public class CreditMemoReceiptsDto
    {
        public List<CreditMemoReceiptDto> Recipts { get; set; }
        public AppMessage Msg { get; set; } = new AppMessage();

    }

    public class RemittanceCreditMemo
    {
        public int? CurrencyId { get; set; }
        public string? CurrencyValue { get; set; }
        public string? CurrencyDescription { get; set; }
        public string? RemittanceRefNo { get; set; }
        public long? RemittanceNo { get; set; }
        public long? RemittanceId { get; set; }
        public DateOnly? RemittanceDate { get; set; }
        public decimal? RemittanceAmount { get; set; }
        public decimal? RemittanceAvailableAmount { get; set; }
        public AppMessage Msg { get; set; } = new AppMessage();

    }
}
