using Finance.Domain;
using Finance.Interfaces;
using Galaxy.Infra;
using LMS.Persistence;

namespace Finance.Infra
{
    public class DepositBookEmailHistoryRepo : Repository<DepositBookEmailHistory>, IDepositBookEmailHistoryRepo
    {
        private readonly LmsDbContext _context;
        public DepositBookEmailHistoryRepo(LmsDbContext context) : base(context)
        {
            _context = context;
        }
    }
}
