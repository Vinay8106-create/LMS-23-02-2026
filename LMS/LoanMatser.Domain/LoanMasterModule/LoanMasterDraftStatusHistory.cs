using Galaxy.Domain.Models;
using LMS.Constants;

namespace LoanMasterModule.Domain {
    public class LoanMasterDraftStatusHistory : BaseEntity {
        public long Id { get; set; }
        public long LoanMasterDraftId { get; set; }
        public int StatusId { get; set; } = LoanMasterConstants.LoanMasterDraft.DraftStatusId;
        public string? StatusValue { get; set; }
        public virtual ConfigValue? Status { get; set; }
        public string? ChangedBy { get; set; }
        public DateTime ChangedDate { get; set; }

        public virtual LoanMasterDraft? LoanMasterDraft { get; set; }
    }
}


