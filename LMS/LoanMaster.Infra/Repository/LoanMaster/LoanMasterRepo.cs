using Galaxy.Domain.Exceptions;
using Galaxy.Infra;
using LMS.Persistence;
using LoanMasterModule.Application;
using LoanMasterModule.Domain;
using Microsoft.EntityFrameworkCore;

namespace LoanMasterModule.Infra
{
    public class LoanMasterRepo : Repository<LoanMaster>, ILoanMasterRepo
    {
        private readonly LmsDbContext _dbContext;
        private readonly IServiceProvider _provider;
        public LoanMasterRepo(LmsDbContext context, IServiceProvider Provider) : base(context)
        {
            _dbContext = context;
            _provider = Provider;
        }
        public async Task<LoanMaster> SaveLoanMasterWithChilds(LoanMaster loanMaster)
        {
            await AddAsync(loanMaster);
            return loanMaster;
        }
        public async Task<LoanMaster> GetLoanMasterById(long loanMasterId, bool isTracking = false)
        {
            return await GetByIdAsync(loanMasterId) ?? throw new BusinessException("Loan Master not found."); ;
        }
        public async Task<LoanMasterDetail?> GetLoanMasterByLoanTypeValue(string request)
        {
            return await _dbContext.LoanMasterDetails
                .Where(ld =>
                    ld.LoanMaster != null &&
                    ld.LoanApplicationTypeValue == "NEWAP" &&
                    ld.LoanMaster.LoanTypeValue == request
                )
                .OrderByDescending(ld => ld.Id)
                .FirstOrDefaultAsync();
        }
    }
}
