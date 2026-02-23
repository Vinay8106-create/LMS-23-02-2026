using Galaxy.Dto;
using LMS.Dto;
using LMS.Dto.LoanApplications.Model.LoanApplicant;
using LMS.Dto.LoanApplications.Model.LoanApplication;
using System.Threading.Tasks;
namespace LoanMasterModule.Application
{
    public interface ILoanApplicationsService
    {
        #region Loan Eligibility

        Task<LoanEligibilityDto> CreateLoanEligibility();
        Task<LoanEligibilityDto> SaveLoanEligibility(LoanEligibilityDto loanEligibilityDto);
        Task<LoanEligibilityDto> OpenLoanEligibility(long loanEligibilityCustomerId);
        Task<LoanEligibilityDetailDto> GetLoanEligibilityDetails(string request);

        #endregion

        #region Loan Application


        Task<DDLData> GetLoanApplicationInitialData();
        Task<LoanApplicationDto> CreateLoanApplication();
        Task<LoanApplicationDto> SaveLoanApplication(LoanApplicationDto request);
        Task<LoanApplicationSearch> GetLoanApplicationSearch();
        Task<SearchResult<LoanApplicationSearchResults>> SearchLoanApplication(LoanApplicationSearch loanApplicationSearch);
        Task<LoanApplicationDto> OpenLoanApplication(long loanApplicationId);

        #endregion

        #region Loan Application CheckList

        Task<LoanApplicationCheckListSectionDto> LoadLoanApplicationCheckList(long loanApplicationId);
        Task<LoanApplicationCheckListSectionDto> SaveLoanApplicationCheckList(LoanApplicationCheckListDto request);

        #endregion

        #region Loan Application Documents

        Task<LoanApplicationDocumentsDto> OpenLoanApplicationDocument(long loanApplicationDocumentId);
        Task<LoanApplicationDocumentsSectionDto> LoadLoanApplicationDocuments(long loanApplicationId);
        Task<SuccessResponse> SaveLoanApplicationDocument(UploadLoanApplicationDocumentDto request);

        #endregion

        #region Loan Application Fees

        Task<LoanApplicationFeesSectionDto> LoadLoanApplicationFees(long loanApplicationId);
        Task<LoanApplicationFeesSectionDto> SaveLoanApplicationFees(LoanApplicationFeesDto request);

        #endregion

        #region Loan Application Repayment and Amprtization

        Task<decimal> CalculateMonthlyLoanRepaymentAmount(MonthlyEMICalculationDto request);
        Task<DocumentResultDto> CreateLoanAmortization(LoanAmortizationInputsDto request);

        #endregion

        #region Loan Application Progressive Payment

        Task<LoanApplicationProgressivePaymentDto> CreateLoanApplicationProgressivePayment();

        #endregion

        #region LoanApplicant

        Task<DDLData> GetLoanApplicantInitialDataAsync();

        Task<LoanApplicantWithAddressDto> CreateLoanApplicant();

        Task<LoanApplicantWithAddressDto> SaveLoanApplicant(LoanApplicantWithAddressDto request);

        Task<LoanApplicantWithAddressDto> OpenLoanApplicant(long loanApplicantId);

        Task<SuccessResponse> DeleteLoanApplicant(long loanApplicantId);

        Task<LoanApplicantSectionDto> LoadLoanApplicant(long loanApplicationId);

        #endregion

        #region Loan Application Notes

        Task<ApplicationNotesDetail> CreateLoanApplicationNotes(long loanApplicationId);
        Task<ApplicationNotesDetail> SaveLoanApplicationNotes(ApplicationNotesDetail request);
        Task<ApplicationNotesDetailSectionDto> LoadLoanApplicationNotes(long loanApplicationId);

        #endregion

        #region Screen Access, Self and Reassign

        Task<ScreenAccess> GetScreenAccess(long loanApplicationId);
        Task<ApplicationAssignedOfficer> SelfAssign(ApplicationAssignedOfficer request);
        Task<ApplicationAssignedOfficer> ReAssign(ApplicationAssignedOfficer request);
        Task<DDL> GetAllAssignedOfficersDDL(string statusValue, string branchValue);

