using Galaxy.Dto;

namespace LMS.Dto
{
    public class LoanMasterDto
    {
        public long Id { get; set; }
        public string? LoanCode { get; set; }
        public DateTime EffectiveDate { get; set; }
        public int StatusId { get; set; }
        public string? StatusValue { get; set; }
        public string? Status { get; set; }
        public int LoanMasterStatusId { get; set; }
        public string? LoanMasterStatusValue { get; set; }
        public string? LoanMasterStatus { get; set; }
        public int? LoanTypeId { get; set; }
        public string? LoanTypeValue { get; set; }
        public string? LoanType { get; set; }

        public int Version { get; set; }
        public AppMessage? Message { get; set; } = new AppMessage();
    }

    public class LoanMasterCheckListDto
    {
        public long Id { get; set; }
        public long LoanMasterId { get; set; }
        public int LoanApplicationTypeId { get; set; }
        public string? LoanApplicationTypeValue { get; set; }
        public string? LoanApplicationType { get; set; }
        public int CheckListId { get; set; }
        public string? CheckListValue { get; set; }
        public string? CheckListType { get; set; }
        public string? IsMandatory { get; set; }
        public DateTime EffectiveDate { get; set; }
        public int StatusId { get; set; }
        public string? StatusValue { get; set; }
        public string? StatusType { get; set; }
        public int? LoanApplicationSubTypeId { get; set; }
        public string? LoanApplicationSubTypeValue { get; set; }
        public string? LoanApplicationSubType { get; set; }
        public int? MemberTypeId { get; set; }
        public string? MemberTypeValue { get; set; }
        public string? MemberType { get; set; }
        public int Version { get; set; }
        public AppMessage? Message { get; set; } = new AppMessage();
    }

    public class LoanMasterCheckListSectionDto
    {
        public List<LoanMasterCheckListDto>? Items { get; set; }
    }
    public class LoanMasterDocumentDto
    {
        public long Id { get; set; }
        public long LoanMasterId { get; set; }
        public int LoanApplicationTypeId { get; set; }
        public string? LoanApplicationTypeValue { get; set; }
        public string? LoanApplicationType { get; set; }
        public int DocumentTypeId { get; set; }
        public string? DocumentTypeValue { get; set; }
        public string? DocumentType { get; set; }
        public DateTime EffectiveDate { get; set; }
        public string? IsMandatory { get; set; }
        public int StatusId { get; set; }
        public string? StatusValue { get; set; }
        public string? StatusType { get; set; }
        public int? LoanApplicationSubTypeId { get; set; }
        public string? LoanApplicationSubTypeValue { get; set; }
        public string? LoanApplicationSubType { get; set; }
        public int? MemberTypeId { get; set; }
        public string? MemberTypeValue { get; set; }
        public string? MemberType { get; set; }
        public int Version { get; set; }
        public DDL? DocumentDDL { get; set; }
        public AppMessage? Message { get; set; } = new AppMessage();
    }

    public class LoanMasterDocumentSectionDto
    {
        public List<LoanMasterDocumentDto>? Items { get; set; }
    }

    public class LoanMasterDetailDto
    {
        public long Id { get; set; }
        public long LoanMasterId { get; set; }
        public int LoanApplicationTypeId { get; set; }
        public string? LoanApplicationTypeValue { get; set; }
        public string? LoanApplicationType { get; set; }
        public decimal MinInterestRate { get; set; }
        public decimal MaxInterestRate { get; set; }
        public decimal FixedInterestRate { get; set; }
        public decimal MinLoanAmount { get; set; }
        public decimal MaxLoanAmount { get; set; }
        public decimal FixedLoanAmount { get; set; }
        public int MoratoriaumPeriodInYear { get; set; }
        public int MoratoriaumPeriodInMonth { get; set; }
        public int MoratoriaumPeriodInDays { get; set; }
        public int InterestCalculationTypeId { get; set; }
        public string? InterestCalculationTypeValue { get; set; }
        public string? InterestCalculationType { get; set; }
        public int LoanApplicationSubTypeId { get; set; }
        public string? LoanApplicationSubTypeValue { get; set; }
        public string? LoanApplicationSubType { get; set; }
        public string? IsHoldInterest { get; set; }
        public int MemberTypeId { get; set; }
        public string? MemberTypeValue { get; set; }
        public string? MemberType { get; set; }
        public int Version { get; set; }
        public AppMessage? Message { get; set; } = new AppMessage();
    }

    public class LoanMasterDetailSectionDto
    {
        public List<LoanMasterDetailDto>? Items { get; set; }
    }

    public class LoanMasterFeeDto
    {
        public long Id { get; set; }
        public long LoanMasterId { get; set; }
        public int LoanApplicationTypeId { get; set; }
        public string? LoanApplicationTypeValue { get; set; }
        public string? LoanApplicationType { get; set; }
        public int FeeCategoryId { get; set; }
        public string? FeeCategoryValue { get; set; }
        public string? FeeCategory { get; set; }
        public int FrequencyTypeId { get; set; }
        public string? FrequencyTypeValue { get; set; }
        public string? FrequencyType { get; set; }
        public decimal FeeAmount { get; set; }
        public decimal FeePercentage { get; set; }
        public DateTime? EffectiveDate { get; set; }
        public int? LoanApplicationSubTypeId { get; set; }
        public string? LoanApplicationSubTypeValue { get; set; }
        public string? LoanApplicationSubType { get; set; }
        public int? MemberTypeId { get; set; }
        public string? MemberTypeValue { get; set; }
        public string? MemberType { get; set; }
        public int Version { get; set; }
        public AppMessage? Message { get; set; } = new AppMessage();
    }

    public class LoanMasterFeeSectionDto
    {
        public List<LoanMasterFeeDto>? Items { get; set; }
    }

    public class LoanMasterAmountTypeDto
    {
        public long Id { get; set; }
        public long LoanMasterId { get; set; }
        public DateTime EffectiveDate { get; set; }
        public int LoanApplicationTypeId { get; set; }
        public string? LoanApplicationTypeValue { get; set; }
        public string? LoanApplicationType { get; set; }
        public int LoanAmountTypeRefId { get; set; }
        public string? LoanAmountTypeRefValue { get; set; }
        public string? LoanAmountRefType { get; set; }
        public decimal InterestRate { get; set; }
        public int? LoanApplicationSubTypeId { get; set; }
        public string? LoanApplicationSubTypeValue { get; set; }
        public string? LoanApplicationSubType { get; set; }
        public int? MemberTypeId { get; set; }
        public string? MemberTypeValue { get; set; }
        public string? MemberType { get; set; }
        public int Version { get; set; }
        public AppMessage? Message { get; set; } = new AppMessage();
    }

    public class LoanMasterAmountTypeSectionDto
    {
        public List<LoanMasterAmountTypeDto>? Items { get; set; }
    }
}
