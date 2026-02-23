using Galaxy.Domain.Models;
using LMS.Constants;

namespace Finance.Domain
{
    public class CashCounterStatusHistory : BaseEntity
    {
        public long Id { get; set; }
        public long CashCounterId { get; set; }
        public int CashCounterStatusId { get; set; } = FinanceConstants.CashCounters.Status.Id;
        public string CashCounterStatusValue { get; set; }
        public virtual ConfigValue? CashCounterStatus { get; set; }
        public string ChangedBy { get; set; }
        public virtual User? ChangedByUserFullName { get; set; }
        public DateTime ChangedDate { get; set; }

        public virtual CashCounter? CashCounter { get; set; }

    }
}

