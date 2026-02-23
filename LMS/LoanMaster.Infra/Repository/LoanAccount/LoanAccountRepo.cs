using Galaxy.Infra;
using LMS.Persistence;
using LoanMasterModule.Application;
using LoanMasterModule.Domain;

namespace LoanMasterModule.Infra
{
    public class LoanAccountRepo : Repository<LoanAccount>, ILoanAccountRepo
    {
        private readonly LmsDbContext _dbContext;
        public LoanAccountRepo(LmsDbContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }
    }
}
