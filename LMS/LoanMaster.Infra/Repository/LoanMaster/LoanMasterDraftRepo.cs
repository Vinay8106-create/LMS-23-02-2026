using Galaxy.Domain.Models;
using Galaxy.Infra;
using LMS.Persistence;
using LoanMasterModule.Application;
using LoanMasterModule.Domain;
using Microsoft.EntityFrameworkCore;

namespace LoanMasterModule.Infra
{
    public class LoanMasterDraftRepo : Repository<LoanMasterDraft>, ILoanMasterDraftRepo
    {
        private readonly LmsDbContext _dbContext;
        private readonly IServiceProvider _provider;
        public LoanMasterDraftRepo(LmsDbContext context, IServiceProvider Provider) : base(context)
        {
            _dbContext = context;
            _provider = Provider;
        }

        public async Task<LoanMasterDraft> GetLoanMasterDraftById(long loanMasterDraftId, bool isTracking)
        {
            return await GetByIdAsync(loanMasterDraftId, isTracking);
        }

        public async Task<User> GetLoggedInUserInformation(string LoggedInUser)
        {
            try
            {
                return await _dbContext
                    .Set<User>()
                    .Where(x => x.UserLoginId == LoggedInUser)
                    .FirstOrDefaultAsync() ?? new User();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<LoanMasterDraft> UpdateLoanMasterDraft(LoanMasterDraft LoanMasterDraft)
        {
            Update(LoanMasterDraft);
            return LoanMasterDraft;
        }

        public async Task<LoanMasterDraft> InsertLoanMasterDraft(LoanMasterDraft LoanMasterDraft)
        {
            await AddAsync(LoanMasterDraft);
            return LoanMasterDraft;
        }

    }
}
