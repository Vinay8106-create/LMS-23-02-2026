using Galaxy.Domain.Models;

namespace LoanMasterModule.Domain {
    public class LoanApplicationMessage : BaseEntity {
        public long Id { get; set; }
        public long LoanApplicationId { get; set; }
        public int MessageCode { get; set; }
        public string Message { get; set; }
        public char? IgnoreWarning { get; set; }

        public virtual LoanApplication? LoanApplication { get; set; }
    }
}