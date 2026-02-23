using Finance.Domain;
using Galaxy.Dto;
using LMS.Dto;

namespace Finance.Interfaces
{
    public interface ICreditMemoService
    {
        Task<ByteResponse> DownloadCreditMemoResultsAsExcel(CreditMemoSearchDto creditMemoSearch);
        #region Credit Memo Search
        Task<DDLData> GetCreditMemoSearchInitialData();
        Task<CreditMemoSearchDto> CreateCreditMemoSearch();
        Task<SearchResult<CreditMemoSearchResultsDto>> SearchCreditMemosAsync(CreditMemoSearchDto creditMemoSearch);
        #endregion

        #region Credit Memo
        Task<CreditMemoHeaderInformationDto> CreateNewCreditMemo();
        Task<CreditMemoHeaderInformationDto> SaveCreditMemo(CreditMemoHeaderInformationDto creditMemoHeaderInformationDto);
        Task<CreditMemoHeaderInformationDto> GetCreditMemoById(long creditMemoId);
        Task DeleteCreditMemoById(long CreditMemoId);
        Task<DDL> GetCreditMemosByCustomerId(long CustomerId);
        Task<decimal> CalculateCustomerAvailableAmount(CreditMemo creditMemo);
        Task<DDL> GetCreditMemoStatusDDL(long creditMemoId);
        Task<CreditMemoHeaderInformationDto> GetCustomerInformationForCreditMemoByCustomerRefNo(string CustomerRefNo);
        #endregion

        Task<List<RemittanceCreditMemo>> GetAllRemittanceByCustomerRefNo(string CustomerRefNo, long CustomerId);

        #region Self Assign and ReAssign Credit Memo
        Task<AssignedOfficerDetails> SelfAssignCreditMemo(AssignedOfficerDetails assignedOfficerDetails);
        Task<AssignedOfficerDetails> ReAssignCreditMemo(AssignedOfficerDetails assignedOfficerDetails);
        #endregion

        #region CreditMemo Assigned Officer
        Task<AssignedOfficerDetails> CreateCreditMemoAssignedOfficer(long creditMemoId);
        Task<AssignedOfficerSection> GetAllCreditMemoAssignedOfficerHistoryById(long creditMemoId);
        Task<DDL> GetCreditMemoAssignedOfficerBranchInitialData();
        Task<DDL> GetCreditMemoAssignedOfficerInitialData(string Branch, string status);
        #endregion

        #region Credit Memo Status History
        Task<StatusHistorySection> GetAllCreditMemoStatusHistoryById(long creditMemoId);
        #endregion

        #region Credit Memo Email History
        Task<EmailHistorySection> GetAllCreditMemoEmailHistoryById(long creditMemoId);
        #endregion

        #region Credit Memo Refund Request
        Task<CreditMemoRefundRequestsDto> GetAllRefundRequestByCreditMemoId(long creditMemoId);
        #endregion

        #region Credit Memo Receipt
        Task<CreditMemoReceiptsDto> GetAllReciptByCreditMemoId(long creditMemoId);
        #endregion

        #region Credit Memo Notes
        Task<NoteDetails> CreateCreditMemoNotes(long creditMemoId);
        Task<NoteDetails> SaveCreditMemoNotes(NoteDetails noteDetails);
        Task<NotesSection> GetAllCreditMemoNotesById(long creditMemoId);
        #endregion
    }
}
