using Galaxy.Domain.Models;
namespace Finance.Domain
{
    public class CashCounterAssignedCashierHistory : BaseEntity
    {
        public long Id { get; set; }
        public long CashCounterAssignedCashierId { get; set; }
        public string AssignedTo { get; set; }
        public virtual User? AssignedToFullName { get; set; } 
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public int StatusId { get; set; }
        public string StatusValue { get; set; }
        public virtual ConfigValue? Status { get; set; }
        public string? Notes { get; set; }
        public string ChangedBy { get; set; }
        public DateTime ChangedDate { get; set; }
        public virtual CashCounterAssignedCashier? CashCounterAssignedCashier { get; set; }
    }
}
