using Galaxy.Dto;

namespace LMS.Dto
{
    public class CashCounterEmailHistoryDto
    {
        public long Id { get; set; }
        public long CashCounterId { get; set; }
        public long EmailTrackingId { get; set; }
        public int CashCounterStatusId { get; set; }
        public string CashCounterStatusValue { get; set; }
        public string? CashCounterStatus { get; set; }
        public int Version { get; set; }
        public AppMessage Msg { get; set; } = new AppMessage();
    }

    public class CashCounterEmailHistoriesSectionDto
    {
        public List<CashCounterEmailHistoryDto> CashCounterEmailHistories { get; set; }
        public AppMessage Msg { get; set; } = new AppMessage();
    }
}