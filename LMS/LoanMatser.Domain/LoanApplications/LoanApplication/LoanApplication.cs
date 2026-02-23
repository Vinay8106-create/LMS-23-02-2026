using Galaxy.Domain.Models;
using LMS.Constants;
using System.Collections.ObjectModel;

namespace LoanMasterModule.Domain
{
    public class LoanApplication : BaseEntity
    {
        public long Id { get; set; }
        public long LoanMasterId { get; set; }
        public string LoanCode { get; set; }
        public int ApplicationTypeId { get; set; } = LoanApplicationConstants.LoanApplicationConst.ApplicationTypeId;
        public string ApplicationTypeValue { get; set; } = LoanApplicationConstants.LoanApplicationConst.New;
        public virtual ConfigValue? ApplicationType { get; set; }
        public int ApplicationStatusId { get; set; } = LoanApplicationConstants.LoanApplicationConst.ApplicationStatusId;
        public string ApplicationStatusValue { get; set; } = LoanApplicationConstants.LoanApplicationConst.PendingSubmission;
        public virtual ConfigValue? ApplicationStatus { get; set; }
        public string ReceivedBy { get; set; }
        public DateTime ReceivedDate { get; set; } = DateTime.UtcNow;
        public string AppliedBy { get; set; }
        public DateTime AppliedDate { get; set; } = DateTime.UtcNow;
        public string EnteredBy { get; set; }
        public DateTime EnteredDate { get; set; } = DateTime.UtcNow;
        public string? ApprovedBy { get; set; }
        public DateTime? ApprovedDate { get; set; }
        public string? DisbursedBy { get; set; }
        public DateTime? DisbursedDate { get; set; }
        public decimal RequestedAmount { get; set; }
        public decimal RecommendedAmount { get; set; }
        public decimal ApprovedAmount { get; set; }
        public decimal? DisbursedAmount { get; set; }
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
        public int LoanApplicationCategoryId { get; set; } = LoanApplicationConstants.LoanApplicationConst.LoanApplicationCategoryId;
        public string? LoanApplicationCategoryValue { get; set; } = LoanApplicationConstants.LoanApplicationConst.Actual;
        public virtual ConfigValue? LoanApplicationCategory { get; set; }
        public int ReceivedModeId { get; set; } = LoanApplicationConstants.LoanApplicationConst.ReceivedModeId;
        public string ReceivedModeValue { get; set; } = LoanApplicationConstants.LoanApplicationConst.FaceToFace;
        public virtual ConfigValue? ReceivedMode { get; set; }
        public long ReceivedBranchId { get; set; } = LoanApplicationConstants.LoanApplicationConst.BranchId;
        public decimal InterestRate { get; set; }
        public int InterestCalculationTypeId { get; set; } = LoanApplicationConstants.LoanApplicationConst.InterestCalculationTypeId;
        public string? InterestCalculationTypeValue { get; set; } = LoanApplicationConstants.LoanApplicationConst.SimpleInterest;
        public virtual ConfigValue? InterestCalculationType { get; set; }
        public int? LoanTermInMonth { get; set; }
        public int? TotalApplicantCount { get; set; }
        public int? MoratoriumPeriodInYear { get; set; }
        public int? MoratoriumPeriodInMonth { get; set; }
        public int? MoratoriumPeriodInDays { get; set; }
        public string LoanApplicationNo { get; set; }
        public decimal? TotalLoanAmount { get; set; }
        public long? EstimateApplicationId { get; set; }
        public long? ReceiptId { get; set; }
        public int? LegacyAccountNo { get; set; }
        public int? LegacyLoanSeqNo { get; set; }
        public DateTime? PreClosurePaidDate { get; set; }
        public long? ApproverCompanyId { get; set; }
        public long? ApproverCompanyBranchId { get; set; }
        public int? ApplicationSubTypeId { get; set; } = LoanApplicationConstants.LoanApplicationConst.ApplicationSubTypeId;
        public string? ApplicationSubTypeValue { get; set; } = LoanApplicationConstants.LoanApplicationConst.Secure;
        public virtual ConfigValue? ApplicationSubType { get; set; }
        public int? MemberTypeId { get; set; } = LoanApplicationConstants.LoanApplicationConst.MemberTypeId;
        public string? MemberTypeValue { get; set; }
        public virtual ConfigValue? MemberType { get; set; }
        public string? PrimaryApplicantName { get; set; }
        public string? ReviewedOfficerId { get; set; }


