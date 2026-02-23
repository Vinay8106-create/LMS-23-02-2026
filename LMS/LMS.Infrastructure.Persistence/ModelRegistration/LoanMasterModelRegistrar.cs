using LMS.Persistenc;
using LoanMasterModule.Domain;
using Master.Domain;
using Microsoft.EntityFrameworkCore;

namespace LMS.Persistence
{
    public static class LoanMasterModelRegistrar
    {
        public static void RegisterEntityForModelCreation(ModelBuilder modelBuilder)
        {
            RegisterLoanMasterDraftEntityForModelCreation(modelBuilder);
            RegisterLoanMasterEntityForModelCreation(modelBuilder);
            RegisterLoanApplicationEntityForModelCreation(modelBuilder);
            RegisterLoanEligibilityEntityForModelCreation(modelBuilder);
            RegisterViewsForSearch(modelBuilder);
            RegisterMasterEntityForModelCreation(modelBuilder);
            RegisterLoanApplicantEntityForModelCreation(modelBuilder);
            RegisterLoanApplicationDetailsEntityForModelCreation(modelBuilder);
            RegisterLoanAccountEntityForModelCreation(modelBuilder);
        }

        // LoanMasterDraft
        private static void RegisterLoanMasterDraftEntityForModelCreation(ModelBuilder modelBuilder)
        {
            new LoanMasterDraftConfiguration().Configure(modelBuilder.Entity<LoanMasterDraft>());
            new LoanMasterCheckListDraftConfiguration().Configure(modelBuilder.Entity<LoanMasterCheckListDraft>());
            new LoanMasterDocumentDraftConfiguration().Configure(modelBuilder.Entity<LoanMasterDocumentDraft>());
            new LoanMasterDraftAssignedOfficerConfiguration().Configure(modelBuilder.Entity<LoanMasterDraftAssignedOfficer>());
            new LoanMasterDraftDetailConfiguration().Configure(modelBuilder.Entity<LoanMasterDraftDetail>());
            new LoanMasterDraftEmailHistoryConfiguration().Configure(modelBuilder.Entity<LoanMasterDraftEmailHistory>());
            new LoanMasterDraftNotesConfiguration().Configure(modelBuilder.Entity<LoanMasterDraftNotes>());
            new LoanMasterDraftStatusHistoryConfiguration().Configure(modelBuilder.Entity<LoanMasterDraftStatusHistory>());
            new LoanMasterFeeDraftConfiguration().Configure(modelBuilder.Entity<LoanMasterFeeDraft>());
            new LoanMasterAmountTypeDraftConfiguration().Configure(modelBuilder.Entity<LoanMasterAmountTypeDraft>());
        }

        // Loan Master
        private static void RegisterLoanMasterEntityForModelCreation(ModelBuilder modelBuilder)
        {
            new LoanMasterAmountTypeConfiguration().Configure(modelBuilder.Entity<LoanMasterAmountType>());
            new LoanMasterConfiguration().Configure(modelBuilder.Entity<LoanMaster>());
            new LoanMasterCheckListConfiguration().Configure(modelBuilder.Entity<LoanMasterCheckList>());
            new LoanMasterDetailConfiguration().Configure(modelBuilder.Entity<LoanMasterDetail>());
            new LoanMasterDocumentConfiguration().Configure(modelBuilder.Entity<LoanMasterDocument>());
            new LoanMasterFeeConfiguration().Configure(modelBuilder.Entity<LoanMasterFee>());
        }

