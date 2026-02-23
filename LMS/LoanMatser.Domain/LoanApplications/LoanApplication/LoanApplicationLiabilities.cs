using Galaxy.Domain.Models;

namespace LoanMasterModule.Domain {
    public class LoanApplicationLiabilities : BaseEntity {
        public long Id { get; set; }
        public long LoanApplicationId { get; set; }
        public decimal? OtherBankMortgagesLoanAmount { get; set; }

        public virtual LoanApplication? LoanApplication { get; set; }
    }
}