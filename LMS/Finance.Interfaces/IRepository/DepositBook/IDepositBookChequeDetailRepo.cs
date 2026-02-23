using Finance.Domain;
using Galaxy.Application;

namespace Finance.Interfaces
{
    public interface IDepositBookChequeDetailRepo : IRepository<DepositBookChequeDetail>
    {
        Task<List<DepositBookChequeDetail>> GetAllDepositBookChequeDetailByLoggerInUser(string currentUser, long depositBookId);

    }
}
