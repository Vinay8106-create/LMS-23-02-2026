using Galaxy.Dto;
using LMS.Dto;

namespace Finance.Interfaces
{
    public interface IReceiptService
    {
        Task<DDLData> GetSearchReceiptInitialDataAsync();
        Task<ReceiptDto> CreateReceiptAsync(long cashCounterId, long depositBookId, long cashierId);
        Task<ReceiptDto> SaveReceiptAsync(ReceiptDto request);
        Task<ReceiptDto> GetReceiptByIdAsync(long Id);
        Task<RemittanceAllocations> GetRemittanceAllocationsAsync(long receiptId);
        Task<DDLData> GetRemittanceInitialDataAsync();
        Task<Remittances> GetRemittancesByIdAsync(long Id);
        Task<DDLData> GetReceiptDetailInitialDataAsync();
        Task<ReceiptDetails> GetReceiptDetailsByReceiptIdAsync(long Id);
        Task<LoanApplicationSectionDto> LoadLoanApplicationByCustomerId(long CustomerId);
        Task<ByteResponse> ViewReceiptAsync(long receiptId, string clientTimeZone);
        Task<RemittanceDto> CreateRemittanceAsync(long receiptId);
        Task<RemittanceDto> SaveRemittanceAsync(RemittanceDto request);
        Task<List<(long, decimal)>> GetRemittancesAvailableAmountsAsync(List<long> remittanceIds);
    }
}
