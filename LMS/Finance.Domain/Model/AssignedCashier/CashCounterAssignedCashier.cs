using Galaxy.Domain.Models;
using ITGAdmin.Constant.Constants;
using System.Collections.ObjectModel;

namespace Finance.Domain
{
    public class CashCounterAssignedCashier : BaseEntity
    {
        public long Id { get; set; }
        public long CashCounterId { get; set; }
        public string AssignedTo { get; set; }
        public virtual User? AssignedToUser { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public int StatusId { get; set; } = CommonConstants.Status.Id;
        public string StatusValue { get; set; }
        public virtual ConfigValue? Status { get; set; }
        public string? Notes { get; set; }

        public virtual CashCounter? CashCounter { get; set; }
        public virtual ICollection<CashCounterAssignedCashierHistory> CashCounterAssignedCashierHistories { get; set; } = new List<CashCounterAssignedCashierHistory>();
        public virtual ICollection<DepositBook>? DepositBooks { get; set; } = new List<DepositBook>();

    }
}
