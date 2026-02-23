using Galaxy.Infra;
using LMS.Persistence;
using LoanMasterModule.Application;
using LoanMasterModule.Domain;

namespace LoanMasterModule.Infra
{
    public class LoanApplicationAssignedOfficerRepo : Repository<LoanApplicationAssignedOfficer>, ILoanApplicationAssignedOfficerRepo
    {
        private readonly LmsDbContext _dbContext;
        private readonly IServiceProvider _serviceProvider;
        public LoanApplicationAssignedOfficerRepo(LmsDbContext context, IServiceProvider serviceProvider) : base(context)
        {
            _dbContext = context;
            _serviceProvider = serviceProvider;
        }
    }
}
