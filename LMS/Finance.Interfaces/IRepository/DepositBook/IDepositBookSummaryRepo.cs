using Finance.Domain;
using Galaxy.Application;

namespace Finance.Interfaces
{
    public interface IDepositBookSummaryRepo : IRepository<DepositBookSummary>
    {
        //Task<List<DepositBookSummary>> GenerateDepositBookSummaryByDepositBookId(long depositBookId);
        //Task<DepositBookSummaries> GetAllDepositBookSummaryByDepositBookId(long depositBookId);
        //Task<DepositBookSummary?> GetDepositBookSummaryByDepositBookSummaryId(long depositBookSummaryId, bool isTracking = false, CancellationToken token = default);
        Task<List<DepositBookSummary>> GetDepositBookSummaryByReceiptMode(string cash, string currentUser, string branchValue, string currencyValue);
        //Task<DepositBookSummary> UpdateDepositBookSummary(DepositBookSummaryDto depositBookSummaryDto);
        //Task<decimal> GetTotalTransactionAmountByReceiptModeAndDepositBookId(string receiptMode, long depositBookId, string currency);
        Task<DepositBookSummary> InsertDepositBookSummary(DepositBookSummary depositBookSummary);
    }
}
