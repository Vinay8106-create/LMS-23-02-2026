using Galaxy.Domain.Models;
using LMS.Constants;

namespace LoanMasterModule.Domain
{
    public class LoanMasterFee : BaseEntity
    {
        public long Id { get; set; }
        public long LoanMasterId { get; set; }
        public int LoanApplicationTypeId { get; set; } = LoanMasterConstants.LoanMasterDraft.ApplicationTypeId;
        public string? LoanApplicationTypeValue { get; set; }
        public virtual ConfigValue? LoanApplicationType { get; set; }
        public int FeeCategoryId { get; set; } = LoanMasterConstants.LoanMasterDraft.FeeCategoryId;
        public string? FeeCategoryValue { get; set; }
        public virtual ConfigValue? FeeCategory { get; set; }
        public int FrequencyTypeId { get; set; } = LoanMasterConstants.LoanMasterDraft.FrequencyTypeId;
        public string? FrequencyTypeValue { get; set; }
        public virtual ConfigValue? FrequencyType { get; set; }
        public decimal FeeAmount { get; set; }
        public decimal FeePercentage { get; set; }
        public DateTime? EffectiveDate { get; set; }
        public int? LoanApplicationSubTypeId { get; set; } = LoanMasterConstants.LoanMasterDraft.ApplicationSubTypeId;
        public string? LoanApplicationSubTypeValue { get; set; }
        public virtual ConfigValue? LoanApplicationSubType { get; set; }
        public int? MemberTypeId { get; set; } = LoanMasterConstants.LoanMasterDraft.MemberTypeId;
        public string? MemberTypeValue { get; set; }
        public virtual ConfigValue? MemberType { get; set; }

        public virtual LoanMaster? LoanMaster { get; set; }
        public LoanMasterFee()
        {
        }
        public LoanMasterFee(LoanMasterFeeDraft loanMasterFeeDraft)
        {
            LoanApplicationTypeId = loanMasterFeeDraft.LoanApplicationTypeId;
            LoanApplicationTypeValue = loanMasterFeeDraft.LoanApplicationTypeValue;
            FeeCategoryId = loanMasterFeeDraft.FeeCategoryId;
            FeeCategoryValue = loanMasterFeeDraft.FeeCategoryValue;
            FrequencyTypeId = loanMasterFeeDraft.FrequencyTypeId;
            FrequencyTypeValue = loanMasterFeeDraft.FrequencyTypeValue;
            FeeAmount = loanMasterFeeDraft.FeeAmount;
            FeePercentage = loanMasterFeeDraft.FeePercentage;
            EffectiveDate = loanMasterFeeDraft.EffectiveDate;
            LoanApplicationSubTypeId = loanMasterFeeDraft.LoanApplicationSubTypeId;
            LoanApplicationSubTypeValue = loanMasterFeeDraft.LoanApplicationSubTypeValue;
            MemberTypeId = loanMasterFeeDraft.MemberTypeId;
            MemberTypeValue = loanMasterFeeDraft.MemberTypeValue;
        }
    }
}
