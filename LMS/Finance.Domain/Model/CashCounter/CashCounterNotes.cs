using Galaxy.Domain.Models;
using LMS.Constants;

namespace Finance.Domain
{
    public class CashCounterNotes : BaseEntity
    {
        public long Id { get; set; }
        public long CashCounterId { get; set; }
        public string Notes { get; set; }
        public int StatusId { get; set; } = FinanceConstants.CashCounters.Status.Id;
        public string StatusValue { get; set; }
        public virtual ConfigValue? Status { get; set; }
        public string EnteredBy { get; set; }
        public virtual User? EnteredByUserFullName { get; set; }
        public DateTime EnteredDate { get; set; }

        public virtual CashCounter? CashCounter { get; set; }
    }

}

