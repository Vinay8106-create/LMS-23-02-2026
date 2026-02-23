using Galaxy.Dto;
using LMS.Dto;
using StatusHistorySection = LMS.Dto.StatusHistorySection;

namespace Finance.Interfaces
{
    public interface IDepositBookService
    {

        #region Deposit Book Search InitialData
        Task<DDLData> GetDepositBookSearchInitialData();
        Task<DepositBookSearchDto> GetDepositBookSearch();
        Task<SearchResult<DepositBookSearchResultDto>> SearchDepositBook(DepositBookSearchDto depositBookSearch);
        Task<ByteResponse> GenerateDepositBookSearchResultAsExcel(DepositBookSearchDto depositBookSearch);
        #endregion

        #region Deposit Book
        Task<DDLData> GetDepositBookInitialData();
        Task<DepositBookDto> CreateDepositBook();
        Task<DDL> GetAllCashCounterByBranchValue(string BranchValue);
        Task<DepositBookDto> SaveDepositBook(DepositBookDto depositBookDto);
        Task<DepositBookDto> GetDepositBookByDepositBookId(long DepositBookId);
        #endregion

        #region Deposit Book StatusHistory
        // History
        Task<StatusHistorySection> GetAllDepositBookStatusHistoryByDepositBookId(long DepositBookId);
        //Task<DepositBookReceiptDetails> GetAllReceiptsByDepositBookId(long DepositBookId);

        #endregion

        #region Deposit Book Receipt Search
        Task<DDLData> GetDepositBookReceiptSearchInitialData();
        Task<DepositBookReceiptSearchDto> CreateDepositBookReceiptSearch();
        Task<SearchResult<DepositBookReceiptSearchResultDto>> DepositBookReceiptSearch(DepositBookReceiptSearchDto depositBookSearchDto);
        #endregion

        #region Deposit Book Reconciliation 
        //Task<DepositBookDto> ReconsileDepositBook(DepositBookDto depositBookDto);
        Task<DepositBookDto> GetOpenedDepositBook(string currentUser, string open);
        #endregion
    }
}
