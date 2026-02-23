using Finance.Domain;
using Galaxy.Application;
using Galaxy.Dto;
using LMS.Dto;

namespace Finance.Interfaces
{
    public interface ICreditMemoRepo : IRepository<CreditMemo>
    {
        Task<decimal> GetAllReceiptTotalAmountByCreditMemoId(long creditMemoId);
        Task<CreditMemoReceiptsDto> GetAllReciptByCreditMemoId(long creditMemoId);
        Task<CreditMemoRefundRequestsDto> GetAllRefundRequestByCreditMemoId(long creditMemoId);
        Task<decimal> GetAllRefundRequestTotalAmountByCreditMemoId(long creditMemoId);
        Task<CreditMemo> GetCreditMemoById(long creditMemoId, bool istracking = false);
        Task<CreditMemo> GetCreditMemoIsAlreadyInProgress(CreditMemo creditMemo);
        Task<DDL> GetCreditMemosByCustomerId(long CustomerId);
        Task<List<RemittanceCreditMemo>> GetRemittanceDetailBasedOnCustomer(long CustomerId, string CustomerRefNo);
        Task<string> GetUserNameByLoginId(string currentUser);
        Task<CreditMemo> InsertCreditMemo(CreditMemo creditMemo);
        Task<CreditMemo> UpdateCreditMemo(CreditMemoHeaderInformationDto creditMemo);
    }
}
