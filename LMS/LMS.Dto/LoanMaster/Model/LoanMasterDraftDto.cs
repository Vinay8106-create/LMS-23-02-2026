using Galaxy.Domain.Models;
using Galaxy.Dto;

namespace LMS.Dto
{
    public class stringDto
    {
       public string? Data { get; set; }
    }

    public class LoanMasterDraftDto
    {
        public long Id { get; set; }
        public string? LoanCode { get; set; }
        public DateTime EffectiveDate { get; set; }
        public int DraftStatusId { get; set; }
        public string? DraftStatusValue { get; set; }
        public string? DraftStatus { get; set; }
        public int LoanMasterStatusId { get; set; }
        public string? LoanMasterStatusValue { get; set; }
        public string? LoanMasterStatus { get; set; }
        public int? LoanTypeId { get; set; }
        public string? LoanTypeValue { get; set; }
        public string? LoanType { get; set; }
        public int Version { get; set; }
        public AppMessage? Message { get; set; } = new AppMessage();
    }

    public class LoanMasterCheckListDraftDto
    {
        public long Id { get; set; }
        public long LoanMasterDraftId { get; set; }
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
        public DDL? DocumentDDL { get; set; }
        public AppMessage? Message { get; set; } = new AppMessage();
    }

    public class LoanMasterCheckListDraftSectionDto
    {
        public List<LoanMasterCheckListDraftDto>? Items { get; set; }
    }

    public class LoanMasterDocumentDraftDto
    {
        public long Id { get; set; }
        public long LoanMasterDraftId { get; set; }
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

    public class LoanMasterDocumentDraftSectionDto
    {
        public List<LoanMasterDocumentDraftDto>? Items { get; set; }
    }

    

    public class LoanMasterDraftDetailDto
    {
        public long Id { get; set; }
        public long LoanMasterDraftId { get; set; }
        public int ApplicationTypeId { get; set; }
        public string? ApplicationTypeValue { get; set; }
        public string? ApplicationType { get; set; }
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
        public int ApplicationSubTypeId { get; set; }
        public string? ApplicationSubTypeValue { get; set; }
        public string? ApplicationSubType { get; set; }
        public string? IsHoldInterest { get; set; }
        public int MemberTypeId { get; set; }
        public string? MemberTypeValue { get; set; }
        public string? MemberType { get; set; }
        public int Version { get; set; }
        public AppMessage? Message { get; set; } = new AppMessage();
    }

    public class LoanMasterDraftDetailSectionDto
    {
        public List<LoanMasterDraftDetailDto>? Items { get; set; }
    }
    
    public class LoanMasterFeeDraftDto
    {
        public long Id { get; set; }
        public long LoanMasterDraftId { get; set; }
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

    public class LoanMasterFeeDraftSectionDto
    {
        public List<LoanMasterFeeDraftDto>? Items { get; set; }
    }

    public class LoanMasterAmountTypeDraftDto
    {
        public long Id { get; set; }
        public long LoanMasterDraftId { get; set; }
        public DateTime EffectiveDate { get; set; }
        public int LoanAmountTypeRefId { get; set; }
        public string? LoanAmountTypeRefValue { get; set; }
        public string? LoanAmountRefType { get; set; }
        public int LoanApplicationTypeId { get; set; }
        public string? LoanApplicationTypeValue { get; set; }
        public string? LoanApplicationType { get; set; }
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

    public class LoanMasterAmountTypeDraftSectionDto
    {
        public List<LoanMasterAmountTypeDraftDto>? Items { get; set; }
    }

    public class ScreenAccess
    {
        public bool IsCurrentUserAccess { get; set; }
        public bool SelfAssign { get; set; }
        public bool ReAssign { get; set; }
    }
}
