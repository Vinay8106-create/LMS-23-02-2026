using Finance.Interfaces;
using LMS.Persistence;

namespace Finance.Infra
{
    public class ChangeReceiptSearchRepo : IChangeReceiptSearchRepo
    {
        private readonly LmsDbContext _context;

        public ChangeReceiptSearchRepo(LmsDbContext context) => _context = context;
    }
}
