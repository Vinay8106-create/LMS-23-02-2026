using Galaxy.Domain.Models;
using LMS.Constants;

namespace LoanMasterModule.Domain {
    public class LoanApplicationAssignedOfficer : BaseEntity {
        public long Id { get; set; }
        public long LoanApplicationId { get; set; }
        public string AssignedToOfficer { get; set; }
        public string AssignedByOfficer { get; set; }
        public DateTime AssignedDate { get; set; }
        public int StatusId { get; set; } = LoanApplicationConstants.LoanApplicationConst.ApplicationStatusId;
        public string StatusValue { get; set; }
        public virtual ConfigValue? Status { get; set; }
        public int BranchId { get; set; } = LoanApplicationConstants.LoanApplicationConst.BranchId;
        public string BranchValue { get; set; }
        public virtual ConfigValue? Branch { get; set; }


        public virtual LoanApplication? LoanApplication { get; set; }

    }
}