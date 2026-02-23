using Galaxy.Dto;

namespace LMS.Dto
{
    public class DepositBookSummaryDenominationDto
    {
        public long Id { get; set; }
        public long DepositBookSummaryId { get; set; }
        public string DenominationId { get; set; }
        public string DenominationValue { get; set; }
        public string denominationDescription { get; set; }
        public int DenominationCount { get; set; }
        public string? denominationSymbol { get; set; }
        public decimal TotalAmount { get; set; }
        public string? ForClosingAmount { get; set; }
        public string? currency { get; set; }
        public int Version { get; set; }
        public AppMessage Msg { get; set; } = new AppMessage();
    }
    public class DepositBookSummaryDenominationsDto
    {
        public List<DepositBookSummaryDenominationDto> Items { get; set; }

        public decimal TotalAmount { get; set; }
        public AppMessage Msg { get; set; } = new AppMessage();
    }
}
