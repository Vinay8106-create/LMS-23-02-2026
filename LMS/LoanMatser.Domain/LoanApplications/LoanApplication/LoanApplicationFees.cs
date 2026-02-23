using Galaxy.Domain.Models;

namespace LoanMasterModule.Domain {
    public class LoanApplicationFees : BaseEntity {
        public long Id { get; set; }
        public long LoanApplicationId { get; set; }
        public long LoanFeeId { get; set; }
        public decimal FeeAmount { get; set; }
        public char IncludeInLoan { get; set; }
        public string? ReceiptNo { get; set; }

        public virtual LoanApplication? LoanApplication { get; set; }

        public LoanApplicationFees()
        { }
        public LoanApplicationFees(LoanMasterFee loanMasterFee)
        {
            LoanFeeId = loanMasterFee.Id;
            FeeAmount = loanMasterFee.FeeAmount;
            IncludeInLoan = 'N';
            FeeAmount = loanMasterFee.FeeAmount;
        }
    }
}
