using Galaxy.Dto;

namespace LMS.Dto
{
    public class CashCounterDto
    {
        public long Id { get; set; }
        public string CashCounterName { get; set; }
        public string? CashCounterNo { get; set; }
        public string CashCounterRefNo { get; set; }
        public int BranchId { get; set; }
        public string BranchValue { get; set; }
        public string? BranchDescription { get; set; }
        public int StatusId { get; set; }
        public string StatusValue { get; set; }
        public string? StatusDescription { get; set; }
        public DateTime? EffectiveDate { get; set; }
        public string CashcounterCode { get; set; }
        public string? LastReceiptNo { get; set; }
        public string? CurrentAssignedOfficer { get; set; }
        public List<CashCounterTimingDto> OperationHours { get; set; }
        public int Version { get; set; }
        public AppMessage Msg { get; set; } = new AppMessage();
    }

    public class CashCounterOperationHourDto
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


    public class CashCounteroperatonHoursDto
    {
        public long CashCounterId { get; set; }
        public List<CashCounterOperationHourDto> CashCounterTimings { get; set; } = new List<CashCounterOperationHourDto>();
        public AppMessage Msg { get; set; } = new AppMessage();
    }
}