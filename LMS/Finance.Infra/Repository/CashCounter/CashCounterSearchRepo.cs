using Finance.Domain;
using Finance.Interfaces;
using Galaxy.Infra.Repository;
using LMS.Dto;
using LMS.Persistence;

namespace Finance.Infra
{
    public class CashCounterSearchRepo : BaseSearchRepo<CashCounter, CashCounterSearch, CashCounterSearchResults, CashCounterSearchCombined>, ICashCounterSearchRepo
    {
        private readonly LmsDbContext _context;

        public CashCounterSearchRepo(LmsDbContext context) : base(context)
        {
            _context = context;
        }

        public override IQueryable<CashCounterSearchCombined> BuildInitialQuery(IQueryable<CashCounter> queryable)
        {
            var baseQuery = from cashCounterViewModel in _context.vwCashCounterSearch
                            select new CashCounterSearchCombined
                            {
                                viewModel = cashCounterViewModel
                            };

            return baseQuery;
        }

        protected override IQueryable<CashCounterSearchResults> ProjectResults(IQueryable<CashCounterSearchCombined> query)
        {
            return query.Select(x => new CashCounterSearchResults
            {
                Id = x.viewModel.Id,
                BranchValue = x.viewModel.BranchValue ?? "_",
                BranchDescription = x.viewModel.BranchDescription ?? "_",
                CashCounterRefNo = x.viewModel.CashCounterRefNo ?? "_",
                CashCounterNo = x.viewModel.CashCounterNo ?? "_",
                CashCounterCode = x.viewModel.CashCounterCode ?? "_",
                CashCounterName = x.viewModel.CashCounterName ?? "_",
                EffectiveDate = x.viewModel.EffectiveDate,
                LastDateOfOperation = x.viewModel.LastDateOfOperation,
                StatusValue = x.viewModel.StatusValue ?? "_",
                StatusDescription = x.viewModel.StatusDescription ?? "_",
            });
        }
    }
}
