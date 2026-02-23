using Finance.Interfaces;
using LMS.Persistence;

namespace Finance.Infra
{
    public class RefundRequestSearchRepo : IRefundRequestSearchRepo
    {
        private readonly LmsDbContext _context;
        public RefundRequestSearchRepo(LmsDbContext context)
        {
            _context = context;
        }
    }
}
