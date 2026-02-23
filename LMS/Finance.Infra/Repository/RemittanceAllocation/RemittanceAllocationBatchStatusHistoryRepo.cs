using Finance.Domain;
using Finance.Interfaces;
using Galaxy.Infra;
using LMS.Persistence;

namespace Finance.Infra
{
    public class RemittanceAllocationBatchStatusHistoryRepo : Repository<RemittanceAllocationBatchStatusHistory>, IRemittanceAllocationBatchStatusHistoryRepo
    {
        public RemittanceAllocationBatchStatusHistoryRepo(LmsDbContext dbContext) : base(dbContext)
        {
        }
    }
}
