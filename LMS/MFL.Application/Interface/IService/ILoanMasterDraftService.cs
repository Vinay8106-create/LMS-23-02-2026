using Galaxy.Dto;
using LMS.Dto;
using System.Threading.Tasks;

namespace LoanMasterModule.Application
{
    public interface ILoanMasterDraftService
    {
        #region Loan Master Draft Initial Data and Search
        Task<DDLData> GetLoanMasterDraftInitialData();
        Task<LoanMasterDraftSearch> GetLoanMasterDraftSearch();
        Task<SearchResult<LoanMasterDraftSearchResults>> SearchLoanMasterDraft(LoanMasterDraftSearch loanMasterDraftSearch);
        #endregion

        #region Loan Master Draft
        Task<LoanMasterDraftDto> CreateLoanMasterDraft();
        Task<stringDto> GetLoanCodeByLoanType(string loanCode);
        Task<LoanMasterDraftDto> SaveLoanMasterDraft(LoanMasterDraftDto loanMasterDraftDto);
        Task<LoanMasterDraftDto> OpenLoanMasterDraft(long loanMasterDraftId);
        #endregion

        #region Loan Master Draft Detail
        Task<LoanMasterDraftDetailDto> CreateLoanMasterDraftDetail();
        Task<LoanMasterDraftDetailDto> SaveLoanMasterDraftDetail(LoanMasterDraftDetailDto loanMasterDraftDetailDto);
        Task<LoanMasterDraftDetailDto> OpenLoanMasterDraftDetail(long loanMasterDraftDetailId);
        Task<SuccessResponse> DeleteLoanMasterDraftDetail(long loanMasterDraftDetailId);
        Task<LoanMasterDraftDetailSectionDto> LoadLoanMasterDraftDetail(long loanMasterDraftDetailId);
        #endregion

        #region Loan Master Fee Draft 
        Task<LoanMasterFeeDraftDto> CreateLoanMasterFeeDraft();
        Task<LoanMasterFeeDraftDto> SaveLoanMasterFeeDraft(LoanMasterFeeDraftDto loanMasterFeeDraftDto);
        Task<LoanMasterFeeDraftDto> OpenLoanMasterFeeDraft(long loanMasterFeeDraftId);
        Task<SuccessResponse> DeleteLoanMasterFeeDraft(long loanMasterFeeDraftId);
        Task<LoanMasterFeeDraftSectionDto> LoadLoanMasterFeeDraft(long loanMasterDraftId);
        #endregion

        #region Loan Master Document Draft
        Task<LoanMasterDocumentDraftDto> CreateLoanMasterDocumentDraft(string request);
        Task<LoanMasterDocumentDraftDto> SaveLoanMasterDocumentDraft(LoanMasterDocumentDraftDto loanMasterDocumentDraftDto);
        Task<LoanMasterDocumentDraftDto> OpenLoanMasterDocumentDraft(long loanMasterDocumentDraftId);
        Task<SuccessResponse> DeleteLoanMasterDocumentDraft(long loanMasterDocumentDraftId);
        Task<LoanMasterDocumentDraftSectionDto> LoadLoanMasterDocumentDraft(long loanMasterDraftId);
        #endregion
             

        #region Loan Master CheckList Draft
        Task<LoanMasterCheckListDraftDto> CreateLoanMasterCheckListDraft(string request);
        Task<LoanMasterCheckListDraftDto> SaveLoanMasterCheckListDraft(LoanMasterCheckListDraftDto loanMasterCheckListDraftDto);
        Task<LoanMasterCheckListDraftDto> OpenLoanMasterCheckListDraft(long loanMasterCheckListDraftId);
        Task<SuccessResponse> DeleteLoanMasterCheckListDraft(long loanMasterCheckListDraftId);
        Task<LoanMasterCheckListDraftSectionDto> LoadLoanMasterCheckListDraft(long loanMasterDraftId);
        #endregion


        #region Loan Master AmountType Draft 
        Task<LoanMasterAmountTypeDraftDto> CreateLoanMasterAmountTypeDraft();
        Task<LoanMasterAmountTypeDraftDto> SaveLoanMasterAmountTypeDraft(LoanMasterAmountTypeDraftDto loanMasterAmountTypeDraftDto);
        Task<LoanMasterAmountTypeDraftDto> OpenLoanMasterAmountTypeDraft(long loanMasterAmountTypeDraftId);
        Task<SuccessResponse> DeleteLoanMasterAmountTypeDraft(long loanMasterAmountTypeDraftId);
        Task<LoanMasterAmountTypeDraftSectionDto> LoadLoanMasterAmountTypeDraft(long loanMasterDraftId);
        #endregion

        #region Loan Master Draft Notes
        Task<NotesDetail> CreateLoanMasterDraftNotes(long loanMasterDraftId);
        Task<NotesDetail> SaveLoanMasterDraftNotes(NotesDetail request);
        Task<NotesDetailSectionDto> LoadLoanMasterDraftNotes(long loanMasterDraftId);
        #endregion

        #region Loan Master Draft Status History
        Task<StatusHistorySectionDto> LoadLoanMasterDraftStatusHistory(long loanMasterDraftId);
        #endregion

        #region Loan Master Draft Assigned Officer
        Task<AssignedOfficerSectionDto> LoadLoanMasterDraftAssignedOfficer(long loanMasterDraftId);
        #endregion
        Task<ScreenAccess> GetScreenAccess(long LoanMasterDraftId);
        Task<AssignedOfficer> SelfAssign(AssignedOfficer request);
        Task<AssignedOfficer> ReAssign(AssignedOfficer request);
        Task<AssignedOfficer> GetAllLoanMasterDraftAssignedOfficer(string statusValue, long loanMasterDraftId);

        Task<LoanMasterSearch> GetLoanMasterSearch();
        Task<SearchResult<LoanMasterSearchResults>> SearchLoanMaster(LoanMasterSearch loanMasterSearch);
        Task<LoanMasterDto> OpenLoanMaster(long loanMasterId);
        Task<LoanMasterDetailDto> OpenLoanMasterDetail(long loanMasterDetailId);
        Task<LoanMasterDetailSectionDto> LoadLoanMasterDetail(long loanMasterId);
        Task<LoanMasterFeeDto> OpenLoanMasterFee(long loanMasterFeeId);
        Task<LoanMasterFeeSectionDto> LoadLoanMasterFee(long loanMasterId);
        Task<LoanMasterDocumentDto> OpenLoanMasterDocument(long loanMasterDocumentId);
        Task<LoanMasterDocumentSectionDto> LoadLoanMasterDocument(long loanMasterId);
        Task<LoanMasterAmountTypeDto> OpenLoanMasterAmountType(long loanMasterAmountTypeId);
        Task<LoanMasterAmountTypeSectionDto> LoadLoanMasterAmountType(long loanMasterId);
        Task<LoanMasterCheckListDto> OpenLoanMasterCheckList(long loanMasterCheckListId);
        Task<LoanMasterCheckListSectionDto> LoadLoanMasterCheckList(long loanMasterId);

    }
}
