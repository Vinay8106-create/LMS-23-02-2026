using Finance.Interfaces;
using LMS.Persistence;

namespace Finance.Infra
{
    public class ReceiptSearchRepo : IReceiptSearchRepo
    {
        private LmsDbContext _context;
        public ReceiptSearchRepo(LmsDbContext context) => _context = context;

    }
}
