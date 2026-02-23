using Galaxy.Domain.Models;
using ITGAdmin.Constant.Constants;
using LMS.Constants;

namespace Finance.Domain
{
    public class CashCounterAssignedOfficerHistory : BaseEntity
    {
        public long Id { get; set; }
        public long CashCounterId { get; set; }
        public string AssignedOfficer { get; set; }
        public virtual User? AssignedOfficerUser { get; set; }
        public string AssignedBy { get; set; }
        public virtual User? AssignedByUser { get; set; }
        public DateTime AssignedDate { get; set; }
        public int StatusId { get; set; } = FinanceConstants.CashCounters.Status.Id;
        public string StatusValue { get; set; }
        public virtual ConfigValue? Status { get; set; }
        public int BranchId { get; set; } = CommonConstants.Branch.Id;
        public string BranchValue { get; set; }
        public virtual ConfigValue? Branch { get; set; }

        public virtual CashCounter? CashCounter { get; set; }
    }
}