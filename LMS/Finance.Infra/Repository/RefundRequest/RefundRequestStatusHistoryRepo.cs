using Finance.Domain;
using Finance.Interfaces;
using Galaxy.Infra;
using LMS.Persistence;

namespace Finance.Infra
{
    public class RefundRequestStatusHistoryRepo : Repository<RefundRequestStatusHistory>, IRefundRequestStatusHistoryRepo
    {
        private readonly LmsDbContext _context;
        public RefundRequestStatusHistoryRepo(LmsDbContext context) : base(context)
        {
            _context = context;
        }
    }
}