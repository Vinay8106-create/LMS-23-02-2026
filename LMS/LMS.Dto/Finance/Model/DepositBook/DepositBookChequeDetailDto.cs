using Galaxy.Dto;

namespace LMS.Dto
{
    public class DepositBookChequeDetailDto
    {
        public long Id { get; set; }
        public long DepositBookSummaryId { get; set; }
        public string ChequeNo { get; set; }
        public decimal ChequeAmount { get; set; }
        public DateTime IssuedDate { get; set; }
        public string IssuedBankName { get; set; }
        public int LocationId { get; set; }
        public string? LocationValue { get; set; }
        public string LocationDescription { get; set; }
        public string? BranchCode { get; set; }
        public string IsOpeningCheque { get; set; }
        public string CollectedByFinance { get; set; }
        public long? ReceiptDetailId { get; set; }
        public string? currencyValue { get; set; }
        public int Version { get; set; }
        public AppMessage Msg { get; set; } = new AppMessage();
    }
    public class DepositBookChequeDetailsDto
    {
        public List<DepositBookChequeDetailDto> Items { get; set; }
        public AppMessage Msg { get; set; } = new AppMessage();
    }
}
