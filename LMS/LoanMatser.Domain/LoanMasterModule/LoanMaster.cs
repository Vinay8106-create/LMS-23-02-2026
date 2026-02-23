using Galaxy.Domain.Models;
using LMS.Constants;
using System.Collections.ObjectModel;

namespace LoanMasterModule.Domain
{
    public class LoanMaster : BaseEntity
    {
        public long Id { get; set; }
        public long LoanMasterDraftId { get; set; }
        public string? LoanCode { get; set; }
        public DateTime EffectiveDate { get; set; }
        public int LoanMasterStatusId { get; set; } = LoanMasterConstants.LoanMasterDraft.LoanMasterStatusId;
        public string? LoanMasterStatusValue { get; set; }
        public virtual ConfigValue? LoanMasterStatus { get; set; }
        public int? LoanTypeId { get; set; } = LoanMasterConstants.LoanMasterDraft.LoanTypeId;
        public string? LoanTypeValue { get; set; }
        public virtual ConfigValue? LoanType { get; set; }
        public virtual Collection<LoanMasterCheckList>? LoanMasterCheckLists { get; set; }
        public virtual Collection<LoanMasterDocument>? LoanMasterDocuments { get; set; }
        public virtual Collection<LoanMasterDetail>? LoanMasterDetails { get; set; }
        public virtual Collection<LoanMasterFee>? LoanMasterFees { get; set; }
        public virtual Collection<LoanMasterAmountType>? LoanMasterAmountTypes { get; set; }
        public virtual Collection<LoanEligibilityCheck>? LoanEligibilityChecks { get; set; }
        public virtual Collection<LoanApplication>? LoanApplications { get; set; }


        public LoanMaster()
        {
        }

        public LoanMaster(LoanMasterDraft loanMasterdraft)
        {
            LoanMasterDraftId = loanMasterdraft.Id;
            LoanCode = loanMasterdraft.LoanCode;
            EffectiveDate = loanMasterdraft.EffectiveDate;
            LoanMasterStatusId = loanMasterdraft.LoanMasterStatusId;
            LoanMasterStatusValue = loanMasterdraft.LoanMasterStatusValue;
            LoanTypeId = loanMasterdraft.LoanTypeId;
            LoanTypeValue = loanMasterdraft.LoanTypeValue;
        }

    }
}


