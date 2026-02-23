using Galaxy.Domain.Models;
using LMS.Constants;


namespace LoanMasterModule.Domain
{
    public class LoanMasterDetail : BaseEntity
    {
        public long Id { get; set; }
        public long LoanMasterId { get; set; }
        public int LoanApplicationTypeId { get; set; } = LoanMasterConstants.LoanMasterDraft.ApplicationTypeId;
        public string? LoanApplicationTypeValue { get; set; }
        public virtual ConfigValue? LoanApplicationType { get; set; }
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
        public int LoanApplicationSubTypeId { get; set; } = LoanMasterConstants.LoanMasterDraft.ApplicationSubTypeId;
        public string? LoanApplicationSubTypeValue { get; set; }
        public virtual ConfigValue? LoanApplicationSubType { get; set; }
        public string? IsHoldInterest { get; set; }
        public int MemberTypeId { get; set; } = LoanMasterConstants.LoanMasterDraft.MemberTypeId;
        public string? MemberTypeValue { get; set; }
        public virtual ConfigValue? MemberType { get; set; }

        public virtual LoanMaster? LoanMaster { get; set; }
        public LoanMasterDetail()
        {
        }
        public LoanMasterDetail(LoanMasterDraftDetail loanMasterDraftDetail)
        {
            LoanApplicationTypeId = loanMasterDraftDetail.ApplicationTypeId;
            LoanApplicationTypeValue = loanMasterDraftDetail.ApplicationTypeValue;
            MinInterestRate = loanMasterDraftDetail.MinInterestRate;
            MaxInterestRate = loanMasterDraftDetail.MaxInterestRate;
            FixedInterestRate = loanMasterDraftDetail.FixedInterestRate;
            MinLoanAmount = loanMasterDraftDetail.MinLoanAmount;
            MaxLoanAmount = loanMasterDraftDetail.MaxLoanAmount;
            FixedLoanAmount = loanMasterDraftDetail.FixedLoanAmount;
            MoratoriaumPeriodInYear = loanMasterDraftDetail.MoratoriaumPeriodInYear;
            MoratoriaumPeriodInMonth = loanMasterDraftDetail.MoratoriaumPeriodInMonth;
            MoratoriaumPeriodInDays = loanMasterDraftDetail.MoratoriaumPeriodInDays;
            InterestCalculationTypeId = loanMasterDraftDetail.InterestCalculationTypeId;
            InterestCalculationTypeValue = loanMasterDraftDetail.InterestCalculationTypeValue;
            LoanApplicationSubTypeId = loanMasterDraftDetail.ApplicationSubTypeId;
            LoanApplicationSubTypeValue = loanMasterDraftDetail.ApplicationSubTypeValue;
            IsHoldInterest = loanMasterDraftDetail.IsHoldInterest;
            MemberTypeId = loanMasterDraftDetail.MemberTypeId;
            MemberTypeValue = loanMasterDraftDetail.MemberTypeValue;
        }
    }
}



