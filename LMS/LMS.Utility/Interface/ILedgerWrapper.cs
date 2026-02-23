using ITGAccounts.Dto;
using LMS.Dto;

namespace LMS.Utility {
    public interface ILedgerWrapper {
        Task<AccLedgerTransactionDto> PostLedgerTransaction(LedgerEntry request);
        Task<AccLedgerTransactionDto> PostLedgerTransactionForWorkerServivce(LedgerEntry request, AccApplicationInfo accApplicationInfo);
        Task<AccLedgerTransactionDto> ReverseLedgerTransaction(long accLedgerTransactionId);
        Task<AccLedgerDto> CreateLedger();
        Task<AccLedgerDto> SaveLedger(AccLedgerDto request);
        Task<AccLedgerDto> GetAccLedgerById(long request);
        Task ReversePostedLedgerTransaction(long id, string receiptLedger);
        Task<decimal> GetAvailableBalanceOfLedgerByTransactionCriteria(AccLedgerTransactionSearchDto request);
        Task<List<AccLedgerTransactionSearchResultDto>> GetAllLedgerTransactionByTransactionCriteria(AccLedgerTransactionSearchDto request);
        Task<DateOnly?> GetLastEffectiveDateByTransactionCriteria(AccLedgerTransactionSearchDto request);
        Task<AccLedgerTransactionDto> PostLedgerTransactionMulti(LedgerEntryRequest request);
    }
}
