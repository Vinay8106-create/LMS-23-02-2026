using Galaxy.Domain.Models;
using System.Collections.ObjectModel;

namespace Finance.Domain
{
    public class DepositBook : BaseEntity
    {
        public long Id { get; set; }
        public string DepositBookNo { get; set; }
        public long CashCounterId { get; set; }
        public long CashCounterAssignedCashierId { get; set; }
        public DateTime EffectiveDate { get; set; }
        public DateTime? OpenTime { get; set; }
        public DateTime? CloseTime { get; set; }
        public int StatusId { get; set; }
        public string StatusValue { get; set; }
        public virtual ConfigValue? Status { get; set; }
        public string? ReconciledBy { get; set; }
        public virtual User? ReconciledByUser { get; set; }
        public DateTime? ReconciledDate { get; set; }
        public virtual CashCounter? CashCounter { get; set; }
        public virtual CashCounterAssignedCashier? cashCounterAssignedCashier { get; set; }
        public virtual Collection<DepositBookEmailHistory>? depositBookEmailHistories { get; set; }
        public virtual Collection<DepositBookSummary>? depositBookSummaries { get; set; }
        public virtual Collection<DepositBookStatusHistory>? depositBookStatusHistories { get; set; }
        public virtual Collection<DepositBookNotes>? depositBookNotess { get; set; }
    }
}
