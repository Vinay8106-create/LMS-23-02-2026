using Finance.Domain;
using Finance.Interfaces;
using Galaxy.Infra.Repository;
using LMS.Dto;
using LMS.Persistence;

namespace Finance.Infra
{
    public class CashCounterDepositBookSearchRepo : BaseSearchRepo<DepositBook, CashCounterDepositBookSearch, CashCounterDepositBookSearchResults, CashCounterDepositBookSearchCombined>, ICashCounterDepositBookSearchRepo
    {
        private readonly LmsDbContext _context;

        public CashCounterDepositBookSearchRepo(LmsDbContext dbContext) : base(dbContext)
        {
            _context = dbContext;
        }

        public override IQueryable<CashCounterDepositBookSearchCombined> BuildInitialQuery(IQueryable<DepositBook> queryable)
        {
            var baseQuery = from cashCounterDepositBookView in _context.CashCounterDepositBookViewModel
                            select new CashCounterDepositBookSearchCombined
                            {
                                ViewModel = cashCounterDepositBookView,
                            };

            return baseQuery;
        }

        protected override IQueryable<CashCounterDepositBookSearchResults> ProjectResults(IQueryable<CashCounterDepositBookSearchCombined> query)
        {
            return query.Select(x => new CashCounterDepositBookSearchResults
            {
                Id = x.ViewModel.Id,
                CashCounterId = x.ViewModel.CashCounterId,
                DepositBookNo = x.ViewModel.DepositBookNo ?? "-",
                EffectiveDate = x.ViewModel.EffectiveDate,
                TotalReceiptAmount = x.ViewModel.TotalReceiptAmount,
                StatusValue = x.ViewModel.StatusValue != null ? x.ViewModel.StatusValue ?? "-" : "-",
                StatusDescription = x.ViewModel.StatusDescription != null ? x.ViewModel.StatusDescription ?? "-" : "-",
                CashierName = x.ViewModel.CashierName ?? "-",
                TotalReceiptCount = x.ViewModel.TotalReceiptCount
            });
        }
    }
}
