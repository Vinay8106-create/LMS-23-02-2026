using Galaxy.Infra;
using LMS.Persistence;
using LoanMasterModule.Application;
using LoanMasterModule.Domain;

namespace LoanMasterModule.Infra
{
    public class LoanEligibilityCheckRepo : Repository<LoanEligibilityCheck>, ILoanEligibilityCheckRepo
    {
        private readonly LmsDbContext _dbContext;
        private readonly IServiceProvider _serviceProvider;
        public LoanEligibilityCheckRepo(LmsDbContext context, IServiceProvider provider) : base(context)
        {
            _dbContext = context;
            _serviceProvider = provider;
        }
    }
}