using Galaxy.Domain.Models;
using Master.Domain;

namespace LoanMasterModule.Domain
{
    public class LoanAccount : BaseEntity
    {
        public long Id { get; set; }
        public long CustomerId { get; set; }
        public long NewLoanApplicationId { get; set; }
        public long CurrentLoanApplicationId { get; set; }
        public long LoanMasterId { get; set; }
        public string LoanAccountNo { get; set; } = string.Empty;
        public decimal LoanAmount { get; set; }
        public decimal PrincipalAmount { get; set; }
        public decimal InterestAmount { get; set; }
        public decimal? DisbursedAmount { get; set; }
        public int LoanTerm { get; set; }
        public DateTime LoanStartDate { get; set; }
        public DateTime? LoanEndDate { get; set; }
        public int LoanStatusId { get; set; }
        public string LoanStatusValue { get; set; } = string.Empty;
        public virtual ConfigValue? LoanStatus { get; set; }
        public decimal EMI { get; set; }
        public decimal PrincipalPaid { get; set; }
        public decimal InterestPaid { get; set; }
        public int MoratoriumPeriodInMonths { get; set; }
        public decimal InterestPercentage { get; set; }
        public decimal? PenaltyAmount { get; set; }
        public decimal? PenaltyPaid { get; set; }
        public DateTime? FirstRepaymentDate { get; set; }

        // Optional Navigation Properties (if using EF Core)
        public virtual Customer? Customer { get; set; }
        public virtual LoanApplication? LoanApplication { get; set; }
        public virtual LoanMaster? LoanMaster { get; set; }
    }
}
