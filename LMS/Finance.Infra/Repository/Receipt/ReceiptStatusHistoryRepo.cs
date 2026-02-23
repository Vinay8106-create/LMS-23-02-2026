using Finance.Domain;
using Finance.Interfaces;
using Galaxy.Infra;
using LMS.Persistence;

namespace Finance.Infra
{
    public class ReceiptStatusHistoryRepo : Repository<ReceiptStatusHistory>, IReceiptStatusHistoryRepo
    {
        private readonly LmsDbContext _context;
        public ReceiptStatusHistoryRepo(LmsDbContext context) : base(context)
        {
            _context = context;
        }
    }
}
