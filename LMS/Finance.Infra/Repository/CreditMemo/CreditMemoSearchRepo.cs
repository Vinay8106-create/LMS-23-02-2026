using Finance.Domain;
using Finance.Interfaces;
using Galaxy.Infra.Repository;
using LMS.Dto;
using LMS.Persistence;

namespace Finance.Infra
{
    public class CreditMemoSearchRepo : BaseSearchRepo<CreditMemo, CreditMemoSearchDto, CreditMemoSearchResultsDto, CreditMemoCombined>, ICreditMemoSearchRepo
    {
        private readonly LmsDbContext _context;
        public CreditMemoSearchRepo(LmsDbContext dbContext) : base(dbContext)
        {
            _context = dbContext;
        }

        public override IQueryable<CreditMemoCombined> BuildInitialQuery(IQueryable<CreditMemo> queryable)
        {
            var SearchBaseQuery = from vw_CreditMemoSearch in _context.CreditMemoViewModels
                                  select new CreditMemoCombined
                                  {
                                      CreditMemoViewModel = vw_CreditMemoSearch
                                  };

            return SearchBaseQuery;
        }

        protected override IQueryable<CreditMemoSearchResultsDto> ProjectResults(IQueryable<CreditMemoCombined> query)
        {
            return query.Select(x => new CreditMemoSearchResultsDto
            {
                Id = x.CreditMemoViewModel.Id,
                CreditMemoAmount = x.CreditMemoViewModel.CreditMemoAmount,
                CreditMemoDate = x.CreditMemoViewModel.CreditMemoDate,
                CreditMemoRefNo = x.CreditMemoViewModel.CreditMemoRefNo,
                StatusValue = x.CreditMemoViewModel.CreditMemoStatusValue,
                StatusDescription = x.CreditMemoViewModel.CreditMemoStatusDescription,
                CurrencyValue = x.CreditMemoViewModel.CurrencyValue,
                CurrencyDescription = x.CreditMemoViewModel.CurrencyDescription,
                RemittanceId = x.CreditMemoViewModel.RemittanceId,
                CustomerName = x.CreditMemoViewModel.CustomerName,
                AvailableAmount = x.CreditMemoViewModel.AvailableAmount
            });
        }
    }
}
