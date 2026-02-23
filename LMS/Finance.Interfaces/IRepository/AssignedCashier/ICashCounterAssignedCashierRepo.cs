using Finance.Domain;
using Galaxy.Application;
using LMS.Dto;

namespace Finance.Interfaces
{
    public interface ICashCounterAssignedCashierRepo : IRepository<CashCounterAssignedCashier>
    {
        Task<CashCounterAssignedCashier> ValidateIfTheCashCounterIsApproved(CashCounterAssignedCashier cashCounterAssignedCashier, IFinanceUow _FinanceUow);
        Task<CashCounterAssignedCashier> ValidateIfSelectedAssignedUserIsAlreadyExists(CashCounterAssignedCashier cashCounterAssignedCashier, IFinanceUow _FinanceUow);
        Task<CashCounterAssignedCashier> UpdateCashier(CashCounterCashierDto request);
        Task<CashCounterAssignedCashier> InsertCashier(CashCounterAssignedCashier cashCounterAssignedCashier);
        Task<CashCounterAssignedCashier?> GetCashierByCashierId(long cashierId, bool isTracking = false, CancellationToken token = default);
        Task<CashCounter?> GetCashierHeaderInformationByCashCounterId(long cashCounterId, bool isTracking = false, CancellationToken token = default);
        Task<CashCounterCashiers?> GetAllCashiersByCashCounterId(long cashCounterId);
    }
}
