using Finance.Domain;
using Galaxy.Application;
using LMS.Dto;

namespace Finance.Interfaces
{
    public interface IDepositBookStatusHistoryRepo : IRepository<DepositBookStatusHistory>
    {
        Task<StatusHistorySection> GetAllDepositBookStatusHistoryByDepositBookId(long depositBookId);
    }
}
