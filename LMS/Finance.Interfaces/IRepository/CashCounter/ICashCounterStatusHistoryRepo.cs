using Finance.Domain;
using Galaxy.Application;
using LMS.Dto;

namespace Finance.Interfaces
{
    public interface ICashCounterStatusHistoryRepo : IRepository<CashCounterStatusHistory>
    {
        Task<StatusHistorySectionDto> GetAllCashCounterStatusHistoryById(long cashCounterId);
    }
}
