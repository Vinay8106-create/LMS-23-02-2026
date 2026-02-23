using Galaxy.Domain.Models;
using LMS.Constants;

namespace LoanMasterModule.Domain
{
    public class LoanMasterAmountTypeDraft : BaseEntity
    {
        public long Id { get; set; }
        public long LoanMasterDraftId { get; set; }
        public DateTime EffectiveDate { get; set; } = DateTime.UtcNow;
        public int LoanAmountTypeRefId { get; set; } = LoanMasterConstants.LoanMasterDraft.AmountTypeId;
        public string? LoanAmountTypeRefValue { get; set; }
        public virtual ConfigValue? LoanAmountRefType { get; set; }
        public int LoanApplicationTypeId { get; set; } = LoanMasterConstants.LoanMasterDraft.ApplicationTypeId;
        public string? LoanApplicationTypeValue { get; set; }
        public virtual ConfigValue? LoanApplicationType { get; set; }
        public decimal InterestRate { get; set; }
        public int? LoanApplicationSubTypeId { get; set; } = LoanMasterConstants.LoanMasterDraft.ApplicationSubTypeId;
        public string? LoanApplicationSubTypeValue { get; set; }
        public virtual ConfigValue? LoanApplicationSubType { get; set; }
        public int? MemberTypeId { get; set; } = LoanMasterConstants.LoanMasterDraft.MemberTypeId;
        public string? MemberTypeValue { get; set; }
        public virtual ConfigValue? MemberType { get; set; }

        public virtual LoanMasterDraft? LoanMasterDraft { get; set; }
    }
}