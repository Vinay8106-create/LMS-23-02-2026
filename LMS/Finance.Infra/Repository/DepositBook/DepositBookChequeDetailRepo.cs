using Finance.Domain;
using Finance.Interfaces;
using Galaxy.Infra;
using LMS.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Finance.Infra
{
    public class DepositBookChequeDetailRepo : Repository<DepositBookChequeDetail>, IDepositBookChequeDetailRepo
    {
        private readonly LmsDbContext _context;
        private readonly IServiceProvider _serviceProvider;
        public DepositBookChequeDetailRepo(LmsDbContext context, IServiceProvider serviceProvider) : base(context)
        {
            _context = context;
            _serviceProvider = serviceProvider;
        }

        public virtual async Task<List<DepositBookChequeDetail>> GetAllDepositBookChequeDetailByLoggerInUser(string currentUser, long depositBookId)
        {
            var depositBookIds = await _context.DepositBooks.Where(bk => bk.CreatedBy == currentUser && bk.Id != depositBookId).OrderByDescending(bk => bk.Id).Select(bk => bk.Id).FirstOrDefaultAsync();

            var lstChequeDetail = await (from chq in _context.DepositBookChequeDetails.AsNoTracking()
                                         join summary in _context.DepositBookSummaries.AsNoTracking() on chq.DepositBookSummaryId equals summary.Id into summaryJoin
                                         from summary in summaryJoin.DefaultIfEmpty()
                                         where depositBookIds == summary.DepositBookId && chq.CollectedByFinance == "N"
                                         select new {
                                             Cheque = chq,
                                             Currency = summary.CurrencyValue
                                         }).ToListAsync();

            var result = lstChequeDetail.Select(x => { x.Cheque.currencyValue = x.Currency; return x.Cheque; }).ToList();
            return result;
        }
    }
}
