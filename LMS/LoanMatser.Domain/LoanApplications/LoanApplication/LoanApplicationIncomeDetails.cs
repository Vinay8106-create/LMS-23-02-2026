using Galaxy.Domain.Models;
using System.Collections.ObjectModel;

namespace LoanMasterModule.Domain {
    public class LoanApplicationIncomeDetails : BaseEntity {
        public long Id { get; set; }
        public long LoanApplicationId { get; set; }
        public decimal? SelfSalaryAmount { get; set; }
        public decimal? SpouseSalaryAmount { get; set; }
        public decimal? OtherIncomeAmount { get; set; }

        public virtual LoanApplication? LoanApplication { get; set; }
        public virtual Collection<LoanApplicationIncomeDocuments>? LoanApplicationIncomeDocuments { get; set; }
    }
}
