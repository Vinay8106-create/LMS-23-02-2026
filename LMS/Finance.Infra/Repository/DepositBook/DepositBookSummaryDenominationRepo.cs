using Finance.Domain;
using Finance.Interfaces;
using Galaxy.Infra;
using LMS.Persistence;

namespace Finance.Infra
{
    public class DepositBookSummaryDenominationRepo : Repository<DepositBookSummaryDenomination>, IDepositBookSummaryDenominationRepo
    {
        private readonly LmsDbContext _context;
        public DepositBookSummaryDenominationRepo(LmsDbContext context) : base(context)
        {
            _context = context;
        }
    }
}
