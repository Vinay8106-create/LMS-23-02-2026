using Galaxy.Domain.Models;
using ITGAdmin.Constant.Constants;
using LMS.Constants;
using System.Collections.ObjectModel;

namespace Finance.Domain
{
    public class CashCounter : BaseEntity
    {
        public long Id { get; set; }
        public string CashCounterName { get; set; }
        public string? CashCounterNo { get; set; }
        public string CashCounterRefNo { get; set; }
        public string CashCounterCode { get; set; }
        public int BranchId { get; set; } = CommonConstants.Branch.Id;
        public string BranchValue { get; set; }
        public virtual ConfigValue? Branch { get; set; }
        public int StatusId { get; set; } = FinanceConstants.CashCounters.Status.Id;
        public string StatusValue { get; set; }
        public virtual ConfigValue? Status { get; set; }
        public DateTime? EffectiveDate { get; set; }
        public string? LastReceiptNo { get; set; }

        public virtual Collection<CashCounterNotes>? CashCounterNotes { get; set; } = new Collection<CashCounterNotes>();
        public virtual Collection<CashCounterTiming>? CashCounterTimings { get; set; } = new Collection<CashCounterTiming>();
        public virtual Collection<CashCounterStatusHistory>? CashCounterStatusHistories { get; set; } = new Collection<CashCounterStatusHistory>();

        public virtual Collection<CashCounterAssignedCashier>? CashCounterAssignedCashiers { get; set; } = new Collection<CashCounterAssignedCashier>();
        public virtual Collection<CashCounterAssignedOfficerHistory>? CashCounterAssignedOfficerHistories { get; set; } = new Collection<CashCounterAssignedOfficerHistory>();
        public virtual Collection<CashCounterEmailHistory>? CashCounterEmailHistories { get; set; } = new Collection<CashCounterEmailHistory>();

        public virtual Collection<DepositBook>? depositBooks { get; set; } = new Collection<DepositBook>();
    }
}