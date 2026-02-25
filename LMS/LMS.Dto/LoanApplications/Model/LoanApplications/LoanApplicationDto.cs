using Galaxy.Dto;

namespace LMS.Dto
{
    public class LoanApplicationDto
    {
        public long Id { get; set; }
        public long LoanMasterId { get; set; }
        public string LoanCode { get; set; }
        public int ApplicationTypeId { get; set; }
        public string ApplicationTypeValue { get; set; }
        public string? ApplicationType { get; set; }
        public int ApplicationStatusId { get; set; }
        public string ApplicationStatusValue { get; set; }
        public string? ApplicationStatus { get; set; }
        public string ReceivedBy { get; set; }
        public DateTime ReceivedDate { get; set; }
        public string AppliedBy { get; set; }
        public DateTime AppliedDate { get; set; }
        public string EnteredBy { get; set; }
        public DateTime EnteredDate { get; set; }
        public string? ApprovedBy { get; set; }
        public DateTime? ApprovedDate { get; set; }
        public string? DisbursedBy { get; set; }
        public DateTime? DisbursedDate { get; set; }
        public decimal RequestedAmount { get; set; }
        public decimal RecommendedAmount { get; set; }
        public decimal ApprovedAmount { get; set; }
        public decimal DisbursedAmount { get; set; }
        public decimal? PreferredMonthlyPremiumAmount { get; set; }
        public decimal? AmountInHand { get; set; }
        public decimal? AmountInBank { get; set; }
        public decimal? OtherAvailableSource { get; set; }
        public decimal? TotalSourceCost { get; set; }
        public decimal? TotalAmountPaid { get; set; }
        public decimal? MovableAssetValue { get; set; }
        public decimal? ImMovableAssetValue { get; set; }
        public decimal? CurrentLiabilityValue { get; set; }
        public long? LoanAccountId { get; set; }
        public int LoanApplicationCategoryId { get; set; }
        public string? LoanApplicationCategoryValue { get; set; }
        public string? LoanApplicationCategory { get; set; }
        public int ReceivedModeId { get; set; }
        public string ReceivedModeValue { get; set; }
        public string? ReceivedMode { get; set; }
        public int ReceivedBranchId { get; set; }
        public decimal InterestRate { get; set; }
        public int InterestCalculationTypeId { get; set; }
        public string? InterestCalculationTypeValue { get; set; }
        public string? InterestCalculationType { get; set; }
        public int? LoanTermInMonth { get; set; }
        public int? TotalApplicantCount { get; set; }
        public int? MoratoriumPeriodInYear { get; set; }
        public int? MoratoriumPeriodInMonth { get; set; }
        public int? MoratoriumPeriodInDays { get; set; }
        public string? LoanApplicationNo { get; set; }
        public decimal? TotalLoanAmount { get; set; }
        public long? EstimateApplicationId { get; set; }
        public long? ReceiptId { get; set; }
        public int? LegacyAccountNo { get; set; }
        public int? LegacyLoanSeqNo { get; set; }
        public DateTime? PreClosurePaidDate { get; set; }
        public long? ApprovarCompanyId { get; set; }
        public long? ApprovarCompanyBranchId { get; set; }
        public int? ApplicationSubTypeId { get; set; }
        public string? ApplicationSubTypeValue { get; set; }
        public string? ApplicationSubType { get; set; }
        public int? MemberTypeId { get; set; }
        public string? MemberTypeValue { get; set; }
        public string? MemberType { get; set; }
        public string? PrimaryApplicantName { get; set; }
        public string? ReviewedOfficerId { get; set; }
        public string? LoanTypeValue { get; set; }
        //public decimal? MinInterest { get; set; }
        //public decimal? MaxInterest { get; set; }
        //public decimal? FixedInterest { get; set; }
        //public decimal? MinAmount { get; set; }
        //public decimal? MaxAmount { get; set; }
        //public decimal? FixedAmount { get; set; }
        public int Version { get; set; }

        public AppMessage? Message { get; set; } = new AppMessage();
    }

