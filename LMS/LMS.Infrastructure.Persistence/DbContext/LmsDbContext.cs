using Finance.Domain;
using Galaxy.Domain.Models;
using Galaxy.Infra;
using Galaxy.Infra.EntityConfig;
using Galaxy.Workflow.Runtime.Infra;
using Galaxy.Workflow.Template.Infra;
using LoanMasterModule.Domain;
using Master.Domain;
using Microsoft.EntityFrameworkCore;

namespace LMS.Persistence
{
    public class LmsDbContext : ITGDbContext
    {
        public LmsDbContext(DbContextOptions<LmsDbContext> options, IServiceProvider serviceProvider) : base(options, serviceProvider)
        {
        }

        #region Loan Account Domain DbSets
        public DbSet<LoanAccount> LoanAccounts { get; set; }
        #endregion

        #region LoanMaster Domain DbSets

        #region Loan Master Draft 
        public DbSet<LoanMasterDraft> LoanMasterDrafts { get; set; }
        public DbSet<LoanMasterCheckListDraft> LoanMasterCheckListDrafts { get; set; }
        public DbSet<LoanMasterDocumentDraft> LoanMasterDocumentDrafts { get; set; }
        public DbSet<LoanMasterDraftAssignedOfficer> LoanMasterDraftAssignedOfficers { get; set; }
        public DbSet<LoanMasterDraftDetail> LoanMasterDraftDetails { get; set; }
        public DbSet<LoanMasterFeeDraft> LoanMasterFeeDrafts { get; set; }
        public DbSet<LoanMasterDraftStatusHistory> LoanMasterDraftStatusHistories { get; set; }
        public DbSet<LoanMasterDraftNotes> LoanMasterDraftNotes { get; set; }
        public DbSet<LoanMasterDraftEmailHistory> LoanMasterDraftEmailHistories { get; set; }
        public DbSet<LoanMasterDraftSearchViewModel> LoanMasterDraftSearch { get; set; }
        public DbSet<LoanMasterAmountTypeDraft> LoanMasterAmountTypeDrafts { get; set; }
        #endregion

        #region Loan Master
        public DbSet<LoanMaster> LoanMasters { get; set; }
        public DbSet<LoanMasterSearchViewModel> LoanMasterSearch { get; set; }
        public DbSet<LoanMasterAmountType> LoanMasterAmountTypes { get; set; }
        public DbSet<LoanMasterCheckList> LoanMasterCheckLists { get; set; }
        public DbSet<LoanMasterDetail> LoanMasterDetails { get; set; }
        public DbSet<LoanMasterDocument> LoanMasterDocuments { get; set; }
        public DbSet<LoanMasterFee> LoanMasterFees { get; set; }
        #endregion

        #region Loan Application DbSets

        public DbSet<LoanEligibilityCustomer> LoanEligibilityCustomers { get; set; }
        public DbSet<LoanEligibilityCheck> LoanEligibilityChecks { get; set; }
        public DbSet<LoanApplicationSearchViewModel> LoanApplicationSearch { get; set; }

        #region Loan Application
        public DbSet<LoanApplication> LoanApplications { get; set; }
        public DbSet<LoanApplicationAmountType> LoanApplicationAmountTypes { get; set; }
        public DbSet<LoanApplicationAssets> LoanApplicationAssets { get; set; }
        public DbSet<LoanApplicationAssignedOfficer> LoanApplicationAssignedOfficers { get; set; }
        public DbSet<LoanApplicationCheckList> LoanApplicationCheckLists { get; set; }
        public DbSet<LoanApplicationCollateral> LoanApplicationCollaterals { get; set; }
        public DbSet<LoanApplicationCommitmentsDetails> LoanApplicationCommitmentsDetails { get; set; }
        public DbSet<LoanApplicationDisbursementBank> LoanApplicationDisbursementBanks { get; set; }
        public DbSet<LoanApplicationDocuments> LoanApplicationDocuments { get; set; }
        public DbSet<LoanApplicationEmailHistory> LoanApplicationEmailHistories { get; set; }
        public DbSet<LoanApplicationFees> LoanApplicationFees { get; set; }
        public DbSet<LoanApplicationGuarantor> LoanApplicationGuarantors { get; set; }
        public DbSet<LoanApplicationIncomeDetails> LoanApplicationIncomeDetails { get; set; }
        public DbSet<LoanApplicationIncomeDocuments> LoanApplicationIncomeDocuments { get; set; }
        public DbSet<LoanApplicationLiabilities> LoanApplicationLiabilities { get; set; }
        public DbSet<LoanApplicationMessage> LoanApplicationMessages { get; set; }
        public DbSet<LoanApplicationNotes> LoanApplicationNotes { get; set; }
        public DbSet<LoanApplicationPayment> LoanApplicationPayments { get; set; }
        public DbSet<LoanApplicationProgressivePayment> LoanApplicationProgressivePayments { get; set; }
        public DbSet<LoanApplicationRepaymentMethod> LoanApplicationRepaymentMethod { get; set; }
        public DbSet<LoanApplicationStatusHistory> LoanApplicationStatusHistories { get; set; }
        #endregion