        // Loan Application
        private static void RegisterLoanApplicationEntityForModelCreation(ModelBuilder modelBuilder)
        {
            new LoanApplicationConfiguration().Configure(modelBuilder.Entity<LoanApplication>());
            new LoanApplicationAmountTypeConfiguration().Configure(modelBuilder.Entity<LoanApplicationAmountType>());
            new LoanApplicationAssetsConfiguration().Configure(modelBuilder.Entity<LoanApplicationAssets>());
            new LoanApplicationAssignedOfficerConfiguration().Configure(modelBuilder.Entity<LoanApplicationAssignedOfficer>());
            new LoanApplicationCheckListConfiguration().Configure(modelBuilder.Entity<LoanApplicationCheckList>());
            new LoanApplicationCollateralConfiguration().Configure(modelBuilder.Entity<LoanApplicationCollateral>());
            new LoanApplicationCommitmentsDetailsConfiguration().Configure(modelBuilder.Entity<LoanApplicationCommitmentsDetails>());
            new LoanApplicationDisbursementBankConfiguration().Configure(modelBuilder.Entity<LoanApplicationDisbursementBank>());
            new LoanApplicationDocumentsConfiguration().Configure(modelBuilder.Entity<LoanApplicationDocuments>());
            new LoanApplicationEmailHistoryConfiguration().Configure(modelBuilder.Entity<LoanApplicationEmailHistory>());
            new LoanApplicationFeesConfiguration().Configure(modelBuilder.Entity<LoanApplicationFees>());
            new LoanApplicationGuarantorConfiguration().Configure(modelBuilder.Entity<LoanApplicationGuarantor>());
            new LoanApplicationIncomeDetailsConfiguration().Configure(modelBuilder.Entity<LoanApplicationIncomeDetails>());
            new LoanApplicationIncomeDocumentsConfiguration().Configure(modelBuilder.Entity<LoanApplicationIncomeDocuments>());
            new LoanApplicationLiabilitiesConfiguration().Configure(modelBuilder.Entity<LoanApplicationLiabilities>());
            new LoanApplicationMessageConfiguration().Configure(modelBuilder.Entity<LoanApplicationMessage>());
            new LoanApplicationNotesConfiguration().Configure(modelBuilder.Entity<LoanApplicationNotes>());
            new LoanApplicationPaymentConfiguration().Configure(modelBuilder.Entity<LoanApplicationPayment>());
            new LoanApplicationProgressivePaymentConfiguration().Configure(modelBuilder.Entity<LoanApplicationProgressivePayment>());
            new LoanApplicationRepaymentMethodConfiguration().Configure(modelBuilder.Entity<LoanApplicationRepaymentMethod>());
            new LoanApplicationStatusHistoryConfiguration().Configure(modelBuilder.Entity<LoanApplicationStatusHistory>());
        }

        // Loan Eligibility
        private static void RegisterLoanEligibilityEntityForModelCreation(ModelBuilder modelBuilder)
        {
            new LoanEligibilityCustomerConfiguration().Configure(modelBuilder.Entity<LoanEligibilityCustomer>());
            new LoanEligibilityCheckConfiguration().Configure(modelBuilder.Entity<LoanEligibilityCheck>());
        }

        // Master
        private static void RegisterMasterEntityForModelCreation(ModelBuilder modelBuilder)
        {
            new AddressConfiguration().Configure(modelBuilder.Entity<Address>());
            new PhotoFileConfiguration().Configure(modelBuilder.Entity<PhotoFile>());
        }

        // Loan Applicant
        private static void RegisterLoanApplicantEntityForModelCreation(ModelBuilder modelBuilder)
        {
            new LoanApplicantConfiguration().Configure(modelBuilder.Entity<LoanApplicant>());
            new LoanApplicantEducationConfiguration().Configure(modelBuilder.Entity<LoanApplicantEducation>());
            new LoanApplicantEmploymentConfiguration().Configure(modelBuilder.Entity<LoanApplicantEmployment>());
        }

        // Loan Account
        private static void RegisterLoanAccountEntityForModelCreation(ModelBuilder modelBuilder)
        {
            new LoanAccountConfiguration().Configure(modelBuilder.Entity<LoanAccount>());
        }

        // Loan Application Details
        private static void RegisterLoanApplicationDetailsEntityForModelCreation(ModelBuilder modelBuilder)
        {
            new LoanEducationApplicationDetailConfiguration().Configure(modelBuilder.Entity<LoanEducationApplicationDetail>());
            new LoanHousingApplicationDetailConfiguration().Configure(modelBuilder.Entity<LoanHousingApplicationDetail>());
            new LoanMedicalApplicationDetailConfiguration().Configure(modelBuilder.Entity<LoanMedicalApplicationDetail>());
            new LoanPersonalApplicationDetailConfiguration().Configure(modelBuilder.Entity<LoanPersonalApplicationDetail>());
            new LoanVehicleApplicationDetailConfiguration().Configure(modelBuilder.Entity<LoanVehicleApplicationDetail>());
            new LoanBusinessApplicationDetailConfiguration().Configure(modelBuilder.Entity<LoanBusinessApplicationDetail>());
            new LoanAgricultureApplicationDetailConfiguration().Configure(modelBuilder.Entity<LoanAgricultureApplicationDetail>());
        }

        // Views for Search
        private static void RegisterViewsForSearch(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<LoanMasterDraftSearchViewModel>(entity => {
                entity.HasNoKey();
                entity.ToView("vw_LoanMasterDraftSearch");
            });

            modelBuilder.Entity<LoanMasterSearchViewModel>(entity => {
                entity.HasNoKey();
                entity.ToView("vw_LoanMasterSearch");
            });
            modelBuilder.Entity<LoanApplicationSearchViewModel>(entity => {
                entity.HasNoKey();
                entity.ToView("vw_LoanApplicationSearch");
            });
        }
    }
}
