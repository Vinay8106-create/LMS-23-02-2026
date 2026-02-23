using Finance.Domain;
using Galaxy.Application;
using LMS.Dto;

namespace Finance.Interfaces
{
    public interface ICashCounterEmailHistoryRepo : IRepository<CashCounterEmailHistory>
    {
        Task<EmailHistorySectionDto> GetAllCashCounterEmailHistoryById(long cashCounterId);
    }
}