        #endregion

        #region LoanApplicantEducation

        Task<LoanApplicantEducationDto> CreateLoanApplicantEducation();

        Task<LoanApplicantEducationDto> SaveLoanApplicantEducation(LoanApplicantEducationDto request);

        Task<LoanApplicantEducationDto> OpenLoanApplicantEducation(long loanApplicantEducationId);

        Task<SuccessResponse> DeleteLoanApplicantEducation(long loanApplicantEducationId);

        Task<LoanApplicantEducationSectionDto> LoadLoanApplicantEducation(long loanApplicantId);

        #endregion

        #region LoanApplicantEmployment

        Task<LoanApplicantEmploymentDto> CreateLoanApplicantEmployment();

        Task<LoanApplicantEmploymentDto> SaveLoanApplicantEmployment(LoanApplicantEmploymentDto request);

        Task<LoanApplicantEmploymentDto> OpenLoanApplicantEmployment(long loanApplicantEmploymentId);

        Task<SuccessResponse> DeleteLoanApplicantEmployment(long loanApplicantEmploymentId);

        Task<LoanApplicantEmploymentSectionDto> LoadLoanApplicantEmployment(long loanApplicantId);

        #endregion

        #region LoanApplicationDetails
        Task<DDLData> GetLoanApplicationDetailsInitialData();
        Task<LoanEducationApplicationDetailDto> CreateLoanEducationApplicationDetail();
        Task<LoanEducationApplicationDetailDto> SaveLoanEducationApplicationDetail(LoanEducationApplicationDetailDto request);
        Task<LoanEducationApplicationDetailDto> OpenLoanEducationApplicationDetail(long loanEducationApplicationDetailId);

        Task<LoanHousingApplicationDetailDto> CreateLoanHousingApplicationDetail();
        Task<LoanHousingApplicationDetailDto> SaveLoanHousingApplicationDetail(LoanHousingApplicationDetailDto request);
        Task<LoanHousingApplicationDetailDto> OpenLoanHousingApplicationDetail(long loanHousingApplicationDetailId);

        Task<LoanMedicalApplicationDetailDto> CreateLoanMedicalApplicationDetail();
        Task<LoanMedicalApplicationDetailDto> SaveLoanMedicalApplicationDetail(LoanMedicalApplicationDetailDto request);
        Task<LoanMedicalApplicationDetailDto> OpenLoanMedicalApplicationDetail(long loanMedicalApplicationDetailId);

        Task<LoanPersonalApplicationDetailDto> CreateLoanPersonalApplicationDetail();
        Task<LoanPersonalApplicationDetailDto> SaveLoanPersonalApplicationDetail(LoanPersonalApplicationDetailDto request);
        Task<LoanPersonalApplicationDetailDto> OpenLoanPersonalApplicationDetail(long loanPersonalApplicationDetailId);

        Task<LoanVehicleApplicationDetailDto> CreateLoanVehicleApplicationDetail();
        Task<LoanVehicleApplicationDetailDto> SaveLoanVehicleApplicationDetail(LoanVehicleApplicationDetailDto request);
        Task<LoanVehicleApplicationDetailDto> OpenLoanVehicleApplicationDetail(long loanVehicleApplicationDetailId);

        Task<LoanBusinessApplicationDetailDto> CreateLoanBusinessApplicationDetail();
        Task<LoanBusinessApplicationDetailDto> SaveLoanBusinessApplicationDetail(LoanBusinessApplicationDetailDto request);
        Task<LoanBusinessApplicationDetailDto> OpenLoanBusinessApplicationDetail(long loanBusinessApplicationDetailId);

        Task<LoanAgricultureApplicationDetailDto> CreateLoanAgricultureApplicationDetail();
        Task<LoanAgricultureApplicationDetailDto> SaveLoanAgricultureApplicationDetail(LoanAgricultureApplicationDetailDto request);
        Task<LoanAgricultureApplicationDetailDto> OpenLoanAgricultureApplicationDetail(long loanAgricultureApplicationDetailId);
        #endregion

    }
}
