using Finance.Interfaces;
using LMS.Persistence;

namespace Finance.Infra
{
    public class TaxSearchRepo : ITaxSearchRepo
    {
        private readonly LmsDbContext _context;

        public TaxSearchRepo(LmsDbContext dbContext)
        {
            _context = dbContext;
        }
    }
}
