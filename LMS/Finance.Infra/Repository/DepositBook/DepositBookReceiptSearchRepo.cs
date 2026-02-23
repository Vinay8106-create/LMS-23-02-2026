using Finance.Domain;
using Finance.Interfaces;
using Galaxy.Infra.Repository;
using LMS.Dto;
using LMS.Persistence;

namespace Finance.Infra
{
    public class DepositBookReceiptSearchRepo : BaseSearchRepo<Receipt, DepositBookReceiptSearchDto, DepositBookReceiptSearchResultDto, DepositBookReceiptSearchCombined>, IDepositBookReceiptSearchRepo
    {
        private readonly LmsDbContext _context;
        public DepositBookReceiptSearchRepo(LmsDbContext dbContext) : base(dbContext)
        {
            _context = dbContext;
        }

        public override IQueryable<DepositBookReceiptSearchCombined> BuildInitialQuery(IQueryable<Receipt> queryable)
        {
            return _context.DepositBookReceiptSearchViewModels
                .Select(vm => new DepositBookReceiptSearchCombined
                {
                    Receipt = vm
                });
        }

        protected override IQueryable<DepositBookReceiptSearchResultDto> ProjectResults(IQueryable<DepositBookReceiptSearchCombined> query)
        {
            return query.Select(x => new DepositBookReceiptSearchResultDto
            {
                ReceiptId = x.Receipt.ReceiptId,
                ReceiptNo = x.Receipt.ReceiptNo,
                ReceiptDate = x.Receipt.ReceiptDate,
                TotalReceiptAmount = x.Receipt.TotalReceiptAmount,
                ReceiptCurrency = x.Receipt.ReceiptCurrency,
                ReceiptStatus = x.Receipt.ReceiptStatus ?? string.Empty,
            });
        }
    }
}
