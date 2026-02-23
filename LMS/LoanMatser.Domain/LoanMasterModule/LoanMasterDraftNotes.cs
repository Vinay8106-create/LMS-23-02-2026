using Galaxy.Domain.Models;
using LMS.Constants;

namespace LoanMasterModule.Domain
{
    public class LoanMasterDraftNotes : BaseEntity
    {
        public long Id { get; set; }
        public long LoanMasterDraftId { get; set; }
        public string? Notes { get; set; }
        public string? EnteredBy { get; set; }
        public DateTime EnteredDate { get; set; }
        public int StatusId { get; set; } = LoanMasterConstants.LoanMasterDraft.DraftStatusId;
        public string? StatusValue { get; set; } 
        public virtual ConfigValue? Status { get; set; }

        public virtual LoanMasterDraft? LoanMasterDraft { get; set; }
    }
}
