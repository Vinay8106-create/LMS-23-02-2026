using Finance.Domain;
using Finance.Interfaces;
using Galaxy.Infra;
using LMS.Persistence;

namespace Finance.Infra
{
    public class RemittanceAllocationBatchRepo : Repository<RemittanceAllocationBatch>, IRemittanceAllocationBatchRepo
    {
        public RemittanceAllocationBatchRepo(LmsDbContext dbContext) : base(dbContext)
        {
        }
    }
}
