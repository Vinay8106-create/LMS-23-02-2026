using Galaxy.Infra;
using LMS.Persistence;
using LoanMasterModule.Application;
using LoanMasterModule.Domain;

namespace LoanMasterModule.Infra
{
    public class LoanApplicationEmailHistoryRepo : Repository<LoanApplicationEmailHistory>, ILoanApplicationEmailHistoryRepo
    {
        private readonly LmsDbContext _dbContext;
        private readonly IServiceProvider _serviceProvider;
        public LoanApplicationEmailHistoryRepo(LmsDbContext context, IServiceProvider serviceProvider) : base(context)
        {
            _dbContext = context;
            _serviceProvider = serviceProvider;
        }


    }
}
