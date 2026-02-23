using Galaxy.Domain.Models;
using LMS.Constants;

namespace LoanMasterModule.Domain
{
    public class LoanMasterDraftAssignedOfficer : BaseEntity
    {
        public long Id { get; set; }
        public long LoanMasterDraftId { get; set; }
        public string? AssignedToTheOfficer { get; set; }
        public string? AssignedByTheOfficer { get; set; }
        public int StatusId { get; set; } = LoanMasterConstants.LoanMasterDraft.LoanMasterStatusId;
        public string? StatusValue { get; set; }
        public virtual ConfigValue? Status { get; set; }
        public DateTime AssignedDate { get; set; } = DateTime.UtcNow;
        public int? BranchId { get; set; } = LoanMasterConstants.LoanMasterDraft.BranchId;   
        public string? BranchValue { get; set; }
        public virtual ConfigValue? Branch { get; set; }

        public virtual LoanMasterDraft? LoanMasterDraft { get; set; }
    }
}
