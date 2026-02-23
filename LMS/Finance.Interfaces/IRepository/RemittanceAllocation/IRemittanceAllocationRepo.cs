using Finance.Domain;
using Galaxy.Application;

namespace Finance.Interfaces
{
    public interface IRemittanceAllocationRepo : IRepository<RemittanceAllocation>
    {
        Task<decimal> GetTotalAllocatedAmountForRemittanceAsync(long remittanceId);
    }
}
