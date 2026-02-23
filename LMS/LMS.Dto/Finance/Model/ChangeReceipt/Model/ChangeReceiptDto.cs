using Galaxy.Dto;

namespace LMS.Dto
{
    public class ChangeReceiptDto : ICommonReceiptDto
    {
        public long Id { get; set; }
        public string? ChangeReceiptRefNo { get; set; }
        public long? OriginalReceiptId { get; set; }
        public string? OriginalReceiptTransactionNo { get; set; }
        public long? CashCounterDepositBookId { get; set; }
        public long? CashierId { get; set; }
        public DateOnly? ReceiptDate { get; set; }
        public string? ChangeReceiptStatusValue { get; set; }
        public long? CashCounterId { get; set; }
        public string? ChangeReceiptStatusDescription { get; set; }
        public string? ReceivedFrom { get; set; }
        public DateOnly? ReceivedDate { get; set; }
        public long? ReversalRequestId { get; set; }
        public long CustomerId { get; set; }
        public decimal? TotalReceiptAmount { get; set; }
        public string? ReceiptCurrencyValue { get; set; }
        public string? ReceiptCurrencyDescription { get; set; }
        public string? DepositBookNo { get; set; }
        public string? CashierFullName { get; set; }
        public string? CashCounterRefNo { get; set; }
        public string? CashierLoginId { get; set; }
        public string? TradingName { get; set; }
        public DateOnly? CommencementDate { get; set; }
        public string CustomerNo { get; set; }
        public string CustomerName { get; set; }
        public string? ReceivedBy { get; set; }
        public string? ReceivedByFullName { get; set; }
        public string? ReceivedBranchValue { get; set; }
        public string? ReceivedBranchDescription { get; set; }
        public bool? IsAmountEditable { get; set; }
        public AppMessage Msg { get; set; } = new AppMessage();
    }

    public class ChangeReceipts
    {
        public List<ChangeReceiptDto> Items { get; set; } = new List<ChangeReceiptDto>();
        public AppMessage Msg { get; set; } = new AppMessage();
    }

    public class ChangeReceiptScreenAccess
    {
        public bool HasFullAccess { get; set; }
        public bool HasRemittanceAction { get; set; }
        public bool HasRemittanceAmountEditable { get; set; }
        public bool HasRemittanceSourceEditable { get; set; }
    }
}
