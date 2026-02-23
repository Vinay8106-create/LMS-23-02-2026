using Galaxy.Dto;

namespace LMS.Dto
{
    public class CashCounterHeaderDto
    {
        public long Id { get; set; }
        public string CashCounterName { get; set; }
        public string? CashCounterNo { get; set; }
        public string CashCounterRefNo { get; set; }
        public string? Branch { get; set; }
        public string? BranchValue { get; set; }
        public string StatusValue { get; set; }
        public string? Status { get; set; }
        public DateTime EffectiveDate { get; set; }
        public string CashcounterCode { get; set; }
        public AppMessage Msg { get; set; } = new AppMessage();
    }
}
