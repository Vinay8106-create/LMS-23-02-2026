using Finance.Domain;
using Galaxy.Application;
using Galaxy.Domain.Models;
using LMS.Dto;

namespace Finance.Interfaces
{
    public interface IDepositBookRepo : IRepository<DepositBook>
    {
        Task<DepositBook> InsertDepositBook(DepositBook depositBook);
        Task<DepositBook> UpdateDepositBook(DepositBookDto depositBookDto);
        Task<User> GetLoggedInUserInformation(string LoggedInUser);
        Task DepositBookStatusValidation(DepositBook depositBook, string currentUser);
        Task<DepositBook?> GetDepositBookByDepositBookId(long depositBookId, bool isTracking = false, CancellationToken token = default);
        Task<cashCounterDepositBookDto?> GetAllDepositBookByCashierId(long cashierId, long CashCounterId);

        Task<CashCounterDepositBookSectionDto> GetDepositBooksByCashCounterId(long cashCounterId);
    }
}
