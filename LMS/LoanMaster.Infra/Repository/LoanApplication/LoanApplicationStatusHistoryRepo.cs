using Galaxy.Infra;
using LMS.Persistence;
using LoanMasterModule.Application;
using LoanMasterModule.Domain;

namespace LoanMasterModule.Infra
{
    public class LoanApplicationStatusHistoryRepo : Repository<LoanApplicationStatusHistory>, ILoanApplicationStatusHistoryRepo
    {
        private readonly LmsDbContext _dbContext;
        private readonly IServiceProvider _serviceProvider;
        public LoanApplicationStatusHistoryRepo(LmsDbContext context, IServiceProvider serviceProvider) : base(context)
        {
            _dbContext = context;
            _serviceProvider = serviceProvider;
        }
    }
}