    public class LoanApplicationSectionDto
    {
        public List<LoanApplicationDto>? Items { get; set; }
        public AppMessage? Message { get; set; } = new AppMessage();
    }

    public class LoanApplicationCheckListSectionDto
    {
        public List<LoanApplicationCheckListDto>? Items { get; set; }
        public AppMessage? Message { get; set; } = new AppMessage();
    }

    public class LoanApplicationCheckListDto
    {
        public long Id { get; set; }
        public long? LoanApplicationId { get; set; }
        public long? LoanApplicantId { get; set; }
        public int CheckListId { get; set; }
        public string CheckListValue { get; set; }
        public char IsMandatory { get; set; }
        public char? CheckedValue { get; set; }
        public string? CheckedBy { get; set; }
        public string CheckedByFullName { get; set; }
        public DateTime? CheckedDate { get; set; }
    }

    public class LoanApplicationDocumentsSectionDto
    {
        public List<LoanApplicationDocumentsDto>? Items { get; set; }
        public AppMessage? Message { get; set; } = new AppMessage();
    }

    public class LoanApplicationDocumentsDto
    {
        public long Id { get; set; }
        public long LoanApplicationId { get; set; }
        public long? LoanApplicantId { get; set; }
        public int DocumentTypeId { get; set; }
        public string DocumentTypeValue { get; set; }
        public string? DocumentTypeDescription { get; set; }
        public string? EnteredBy { get; set; }
        public DateTime? EnteredDate { get; set; }
        public long DocumentId { get; set; }
        public char? IsMandatory { get; set; }
        public List<DocumentFileDto>? DocumentFile { get; set; } = new List<DocumentFileDto>();
        public AppMessage Message { get; set; } = new AppMessage();
    }

    public class UploadLoanApplicationDocumentDto
    {
        public long LoanApplicationDocumentId { get; set; }
        public long LoanApplicationId { get; set; }

        public DocumentFileDto DocumentFile { get; set; } = new DocumentFileDto();
    }


    public class MonthlyEMICalculationDto
    {
        public decimal LoanAmount { get; set; }
        public int LoanTenure { get; set; }
        public decimal MinInterestRate { get; set; }
        public decimal FixedInterestRate { get; set; }
    }

    public class LoanAmortizationInputsDto
    {
        public decimal LoanAmount { get; set; }
        public decimal InterestRate { get; set; }
        public int LoanTenureInMonths { get; set; }
        public DateTime PayPeriodStartDate { get; set; }
        public string InterestType { get; set; }
        public long LoanApplicationId { get; set; }
    }

    public class LoanAmortizationDetailDto
    {
        public int MonthNo { get; set; }
        public DateTime PaymentDate { get; set; }
        public decimal EmiAmount { get; set; }
        public decimal PrincipleAmount { get; set; }
        public decimal InterestAmount { get; set; }
        public decimal ClosingBalance { get; set; }
    }

    public class LoanAmortizationResultDto
    {
        public string LoanApplicationNo { get; set; }
        public decimal InterestRate { get; set; }
        public decimal TotalInterestAmount { get; set; }
        public decimal TotalPrincipleAmount { get; set; }
        public int LoanTenureInMonths { get; set; }
        public decimal MonthlyEmi { get; set; }
        public decimal TotalAmount { get; set; }
        public DateTime ReceivedDate { get; set; }

        public List<LoanAmortizationDetailDto> Schedule { get; set; }
    }

    public class LoanApplicationFeesSectionDto
    {
        public List<LoanApplicationFeesDto>? Items { get; set; }
        public AppMessage? Message { get; set; } = new AppMessage();
    }

    public class LoanApplicationFeesDto
    {
        public long Id { get; set; }
        public long LoanApplicationId { get; set; }
        public long LoanFeeId { get; set; }
        public decimal FeeAmount { get; set; }
        public char IncludeInLoan { get; set; }
        public string? ReceiptNo { get; set; }
        public string? FeeCategoryValue { get; set; }
        public string? FeeCategoryDescription { get; set; }
    }
}