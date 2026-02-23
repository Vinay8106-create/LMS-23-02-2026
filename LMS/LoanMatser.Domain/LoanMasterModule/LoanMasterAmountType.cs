using Galaxy.Domain.Models;
using LMS.Constants;

namespace LoanMasterModule.Domain
{
    public class LoanMasterAmountType : BaseEntity
    {
        public long Id { get; set; }
        public long LoanMasterId { get; set; }
        public DateTime EffectiveDate { get; set; }
        public int LoanApplicationTypeId { get; set; } = LoanMasterConstants.LoanMasterDraft.ApplicationTypeId;
        public string? LoanApplicationTypeValue { get; set; }
        public virtual ConfigValue? LoanApplicationType { get; set; }
        public int LoanAmountTypeRefId { get; set; } = LoanMasterConstants.LoanMasterDraft.AmountTypeId;
        public string? LoanAmountTypeRefValue { get; set; }
        public virtual ConfigValue? LoanAmountRefType { get; set; } 
        public decimal InterestRate { get; set; }
        public int? LoanApplicationSubTypeId { get; set; } = LoanMasterConstants.LoanMasterDraft.ApplicationSubTypeId;
        public string? LoanApplicationSubTypeValue { get; set; }
        public virtual ConfigValue? LoanApplicationSubType { get; set; }
        public int? MemberTypeId { get; set; } = LoanMasterConstants.LoanMasterDraft.MemberTypeId;
        public string? MemberTypeValue { get; set; }
        public virtual ConfigValue? MemberType { get; set; }

        public virtual LoanMaster? LoanMaster { get; set; }
        public LoanMasterAmountType()
        {
        }
        public LoanMasterAmountType(LoanMasterAmountTypeDraft loanMasterAmountTypeDraft)
        {
            EffectiveDate = loanMasterAmountTypeDraft.EffectiveDate;
            LoanApplicationTypeId = loanMasterAmountTypeDraft.LoanApplicationTypeId;
            LoanApplicationTypeValue = loanMasterAmountTypeDraft.LoanApplicationTypeValue;
            LoanAmountTypeRefId = loanMasterAmountTypeDraft.LoanAmountTypeRefId;
            LoanAmountTypeRefValue = loanMasterAmountTypeDraft.LoanAmountTypeRefValue;
            InterestRate = loanMasterAmountTypeDraft.InterestRate;
            LoanApplicationSubTypeId = loanMasterAmountTypeDraft.LoanApplicationSubTypeId;
            LoanApplicationSubTypeValue = loanMasterAmountTypeDraft.LoanApplicationSubTypeValue; 
            MemberTypeId = loanMasterAmountTypeDraft.MemberTypeId;
            MemberTypeValue = loanMasterAmountTypeDraft.MemberTypeValue;   
        }

    }
}