        public virtual LoanMaster? LoanMaster { get; set; }
        public virtual Collection<LoanApplicant> LoanApplicants { get; set; } = new Collection<LoanApplicant>();
        public virtual Collection<LoanApplicationAmountType> LoanApplicationAmountTypes { get; set; } = new Collection<LoanApplicationAmountType>();
        public virtual Collection<LoanApplicationAssets> LoanApplicationAssets { get; set; } = new Collection<LoanApplicationAssets>();
        public virtual Collection<LoanApplicationAssignedOfficer> LoanApplicationAssignedOfficers { get; set; } = new Collection<LoanApplicationAssignedOfficer>();
        public virtual Collection<LoanApplicationCheckList> LoanApplicationCheckLists { get; set; } = new Collection<LoanApplicationCheckList>();
        public virtual Collection<LoanApplicationCollateral> LoanApplicationCollaterals { get; set; } = new Collection<LoanApplicationCollateral>();
        public virtual Collection<LoanApplicationCommitmentsDetails> LoanApplicationCommitmentsDetails { get; set; } = new Collection<LoanApplicationCommitmentsDetails>();
        public virtual Collection<LoanApplicationDisbursementBank> LoanApplicationDisbursementBanks { get; set; } = new Collection<LoanApplicationDisbursementBank>();
        public virtual Collection<LoanApplicationDocuments> LoanApplicationDocuments { get; set; } = new Collection<LoanApplicationDocuments>();
        public virtual Collection<LoanApplicationEmailHistory> LoanApplicationEmailHistories { get; set; } = new Collection<LoanApplicationEmailHistory>();
        public virtual Collection<LoanApplicationFees> LoanApplicationFees { get; set; } = new Collection<LoanApplicationFees>();
        public virtual Collection<LoanApplicationGuarantor> LoanApplicationGuarantors { get; set; } = new Collection<LoanApplicationGuarantor>();
        public virtual Collection<LoanApplicationIncomeDetails> LoanApplicationIncomeDetails { get; set; } = new Collection<LoanApplicationIncomeDetails>();
        public virtual Collection<LoanApplicationLiabilities> LoanApplicationLiabilities { get; set; } = new Collection<LoanApplicationLiabilities>();
        public virtual Collection<LoanApplicationMessage> LoanApplicationMessages { get; set; } = new Collection<LoanApplicationMessage>();
        public virtual Collection<LoanApplicationNotes> LoanApplicationNotes { get; set; } = new Collection<LoanApplicationNotes>();
        public virtual Collection<LoanApplicationPayment> LoanApplicationPayments { get; set; } = new Collection<LoanApplicationPayment>();
        public virtual Collection<LoanApplicationProgressivePayment> LoanApplicationProgressivePayments { get; set; } = new Collection<LoanApplicationProgressivePayment>();
        public virtual Collection<LoanApplicationRepaymentMethod> LoanApplicationRepaymentMethods { get; set; } = new Collection<LoanApplicationRepaymentMethod>();
        public virtual Collection<LoanApplicationStatusHistory> LoanApplicationStatusHistories { get; set; } = new Collection<LoanApplicationStatusHistory>();


        public virtual Collection<LoanAgricultureApplicationDetail> LoanAgricultureApplicationDetails { get; set; } = new Collection<LoanAgricultureApplicationDetail>();
        public virtual Collection<LoanBusinessApplicationDetail> LoanBusinessApplicationDetails { get; set; } = new Collection<LoanBusinessApplicationDetail>();
        public virtual Collection<LoanEducationApplicationDetail> LoanEducationApplicationDetails { get; set; } = new Collection<LoanEducationApplicationDetail>();
        public virtual Collection<LoanHousingApplicationDetail> LoanHousingApplicationDetails { get; set; } = new Collection<LoanHousingApplicationDetail>();
        public virtual Collection<LoanMedicalApplicationDetail> LoanMedicalApplicationDetails { get; set; } = new Collection<LoanMedicalApplicationDetail>();
        public virtual Collection<LoanPersonalApplicationDetail> LoanPersonalApplicationDetails { get; set; } = new Collection<LoanPersonalApplicationDetail>();
        public virtual Collection<LoanVehicleApplicationDetail> LoanVehicleApplicationDetails { get; set; } = new Collection<LoanVehicleApplicationDetail>();

        public LoanApplication()
        {
        }
    }
}