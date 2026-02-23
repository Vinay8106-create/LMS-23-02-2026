using Finance.Domain;
using Finance.Interfaces;
using Galaxy.Infra;
using LMS.Persistence;

namespace Finance.Infra
{
    public class RemittanceAllocationBatchMessageRepo : Repository<RemittanceAllocationBatchMessage>, IRemittanceAllocationBatchMessageRepo
    {
        public RemittanceAllocationBatchMessageRepo(LmsDbContext dbContext) : base(dbContext)
        {
        }
    }
}
