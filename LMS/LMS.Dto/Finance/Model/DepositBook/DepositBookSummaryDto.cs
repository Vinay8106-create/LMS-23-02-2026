using Galaxy.Dto;

namespace LMS.Dto
{
    public class DepositBookSummaryDto
    {
        public long Id { get; set; }
        public long DepositBookId { get; set; }
        public int ReceiptModeId { get; set; }
        public string ReceiptModeValue { get; set; }
        public string receiptModeDescription { get; set; }
        public int CurrencyId { get; set; }
        public string CurrencyValue { get; set; }
        public string currencyDescription { get; set; }
        public decimal OpeningAmount { get; set; }
        public decimal ClosingAmount { get; set; }
        public decimal ComputedAmount { get; set; }
        public decimal MismatchAmount { get; set; }
        public string? ChequeReconciled { get; set; }
        public decimal CollectedByFinance { get; set; }
        public AppMessage Msg { get; set; } = new AppMessage();
    }

    public class DepositBookSummaryRequestDto
    {
        public long Id { get; set; }
        public long DepositBookId { get; set; }
        public string ReceiptModeValue { get; set; }
        public string CurrencyValue { get; set; }
        public decimal ReceiptAmount { get; set; }
        public string ChequeNo { get; set; }
        public decimal ChequeAmount { get; set; }
        public DateTime ChequeDate { get; set; }
        public string BankName { get; set; }
        public string? LocationValue { get; set; }
        public string? BranchCode { get; set; }
        public string? LoggedInUserId { get; set; }
        public long? ReceiptDetailId { get; set; }
        public int Version { get; set; }
        public AppMessage Msg { get; set; } = new AppMessage();
    }

    public class DepositBookSummaries
    {
        public List<DepositBookSummaryDto> Items { get; set; }
        public AppMessage Msg { get; set; } = new AppMessage();
    }
}
