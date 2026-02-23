using Galaxy.Domain.Models;
using LMS.Constants;

namespace LoanMasterModule.Domain {
    public class LoanApplicationStatusHistory : BaseEntity {
        public long Id { get; set; }
        public long LoanApplicationId { get; set; }
        public int StatusId { get; set; } = LoanApplicationConstants.LoanApplicationConst.ApplicationStatusId;
        public string? StatusValue { get; set; }
        public virtual ConfigValue? Status { get; set; }
        public string? ChangedBy { get; set; }
        public DateTime ChangedDate { get; set; }

        public virtual LoanApplication? LoanApplication { get; set; }
    }
}