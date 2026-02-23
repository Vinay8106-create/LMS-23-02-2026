using Galaxy.Dto;

namespace LMS.Dto
{
    public class CashCounterTimingDto
    {
        public long Id { get; set; }
        public long CashCounterId { get; set; }
        public int DayId { get; set; }
        public string DayValue { get; set; }
        public string? DayDescription { get; set; }
        public DateTime? StartTime { get; set; }
        public DateTime? EndTime { get; set; }
        public DateTime? BreakStartTime { get; set; }
        public DateTime? BreakEndTime { get; set; }
        public bool IsHoliday { get; set; }
        public int Version { get; set; }
        public AppMessage Msg { get; set; } = new AppMessage();
    }


    public class CashCounterTimingSectionDto
    {
        public long CashCounterId { get; set; }
        public List<CashCounterTimingDto> CashCounterTimings { get; set; } = new List<CashCounterTimingDto>();
        public AppMessage Msg { get; set; } = new AppMessage();
    }
}
