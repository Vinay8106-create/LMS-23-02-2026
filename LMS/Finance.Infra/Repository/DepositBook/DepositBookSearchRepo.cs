using Finance.Domain;
using Finance.Interfaces;
using Galaxy.Infra.Repository;
using LMS.Dto;
using LMS.Persistence;

namespace Finance.Infra
{
    public class DepositBookSearchRepo : BaseSearchRepo<DepositBook, DepositBookSearchDto, DepositBookSearchResultDto, DepositBookSearchCombined>, IDepositBookSearchRepo
    {
        private readonly LmsDbContext _context;
        public DepositBookSearchRepo(LmsDbContext dbContext) : base(dbContext)
        {
            _context = dbContext;
        }

        public override IQueryable<DepositBookSearchCombined> BuildInitialQuery(IQueryable<DepositBook> queryable)
        {
            var baseQuery = from DepositBookViewModel in _context.DepositBookSearchViewModels

                            select new DepositBookSearchCombined
                            {
                                DepositBookSearchViewModel = DepositBookViewModel
                            };

            return baseQuery;
        }

        protected override IQueryable<DepositBookSearchResultDto> ProjectResults(IQueryable<DepositBookSearchCombined> query)
        {
            return query.Select(x => new DepositBookSearchResultDto
            {
                Id = x.DepositBookSearchViewModel.Id,
                DepositBookNo = x.DepositBookSearchViewModel.DepositBookNo ?? "-",
                Branch = x.DepositBookSearchViewModel.Branch ?? "-",
                CashCounterNo = x.DepositBookSearchViewModel.CashCounterNo ?? "-",
                cashier = x.DepositBookSearchViewModel.Cashier ?? "-",
                EffectiveDate = x.DepositBookSearchViewModel.EffectiveDate,
                TotalReceiptAmount = x.DepositBookSearchViewModel.TotalReceiptAmount,
                Status = x.DepositBookSearchViewModel.Status ?? "-",
                StatusValue = x.DepositBookSearchViewModel.StatusValue ?? "-",
            });
        }

        protected override IQueryable<DepositBookSearchCombined> ApplyDynamicFilters(IQueryable<DepositBookSearchCombined> query, DepositBookSearchDto criteria)
        {
            var Query = base.ApplyDynamicFilters(query, criteria);

            if (criteria.EffectiveDateFrom != null)
            {
                Query = Query.Where(x => x.DepositBookSearchViewModel.EffectiveDate >= criteria.EffectiveDateFrom);
            }
            if (criteria.EffectiveDateTo != null)
            {
                Query = Query.Where(x => x.DepositBookSearchViewModel.EffectiveDate <= criteria.EffectiveDateTo);
            }
            return Query;
        }
    }
}

