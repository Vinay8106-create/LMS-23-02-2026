using Galaxy.Domain.Models;

namespace LoanMasterModule.Domain {
    public class LoanApplicationIncomeDocuments : BaseEntity {
        public long Id { get; set; }
        public long LoanApplicationIncomeDetailsId { get; set; }
        public long DocumentId { get; set; }

        public virtual LoanApplicationIncomeDetails? LoanApplicationIncomeDetails { get; set; }
    }
}