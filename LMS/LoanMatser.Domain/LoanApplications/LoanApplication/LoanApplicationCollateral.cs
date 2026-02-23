using Galaxy.Domain.Models;

namespace LoanMasterModule.Domain {
    public class LoanApplicationCollateral : BaseEntity {
        public long Id { get; set; }
        public long LoanApplicationId { get; set; }
        public long MemberId { get; set; }
        public decimal AvailableInvestmentAmount { get; set; }
        public decimal PromisedInvestmentAmount { get; set; }
        public decimal AvailableMedisaveAmount { get; set; }
        public decimal PromisedMedisaveAmount { get; set; }
        public decimal AvailableRetirementAmount { get; set; }
        public decimal PromisedRetirementAmount { get; set; }
        public decimal InvestmentCollateralAmount { get; set; }
        public decimal MedisaveCollateralAmount { get; set; }
        public decimal RetirementCollateralAmount { get; set; }
        public DateTime CollateralStartDate { get; set; }
        public DateTime? CollateralEndDate { get; set; }


        public virtual LoanApplication? LoanApplication { get; set; }

    }
}