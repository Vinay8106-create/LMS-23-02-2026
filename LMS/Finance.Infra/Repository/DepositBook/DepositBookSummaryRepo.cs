using Finance.Domain;
using Finance.Interfaces;
using Galaxy.Infra;
using LMS.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Finance.Infra
{
    public class DepositBookSummaryRepo : Repository<DepositBookSummary>, IDepositBookSummaryRepo
    {
        private readonly LmsDbContext _context;
        private readonly IServiceProvider _serviceProvider;
        public DepositBookSummaryRepo(LmsDbContext context, IServiceProvider serviceProvider) : base(context)
        {
            _context = context;
            _serviceProvider = serviceProvider;
        }

        public virtual async Task<List<DepositBookSummary>> GetDepositBookSummaryByReceiptMode(string cash, string currentUser, string branchValue, string currencyValue)
        {
            var depositBookIds = await (from bk in _context.DepositBooks
                                        join counter in _context.CashCounters on bk.CashCounterId equals counter.Id into counterJoin
                                        from counter in counterJoin.DefaultIfEmpty()
                                        where counter.BranchValue == branchValue && bk.CreatedBy == currentUser
                                        orderby bk.Id descending
                                        select bk.Id).ToListAsync();

            var depositBookSummary = await _context.DepositBookSummaries
                .Where(summary => depositBookIds.Contains(summary.DepositBookId) && summary.ReceiptModeValue == cash)
                .ToListAsync();

            return depositBookSummary;

        }

        #region InsertDepositBookSummary
        public async Task<DepositBookSummary> InsertDepositBookSummary(DepositBookSummary depositBookSummary)
        {
            await AddAsync(depositBookSummary);
            return depositBookSummary;
        }
        #endregion
    }
}
