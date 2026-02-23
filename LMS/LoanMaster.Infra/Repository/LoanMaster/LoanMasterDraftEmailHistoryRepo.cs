using Galaxy.Infra;
using LMS.Persistence;
using LoanMasterModule.Application;
using LoanMasterModule.Domain;
using Microsoft.EntityFrameworkCore;

namespace LoanMasterModule.Infra
{
    public class LoanMasterDraftEmailHistoryRepo : Repository<LoanMasterDraftEmailHistory>, ILoanMasterDraftEmailHistoryRepo
    {
        private readonly LmsDbContext _dbContext;
        private readonly IServiceProvider _serviceProvider;
        public LoanMasterDraftEmailHistoryRepo(LmsDbContext context, IServiceProvider serviceProvider) : base(context)
        {
            _dbContext = context;
            _serviceProvider = serviceProvider;
        }
        public async Task<List<LoanMasterDraftEmailHistory>> GetLoanMasterDraftEmailHistoryById(long loanMasterDraftId, bool isTracking = false)
        {
            return await _dbContext.LoanMasterDraftEmailHistories
                .Where(x => x.LoanMasterDraftId == loanMasterDraftId)
                .OrderByDescending(x => x.Id)
                .ToListAsync();
        }
    }
}