        #region Loan Applicant
        public DbSet<LoanApplicant> LoanApplicants { get; set; }
        public DbSet<LoanApplicantEducation> LoanApplicantEducations { get; set; }
        public DbSet<LoanApplicantEmployment> LoanApplicantEmployments { get; set; }
        #endregion

        #region LoanApplicationDetails
        public DbSet<LoanAgricultureApplicationDetail> LoanAgricultureApplicationDetails { get; set; }
        public DbSet<LoanBusinessApplicationDetail> LoanBusinessApplicationDetails { get; set; }
        public DbSet<LoanEducationApplicationDetail> LoanEducationApplicationDetails { get; set; }
        public DbSet<LoanHousingApplicationDetail> LoanHousingApplicationDetails { get; set; }
        public DbSet<LoanMedicalApplicationDetail> LoanMedicalApplicationDetails { get; set; }
        public DbSet<LoanPersonalApplicationDetail> LoanPersonalApplicationDetails { get; set; }
        public DbSet<LoanVehicleApplicationDetail> LoanVehicleApplicationDetails { get; set; }
        #endregion
        #endregion

        #endregion

        #region Master Domain DbSets
        public DbSet<Customer> Customers { get; set; }
        public DbSet<CustomerBankDetail> CustomerBankDetails { get; set; }
        public DbSet<CustomerSearchViewModel> CustomerSearch { get; set; }
        public DbSet<VendorContact> VendorContacts { get; set; }
        public DbSet<VendorBankDetail> VendorBankDetails { get; set; }
        public DbSet<VendorSearchViewModel> VendorSearch { get; set; }
        #endregion

        #region Finance Domain DbSets

        #region Cash Counter
        public DbSet<CashCounter> CashCounters { get; set; }
        public DbSet<CashCounterAssignedOfficerHistory> cashCounterAssignedOfficerHistories { get; set; }
        public DbSet<CashCounterEmailHistory> cashCounterEmailHistories { get; set; }
        public DbSet<CashCounterNotes> CashCounterNotes { get; set; }
        public DbSet<CashCounterStatusHistory> cashCounterStatusHistories { get; set; }
        public DbSet<CashCounterTiming> cashCounterTimings { get; set; }
        public DbSet<VwCashCounterSearch> vwCashCounterSearch { get; set; }
        public DbSet<CashCounterDepositBookViewModel> CashCounterDepositBookViewModel { get; set; }
        #endregion

        #region Assigned Cashier
        public DbSet<CashCounterAssignedCashier> cashCounterAssignedCashiers { get; set; }
        public DbSet<CashCounterAssignedCashierHistory> cashCounterAssignedCashierHistories { get; set; }
        public DbSet<CashierSearchViewModel> cashierSearchViewModels { get; set; }
        #endregion

        #region Deposit Book
        public DbSet<DepositBook> DepositBooks { get; set; }
        public DbSet<DepositBookChequeDetail> DepositBookChequeDetails { get; set; }
        public DbSet<DepositBookEmailHistory> DepositBookEmailHistories { get; set; }
        public DbSet<DepositBookNotes> DepositBookNotes { get; set; }
        public DbSet<DepositBookStatusHistory> DepositBookStatusHistories { get; set; }
        public DbSet<DepositBookSummary> DepositBookSummaries { get; set; }
        public DbSet<DepositBookSummaryDenomination> DepositBookSummaryDenominations { get; set; }
        public DbSet<DepositBookSearchViewModel> DepositBookSearchViewModels { get; set; }
        public DbSet<DepositBookReceiptSearchViewModel> DepositBookReceiptSearchViewModels { get; set; }
        #endregion

        #region Receipt
        public DbSet<Receipt> Receipts { get; set; }
        public DbSet<ReceiptDetail> ReceiptDetails { get; set; }
        public DbSet<ReceiptStatusHistory> ReceiptStatusHistories { get; set; }
        public DbSet<Remittance> Remittances { get; set; }
        public DbSet<ReceiptSearchViewModel> ReceiptSearchViewModels { get; set; }
        #endregion

