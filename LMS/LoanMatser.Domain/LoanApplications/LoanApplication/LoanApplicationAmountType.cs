using Galaxy.Domain.Models;

namespace LoanMasterModule.Domain {
    public class LoanApplicationAmountType : BaseEntity {
        public long Id { get; set; }
        public long LoanApplicationId { get; set; }
        public int LoanAmountTypeRefId { get; set; }
        public string LoanAmountTypeRefValue { get; set; } = null!;
        public virtual ConfigValue? LoanAmountTypeRef { get; set; }
        public decimal InterestRate { get; set; }
        public decimal LoanAmount { get; set; }
        public decimal? ExistingLoanAmount { get; set; }
        public decimal? TotalLoanAmount { get; set; }


        public virtual LoanApplication? LoanApplication { get; set; }

        public LoanApplicationAmountType() {
        }
        public LoanApplicationAmountType(LoanMasterAmountType loanMasterAmountType) {
            LoanAmountTypeRefId = loanMasterAmountType.LoanAmountTypeRefId;
            LoanAmountTypeRefValue = loanMasterAmountType.LoanAmountTypeRefValue;
            InterestRate = loanMasterAmountType.InterestRate;
        }
    }
}