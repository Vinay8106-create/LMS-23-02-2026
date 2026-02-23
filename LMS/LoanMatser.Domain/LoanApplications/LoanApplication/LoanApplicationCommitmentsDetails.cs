using Galaxy.Domain.Models;

namespace LoanMasterModule.Domain {
    public class LoanApplicationCommitmentsDetails : BaseEntity {
        public long Id { get; set; }
        public long LoanApplicationId { get; set; }
        public decimal? RentBoardAmount { get; set; }
        public decimal? LivingExpensesAmount { get; set; }
        public decimal? ReportingCurrency { get; set; }

        public virtual LoanApplication? LoanApplication { get; set; }
    }
}
