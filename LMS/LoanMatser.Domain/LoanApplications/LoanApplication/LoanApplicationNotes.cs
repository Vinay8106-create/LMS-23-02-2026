using Galaxy.Domain.Models;

namespace LoanMasterModule.Domain {
    public class LoanApplicationNotes : BaseEntity {
        public long Id { get; set; }
        public long? LoanApplicationId { get; set; }
        public string Notes { get; set; }
        public int StatusId { get; set; }
        public string StatusValue { get; set; }
        public virtual ConfigValue? Status { get; set; }
        public string EnteredBy { get; set; }
        public DateTime EnteredDate { get; set; }


        public virtual LoanApplication? LoanApplication { get; set; }
    }
}
