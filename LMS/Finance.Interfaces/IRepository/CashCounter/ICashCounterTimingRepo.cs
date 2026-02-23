using Finance.Domain;
using Galaxy.Application;
using LMS.Dto;

namespace Finance.Interfaces
{
    public interface ICashCounterTimingRepo : IRepository<CashCounterTiming>
    {
        Task<CashCounteroperatonHoursDto> GetOperationHoursBasedOnCashCounterId(long cashCounterId);
        Task<CashCounterTiming> InsertOperationHourAsync(CashCounterTiming operationHour);
        Task<CashCounterTiming> UpdateOperationHourAsync(CashCounterOperationHourDto request);
    }
}
