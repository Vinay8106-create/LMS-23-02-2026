using Galaxy.Dto;
using LMS.Dto;

namespace Finance.Interfaces
{
    public interface ICreditMemoQueryService
    {
        Task<DDLData> GetCreditMemoSearchInitialData();
        Task<CreditMemoHeaderInformationDto> GetCustomerInformationForCreditMemoByCustomerRefNo(string CustomerRefNo);
        Task<DDL> GetCreditMemoStatusDDL(long creditMemoId);
        Task<DDL> GetCreditMemosByCustomerId(long CustomerId);
        Task<CreditMemoReceiptsDto> GetAllReciptByCreditMemoId(long creditMemoId);
        Task<CreditMemoRefundRequestsDto> GetAllRefundRequestByCreditMemoId(long creditMemoId);
        Task<DDL> GetCreditMemoAssignedOfficerBranchInitialData();
        Task<DDL> GetCreditMemoAssignedOfficerInitialData(string Branch, string status);
        Task<NotesSection> GetAllCreditMemoNotesById(long creditMemoId);
        Task<StatusHistorySection> GetAllCreditMemoStatusHistoryById(long creditMemoId);
        Task<EmailHistorySection> GetAllCreditMemoEmailHistoryById(long creditMemoId);
        Task<List<RemittanceCreditMemo>> GetAllRemittanceByCustomerRefNo(string CustomerRefNo, long CustomerId);
        Task<AssignedOfficerDetails> CreateCreditMemoAssignedOfficer(long creditMemoId);
        Task<NoteDetails> CreateCreditMemoNotes(long creditMemoId);
    }
}
