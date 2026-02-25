using Finance.Domain;
using Finance.Interfaces;
using Galaxy.Infra.Repository;
using LMS.Dto;
using LMS.Persistence;

namespace Finance.Infra
{
    public class RefundRequestSearchRepo : BaseSearchRepo<RefundRequest, RefundRequestSearchDto, RefundRequestSearchResultDto, RefundRequestSearchCombined>, IRefundRequestSearchRepo
    {
        private readonly LmsDbContext _context;
        public RefundRequestSearchRepo(LmsDbContext context) : base(context)
        {
            _context = context;
        }

        public override IQueryable<RefundRequestSearchCombined> BuildInitialQuery(IQueryable<RefundRequest> queryable)
        {
            var baseQuery = from RefundRequestSearchViewModel in _context.RefundRequestViewModels

                            select new RefundRequestSearchCombined
                            {
                                RefundRequestSearchViewModel = RefundRequestSearchViewModel
                            };

            return baseQuery;
        }

        protected override IQueryable<RefundRequestSearchResultDto> ProjectResults(IQueryable<RefundRequestSearchCombined> query)
        {
            return query.Select(x => new RefundRequestSearchResultDto
            {
                RefundRequestId = x.RefundRequestSearchViewModel.RefundRequestId,
                RefundCurrency = x.RefundRequestSearchViewModel.RefundCurrency ?? "-",
                RefundCurrencyValue = x.RefundRequestSearchViewModel.RefundCurrencyValue ?? "-",
                RefundRequestRefNo = x.RefundRequestSearchViewModel.RefundRequestRefNo ?? "-",
                CustomerRefNo = x.RefundRequestSearchViewModel.CustomerRefNo ?? "-",
                CustomerName = x.RefundRequestSearchViewModel.CustomerName ?? "-",
                RequestedBy = x.RefundRequestSearchViewModel.RequestedBy ?? "-",
                RequestedDate = x.RefundRequestSearchViewModel.RequestedDate,
                TotalRefundAmount = x.RefundRequestSearchViewModel.TotalRefundAmount,
                RefundRequestStatus = x.RefundRequestSearchViewModel.RefundRequestStatus ?? "-",
                RefundRequestStatusValue = x.RefundRequestSearchViewModel.RefundRequestStatusValue ?? "-",
            });
        }
    }
}
