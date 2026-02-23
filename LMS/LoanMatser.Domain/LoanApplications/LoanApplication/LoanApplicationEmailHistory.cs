using Galaxy.Domain.Models;

namespace LoanMasterModule.Domain {
    public class LoanApplicationEmailHistory : BaseEntity {
        public long Id { get; set; }
        public long LoanApplicationId { get; set; }
        public Guid? CommunicationTrackingId { get; set; }
        public string? SentBy { get; set; }
        public DateTime SentDate { get; set; }

        public virtual LoanApplication? LoanApplication { get; set; }
    }
}