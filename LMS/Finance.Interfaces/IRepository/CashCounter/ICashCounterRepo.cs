using Finance.Domain;
using Galaxy.Application;
using Galaxy.Domain.Models;
using LMS.Dto;

namespace Finance.Interfaces
{
    public interface ICashCounterRepo : IRepository<CashCounter>
    {
        Task<CashCounter> FetchCashCounterWithOfficerHistory(object id, bool isTracking = false, CancellationToken token = default);
        Task<CashCounter> UpdateCashCounterAsync(CashCounterDto request);
        Task<CashCounter> InsertCashCounterAsync(CashCounter cashCounter);
        Task<User> GetLoggedInUserInformation(string LoggedInUser);
        Task<CashCounter> GetCashCounterById(long cashCounterId, bool isTracking);

    }
}
