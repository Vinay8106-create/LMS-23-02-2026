using Galaxy.Dto;
using LMS.Dto;

namespace Finance.Interfaces
{
    public interface IAssignedCashierService
    {
        // Search
        Task<DDLData> GetCashierSearchInitialData();
        Task<CashierSearchDto> GetCashierSearch();
        Task<SearchResult<CashierSearchResultsDto>> SearchCashier(CashierSearchDto cashierSearch);
        Task<ByteResponse> GenerateCashierSearchResultAsCSV(CashierSearchDto cashierSearch);
        Task<ByteResponse> GenerateCashierSearchResultAsPDF(CashierSearchDto cashierSearch);

        // Assigned Cashier
        Task<DDLData> GetCashierInitialData();
        Task<DDLData> GetAllCashiersByCashCounterBranch(String branch);
        Task<CashCounterCashierDto> CreateCashierForCashCounter();
        Task<CashCounterCashierDto> SaveCashierForCashCounter(CashCounterCashierDto cashCounterCashierDto);
        Task<CashCounterCashierDto> GetCashierByCashierId(long cashierId);
        Task<CashCounterHeaderDto> GetCashierHeaderInformationByAssignedCashierId(long CashierId);


        // Get List
        Task<CashCounterCashiers> GetAllCashiersByCashCounterId(long CashCounterId);
        Task<CashCounterCashierHistorySectionDto> GetCashierHistoryByCashierId(long CashierId);
        Task<cashCounterDepositBookDto> GetAllDepositBookByCashierId(long CashierId, long CashCounterId);
    }
}
