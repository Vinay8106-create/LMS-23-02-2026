using Galaxy.Domain.Models;

namespace LoanMasterModule.Domain {
    public class LoanMasterDraftEmailHistory : BaseEntity {
        public long Id { get; set; }
        public long LoanMasterDraftId { get; set; }
        public Guid? CommunicationTrackingId { get; set; }
        public string? SentBy { get; set; }
        public DateTime SentDate { get; set; }

        public virtual LoanMasterDraft? LoanMasterDraft { get; set; }
    }
}
