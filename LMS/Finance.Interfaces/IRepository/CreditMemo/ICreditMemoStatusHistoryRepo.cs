using Finance.Domain;
using Galaxy.Application;
using LMS.Dto;

namespace Finance.Interfaces
{
    public interface ICreditMemoStatusHistoryRepo : IRepository<CreditMemoStatusHistory>
    {
        Task<StatusHistorySection> GetAllCreditMemoStatusHistoryById(long creditMemoId);
    }
}
