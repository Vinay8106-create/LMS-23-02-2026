using Galaxy.Dto;
using LMS.Dto;

namespace Finance.Interfaces
{
    public interface ICashCounterService
    {
        Task<DDLData> CashCounterInitialData();
        Task<CashCounterSearch> CreateCashCounterSearch();
        Task<SearchResult<CashCounterSearchResults>> SearchCashCounter(CashCounterSearch request);
        Task<CashCounterDto> CreateCashCounter();
        Task<CashCounterDto> SaveCashCounter(CashCounterDto request);
        Task<CashCounterDto> GetCashCounterById(long cashCounterId);
        Task<NotesDetail> CreateCashCounterNotes(long cashCounterId);
        Task<NotesDetail> SaveCashCounterNotes(NotesDetail request);
        Task<NotesDetailSectionDto> LoadCashCounterNotes(long cashCounterId);
        Task<ScreenAccess> GetScreenAccess(long cashCounterId);
        Task<AssignedOfficer> SelfAssign(AssignedOfficer request);
        Task<AssignedOfficer> ReAssign(AssignedOfficer request);
        Task<DDL> CashCounterAssignedOfficersDDL(string statusValue, string branchValue);
        Task<StatusHistorySectionDto> LoadCashCounterStatusHistories(long cashCounterId);
        Task<EmailHistorySectionDto> LoadCashCounterEmailHistories(long cashCounterId);
        Task<DDLData> CashCounterDepositBookInitialData();
        Task<CashCounterDepositBookSearch> CreateCashCounterDepositBookSearch();
        Task<SearchResult<CashCounterDepositBookSearchResults>> SearchCashCounterDepositBook(CashCounterDepositBookSearch Request);
        Task<CashCounterDepositBookSectionDto> LoadDepositBookByCashCounterId(long cashCounterId);
        Task<CashCounterAssignedCashiers> LoadCashCounterAssignedCashierByCashCounterId(long cashCounterId);
        Task<AssignedOfficerSectionDto> LoadAssignedOfficerHistoryByCashCounterId(long cashCounterId);




        #region Operation Hour
        Task<CashCounterOperationHourDto> GetOperationHourByOperationHourId(long OperationHourId);
        Task<CashCounterOperationHourDto> SaveOperationHour(CashCounterOperationHourDto request);
        Task<CashCounteroperatonHoursDto> SaveOperationHours(CashCounteroperatonHoursDto request);
        Task<CashCounteroperatonHoursDto> GetAllOperationHoursBasedOnCashCounterId(long CashCounterId);
        #endregion
    }
}
