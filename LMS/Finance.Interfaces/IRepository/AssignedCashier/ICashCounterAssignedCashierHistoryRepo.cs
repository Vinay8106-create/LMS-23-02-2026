using Finance.Domain;
using Galaxy.Application;
using LMS.Dto;

namespace Finance.Interfaces
{
    public interface ICashCounterAssignedCashierHistoryRepo : IRepository<CashCounterAssignedCashierHistory>
    {
        Task<CashCounterCashierHistorySectionDto> GetCashierHistoryByCashierId(long cashierId);
        Task<CashCounterAssignedCashiers> GetCashCounterAssignedCashierByCashCounterId(long cashCounterId);
    }
}
