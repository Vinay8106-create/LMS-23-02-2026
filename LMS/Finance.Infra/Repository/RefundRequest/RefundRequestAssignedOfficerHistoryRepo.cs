using Finance.Domain;
using Finance.Interfaces;
using Galaxy.Infra;
using LMS.Persistence;

namespace Finance.Infra
{
    public class RefundRequestAssignedOfficerHistoryRepo : Repository<RefundRequestAssignedOfficerHistory>, IRefundRequestAssignedOfficerHistoryRepo
    {
        private readonly LmsDbContext _context;
        public RefundRequestAssignedOfficerHistoryRepo(LmsDbContext context) : base(context)
        {
            _context = context;
        }
    }
}