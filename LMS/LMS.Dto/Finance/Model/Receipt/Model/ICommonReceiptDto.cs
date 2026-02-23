namespace LMS.Dto
{
    public interface ICommonReceiptDto
    {
        public long? CashCounterDepositBookId { get; set; }
        public string? DepositBookNo { get; set; }
        public string? CashierFullName { get; set; }
        public string? CashCounterRefNo { get; set; }
        public long? CashCounterId { get; set; }
        public string? CashierLoginId { get; set; }
        public long? CashierId { get; set; }
        public string? TradingName { get; set; }
        public DateOnly? CommencementDate { get; set; }
        public long CustomerId { get; set; }
        public string CustomerNo { get; set; }
        public string CustomerName { get; set; }
        public string? ReceivedBy { get; set; }
        public string? ReceivedByFullName { get; set; }
        public string? ReceivedBranchValue { get; set; }
        public string? ReceivedBranchDescription { get; set; }
        public string? ReceivedFrom { get; set; }
        public string? ReceiptCurrencyValue { get; set; }
        public bool? IsAmountEditable { get; set; }
    }

    public interface ICommonRemittanceDto
    {
        public string? CustomerName { get; set; }
        public string? CustomerNo { get; set; }
        public long? CustomerId { get; set; }
        public string? ChangeRemittanceRefNo { get; set; }
        public int? Month { get; set; }
        public int? Year { get; set; }
        public string? RemittanceCodeValue { get; set; }
        public decimal? RemittanceAmount { get; set; }
        public decimal? ConversionRate { get; set; }
        public decimal? ConversionAmount { get; set; }
        public decimal? TaxAmount { get; set; }
        public string? RemittanceCurrencyValue { get; set; }
        public string? RemittanceCurrencyDescription { get; set; }
        public string? ReceiptCurrenyValue { get; set; }
        public string? ReceiptCurrenyDescription { get; set; }
        public DateOnly? ConversionDate { get; set; }
    }

    public interface ICommonReceiptDetailDto
    {
        public long? CustomerId { get; set; }
        public string? CustomerNo { get; set; }
        public string? CustomerName { get; set; }
        public decimal? TotalReceiptDetailAmount { get; set; }
        public string? CustomerAccountNo { get; set; }
        public string? ReceiptModeValue { get; set; }
        public decimal? ReceiptAmount { get; set; }
        public string? BankName { get; set; }
        public string? LocationValue { get; set; }
        public string? BankBranchCode { get; set; }
        public string? ChequeNumber { get; set; }
        public DateTime? ChequeDate { get; set; }
        public string? TransactionNumber { get; set; }
        public decimal? CreditMemoAvailableAmount { get; set; }
    }
}
