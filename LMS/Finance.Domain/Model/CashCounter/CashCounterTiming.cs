using Galaxy.Domain.Models;
using ITGAdmin.Constant.Constants;
using LMS.Constants;

namespace Finance.Domain
{
    public class CashCounterTiming : BaseEntity
    {
        public long Id { get; set; }
        public long CashCounterId { get; set; }
        public int DayId { get; set; } = FinanceConstants.CashCounters.Day.Id;
        public string DayValue { get; set; }
        public virtual ConfigValue? Day { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public DateTime BreakStartTime { get; set; }
        public DateTime BreakEndTime { get; set; }
        public bool IsHoliday { get; set; } = CommonConstants.False;

        public virtual CashCounter? CashCounter { get; set; }
    }
}