        #region Tax
        public DbSet<Tax> Taxs { get; set; }
        public DbSet<TaxHistory> TaxHistories { get; set; }
        public DbSet<TaxSearchViewModel> TaxSearchViewModels { get; set; }
        #endregion

        #region Credit Memo
        public DbSet<CreditMemo> CreditMemos { get; set; }
        public DbSet<CreditMemoViewModel> CreditMemoViewModels { get; set; }
        public DbSet<CreditMemoAssignedOfficerHistory> CreditMemoAssignedOfficerHistories { get; set; }
        public DbSet<CreditMemoEmailHistory> CreditMemoEmailHistories { get; set; }
        public DbSet<CreditMemoNotes> CreditMemoNotes { get; set; }
        public DbSet<CreditMemoStatusHistory> CreditMemoStatusHistories { get; set; }
        public DbSet<RemittanceAllocation> RemittanceAllocations { get; set; }
        #endregion Refund Request

        #region Refund Request
        public DbSet<RefundRequest> RefundRequests { get; set; }
        public DbSet<RefundRequestDetail> RefundRequestDetails { get; set; }
        public DbSet<RefundRequestPayment> RefundRequestPayments { get; set; }
        public DbSet<RefundRequestPaymentBank> RefundRequestPaymentBanks { get; set; }
        public DbSet<RefundRequestNotes> RefundRequestNotes { get; set; }
        public DbSet<RefundRequestStatusHistory> RefundRequestStatusHistories { get; set; }
        public DbSet<RefundRequestAssignedOfficerHistory> RefundRequestAssignedOfficerHistories { get; set; }
        public DbSet<RefundRequestEmailHistory> RefundRequestEmailHistories { get; set; }
        public DbSet<RefundRequestSearchViewModel> RefundRequestViewModels { get; set; }
        #endregion

        #region Change Receipt Events
        public DbSet<ChangeReceipt> ChangeReceipts { get; set; }
        public DbSet<ChangeRemittance> ChangeRemittances { get; set; }
        public DbSet<ChangeReceiptDetail> ChangeReceiptDetails { get; set; }
        public DbSet<ChangeReceiptAssignedOfficerHistory> ChangeReceiptAssignedOfficerHistories { get; set; }
        public DbSet<ChangeReceiptStatusHistory> ChangeReceiptStatusHistories { get; set; }
        public DbSet<ChangeReceiptEmailHistory> ChangeReceiptEmailHistories { get; set; }
        public DbSet<ChangeReceiptNotes> ChangeReceiptNotes { get; set; }
        public DbSet<ChangeReceiptSearchViewModel> ChangeReceiptSearchViewModels { get; set; }
        #endregion

        #region PenaltyWaiver
        public DbSet<PenaltyWaiverViewModel> PenaltyWaiverViewModels { get; set; }
        public DbSet<PenaltyWaiverRequest> PenaltyWaiverRequests { get; set; }
        public DbSet<PenaltyWaiverRequestAssignedOfficer> PenaltyWaiverRequestAssignedOfficers { get; set; }
        public DbSet<PenaltyWaiverRequestDetail> PenaltyWaiverRequestDetails { get; set; }
        public DbSet<PenaltyWaiverRequestDocument> PenaltyWaiverRequestDocuments { get; set; }
        public DbSet<PenaltyWaiverRequestEmailHistory> PenaltyWaiverRequestEmailHistories { get; set; }
        public DbSet<PenaltyWaiverRequestNotes> PenaltyWaiverRequestNotes { get; set; }
        public DbSet<PenaltyWaiverRequestStatusHistory> PenaltyWaiverRequestStatusHistories { get; set; }
        #endregion

        #endregion

        public override void RegisterEntityForModelCreation(ModelBuilder modelBuilder)
        {
            MasterModelRegistrar.RegisterEntityForModelCreation(modelBuilder);
            LoanMasterModelRegistrar.RegisterEntityForModelCreation(modelBuilder);
            FinanceModelRegistrar.RegisterEntityForModelCreation(modelBuilder);

            // Galaxy Framework Registrations below 3
            RegisterUserConfigurationEntityForModelCreation(modelBuilder);
            modelBuilder.RegisterWorkflowTemplateEntityForModelCreation();
            modelBuilder.RegisterWorkflowRuntimeEntityForModelCreation();
            // Upto Above

            base.RegisterEntityForModelCreation(modelBuilder);
        }

        // this are 
        public virtual void RegisterUserConfigurationEntityForModelCreation(ModelBuilder modelBuilder)
        {
            new UserConfiguration(configuration).Configure(modelBuilder.Entity<User>());
        }
    }
}
