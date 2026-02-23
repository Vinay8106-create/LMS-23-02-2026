using Galaxy.Domain.Models;
using LMS.Constants;


namespace LoanMasterModule.Domain
{
    public class LoanMasterDraftDetail : BaseEntity
    {
        public long Id { get; set; }
        public long LoanMasterDraftId { get; set; }
        public int ApplicationTypeId { get; set; } = LoanMasterConstants.LoanMasterDraft.ApplicationTypeId;
        public string? ApplicationTypeValue { get; set; }
        public virtual ConfigValue? ApplicationType { get; set; }
        public decimal MinInterestRate { get; set; }
        public decimal MaxInterestRate { get; set; }
        public decimal FixedInterestRate { get; set; }
        public decimal MinLoanAmount { get; set; }
        public decimal MaxLoanAmount { get; set; }
        public decimal FixedLoanAmount { get; set; }
        public int MoratoriaumPeriodInYear { get; set; }
        public int MoratoriaumPeriodInMonth { get; set; }
        public int MoratoriaumPeriodInDays { get; set; }        
        public int InterestCalculationTypeId { get; set; } = LoanMasterConstants.LoanMasterDraft.InterestCalculationTypeId;
        public string? InterestCalculationTypeValue { get; set; }
        public virtual ConfigValue? InterestCalculationType { get; set; }
        public int ApplicationSubTypeId { get; set; } = LoanMasterConstants.LoanMasterDraft.ApplicationSubTypeId;
        public string? ApplicationSubTypeValue { get; set; }
        public virtual ConfigValue? ApplicationSubType { get; set; }
        public string? IsHoldInterest { get; set; }
        public int MemberTypeId { get; set; } = LoanMasterConstants.LoanMasterDraft.MemberTypeId;
        public string? MemberTypeValue { get; set; }
        public virtual ConfigValue? MemberType { get; set; }

        public virtual LoanMasterDraft? LoanMasterDraft { get; set; }
    }
}



