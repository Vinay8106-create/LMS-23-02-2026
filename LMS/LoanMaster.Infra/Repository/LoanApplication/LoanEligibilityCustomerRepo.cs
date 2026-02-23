using Galaxy.Infra;
using LMS.Persistence;
using LoanMasterModule.Application;
using LoanMasterModule.Domain;
using Microsoft.EntityFrameworkCore;

namespace LoanMasterModule.Infra
{
    public class LoanEligibilityCustomerRepo : Repository<LoanEligibilityCustomer>, ILoanEligibilityCustomerRepo
    {
        private readonly LmsDbContext _dbContext;
        private readonly IServiceProvider _serviceProvider;
        public LoanEligibilityCustomerRepo(LmsDbContext context, IServiceProvider provider) : base(context)
        {
            _dbContext = context;
            _serviceProvider = provider;
        }
        public async Task<LoanEligibilityCheck?> GetCustomerWithEligibilityCheck(long customerId)
        {
            return await _dbContext.LoanEligibilityChecks
                .Where(x => x.LoanEligibilityCustomerId == customerId)
                .OrderByDescending(x => x.Id)
                .FirstOrDefaultAsync();

        }
    }
}