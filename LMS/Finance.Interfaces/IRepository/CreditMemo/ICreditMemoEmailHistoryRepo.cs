using Finance.Domain;
using Galaxy.Application;
using LMS.Dto;

namespace Finance.Interfaces
{
    public interface ICreditMemoEmailHistoryRepo : IRepository<CreditMemoEmailHistory>
    {
        Task<EmailHistorySection> GetAllCreditMemoEmailHistoryById(long creditMemoId);
    }
}
