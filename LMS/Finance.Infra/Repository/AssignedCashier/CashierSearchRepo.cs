using Finance.Domain;
using Finance.Interfaces;
using Galaxy.Infra.Repository;
using LMS.Dto;
using LMS.Persistence;


namespace Finance.Infra
{
    public class CashierSearchRepo : BaseSearchRepo<CashCounterAssignedCashier, CashierSearchDto, CashierSearchResultsDto, CashierSearchCombined>, ICashierSearchRepo
    {
        protected readonly LmsDbContext _context;
        public CashierSearchRepo(LmsDbContext dbContext) : base(dbContext)
        {
            _context = dbContext;
        }

        public override IQueryable<CashierSearchCombined> BuildInitialQuery(IQueryable<CashCounterAssignedCashier> queryable)
        {
            var baseQuery = from CashierViewModel in _context.cashierSearchViewModels

                            select new CashierSearchCombined
                            {
                                cashierSearchViewModel = CashierViewModel
                            };

            return baseQuery;
        }

        protected override IQueryable<CashierSearchResultsDto> ProjectResults(IQueryable<CashierSearchCombined> query)
        {
            return query.Select(x => new CashierSearchResultsDto
            {
                Id = x.cashierSearchViewModel.Id,
                Branch = x.cashierSearchViewModel.BranchDescription,
                CounterRefNo = x.cashierSearchViewModel.CashCounterRefNo ?? "-",
                CounterNo = x.cashierSearchViewModel.CashCounterNo ?? "-",
                CounterCode = x.cashierSearchViewModel.CashCounterCode ?? "-",
                CounterName = x.cashierSearchViewModel.CashCounterName ?? "-",
                AssignedCashier = x.cashierSearchViewModel.AssignedCashier ?? "-",
                EffectiveDate = x.cashierSearchViewModel.EffectiveDate,
                LastDateOfOperation = x.cashierSearchViewModel.LastDateOfOperation,
                CashierId = x.cashierSearchViewModel.CashierId,
                Status = x.cashierSearchViewModel.StatusDescription
            });
        }

        protected override IQueryable<CashierSearchCombined> ApplyDynamicFilters(IQueryable<CashierSearchCombined> query, CashierSearchDto criteria)
        {
            var Query = base.ApplyDynamicFilters(query, criteria);

            if (criteria.EffectiveDateFrom != null)
            {
                Query = Query.Where(x => x.cashierSearchViewModel.EffectiveDate >= criteria.EffectiveDateFrom);
            }
            if (criteria.EffectiveDateTo != null)
            {
                Query = Query.Where(x => x.cashierSearchViewModel.EffectiveDate <= criteria.EffectiveDateTo);
            }
            return Query;
        }
    }
}
