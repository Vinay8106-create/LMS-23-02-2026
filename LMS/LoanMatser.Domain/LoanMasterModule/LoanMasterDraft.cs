using Galaxy.Domain.Models;
using LMS.Constants;
using System.Collections.ObjectModel;

namespace LoanMasterModule.Domain
{ 
    public class LoanMasterDraft : BaseEntity
    {
        public long Id { get; set; }
        public string? LoanCode { get; set; }
        public DateTime EffectiveDate { get; set; } = DateTime.UtcNow;
        public int DraftStatusId { get; set; } = LoanMasterConstants.LoanMasterDraft.DraftStatusId;
        public string? DraftStatusValue { get; set; } = LoanMasterConstants.LoanMasterDraft.PendingSubmission;
        public virtual ConfigValue? DraftStatus { get; set; }
        public int LoanMasterStatusId { get; set; } = LoanMasterConstants.LoanMasterDraft.LoanMasterStatusId;
        public string? LoanMasterStatusValue { get; set; } = LoanMasterConstants.LoanMasterDraft.LoanMasterActive;
        public virtual ConfigValue? LoanMasterStatus { get; set; }
        public int? LoanTypeId { get; set; } = LoanMasterConstants.LoanMasterDraft.LoanTypeId;
        public string? LoanTypeValue { get; set; }
        public virtual ConfigValue? LoanType { get; set; }

        public virtual Collection<LoanMasterCheckListDraft>? LoanMasterCheckListDrafts { get; set; }
        public virtual Collection<LoanMasterDocumentDraft>? LoanMasterDocumentDrafts { get; set; }
        public virtual Collection<LoanMasterDraftAssignedOfficer>? LoanMasterDraftAssignedOfficers { get; set; }
        public virtual Collection<LoanMasterDraftDetail>? LoanMasterDraftDetails { get; set; }
        public virtual Collection<LoanMasterDraftNotes>? LoanMasterDraftNotes { get; set; }
        public virtual Collection<LoanMasterFeeDraft>? LoanMasterFeeDrafts { get; set; }
        public virtual Collection<LoanMasterDraftStatusHistory>? LoanMasterDraftStatusHistories { get; set; }
        public virtual Collection<LoanMasterDraftEmailHistory>? LoanMasterDraftEmailHistories { get; set; }
        public virtual Collection<LoanMasterAmountTypeDraft>? LoanMasterAmountTypeDrafts { get; set; }
    }
}


