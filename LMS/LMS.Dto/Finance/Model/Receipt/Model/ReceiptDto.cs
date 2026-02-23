using Galaxy.Dto;

namespace LMS.Dto
{
    public class ReceiptDto : ICommonReceiptDto
    {
        public long Id { get; set; }
        public DateOnly? ReceiptDate { get; set; }
        public decimal? TotalReceiptAmount { get; set; }
        public long? CashCounterDepositBookId { get; set; }
        public long? CashCounterId { get; set; }
        public long? CashierId { get; set; }
        public string? CashCounterRefNo { get; set; }
        public string? DepositBookNo { get; set; }
        public string? CashierLoginId { get; set; }
        public string? CashierFullName { get; set; }
        public string? ReceiptStatusValue { get; set; }
        public string? ReceiptStatusDescription { get; set; }
        public string? ReceiptRefNo { get; set; }
        public string? TradingName { get; set; }
        public DateOnly? CommencementDate { get; set; }
        public long CustomerId { get; set; }
        public string CustomerNo { get; set; }
        public string CustomerName { get; set; }
        public DateOnly? ReceivedDate { get; set; }
        public string? ReceivedFrom { get; set; }
        public string? ReceiptCurrencyValue { get; set; }
        public string? ReceiptCurrencyDescription { get; set; }
        public string? ReceivedBy { get; set; }
        public string? ReceivedByFullName { get; set; }
        public string? ReceivedBranchValue { get; set; }
        public string? ReceivedBranchDescription { get; set; }
        public string? Narration { get; set; }
        public bool? IsAmountEditable { get; set; }
        public int Version { get; set; }
        public string? ClientTimeZone { get; set; }
        public ReceiptScreenAccess ScreenAccess { get; set; } = new ReceiptScreenAccess();
        public AppMessage Msg { get; set; } = new AppMessage() { ErrorMessage = new List<uMessageDto>(), InfoMessage = new uMessageDto() };
    }
    public class DepositBookReceiptDetail
    {
        public long? Id { get; set; }
        public long? CashCounterDepositBookId { get; set; }
        public string? ReceiptRefNo { get; set; }
        public DateOnly? ReceiptDate { get; set; }
        public decimal? TotalReceiptAmount { get; set; }
        public string? ReceiptStatus { get; set; }
        public string? Currency { get; set; }
    }
    public class DepositBookReceiptDetails
    {
        public List<DepositBookReceiptDetail> Items { get; set; } = new List<DepositBookReceiptDetail>();
        public AppMessage Msg { get; set; } = new AppMessage();
    }
    public class ReceiptScreenAccess
    {
        public bool CanCreate { get; set; }
        public bool CanComplete { get; set; }
        public bool CanCancel { get; set; }
        public bool CanEdit { get; set; }
    }
    public class ViewReceiptDto
    {
        public ReceiptDto? Receipt { get; set; }
        public Remittances? Remittances { get; set; }
        public ReceiptDetails? ReceiptDetails { get; set; }
        public AddressDto? Address { get; set; }
    }
}
