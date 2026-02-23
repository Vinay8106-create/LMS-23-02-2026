using Galaxy.Infra.Repository;
using LMS.Dto;
using LMS.Persistence;
using LoanMasterModule.Application;
using LoanMasterModule.Domain;

namespace LoanMasterModule.Infra
{
    public class LoanMasterSearchRepo : BaseSearchRepo<LoanMaster, LoanMasterSearch, LoanMasterSearchResults, LoanMasterSearchCombined>, ILoanMasterSearchRepo
    {
        protected readonly LmsDbContext _context;
        public LoanMasterSearchRepo(LmsDbContext dbContext) : base(dbContext)
        {
            _context = dbContext;
        }

        public override IQueryable<LoanMasterSearchCombined> BuildInitialQuery(IQueryable<LoanMaster> queryable)
        {
            var baseQuery = from LoanMasterView in _context.LoanMasterSearch
                            select new LoanMasterSearchCombined
                            {
                                LoanMasterViewModel = LoanMasterView
                            };

            return baseQuery;
        }

        protected override IQueryable<LoanMasterSearchResults> ProjectResults(IQueryable<LoanMasterSearchCombined> query)
        {
            return query.Select(x => new LoanMasterSearchResults
            {
                Id = x.LoanMasterViewModel.Id,
                LoanTypeValue = x.LoanMasterViewModel.LoanTypeValue ?? "-",
                LoanType = x.LoanMasterViewModel.LoanType ?? "-",
                LoanCode = x.LoanMasterViewModel.LoanCode ?? "-",
                EffectiveDate = x.LoanMasterViewModel.EffectiveDate,
                StatusValue = x.LoanMasterViewModel.StatusValue ?? "-",
                Status = x.LoanMasterViewModel.Status ?? "-",
            });
        }
    }
}