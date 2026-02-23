using Galaxy.Application;
using LMS.Dto;
using Master.Domain;

namespace Master.Application
{
    public interface IBankRepo : IRepository<Bank>
    {
        Task<Bank> InsertBankAsync(Bank request);
        Task<Bank> UpdateBankAsync(BankDto request);
        Task<Bank> GetBankByIdAsync(long bankId, bool isTracking = false);
    }
}
