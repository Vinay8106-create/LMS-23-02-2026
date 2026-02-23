using Finance.Interfaces;
using LMS.Persistence;

namespace Finance.Infra
{
    public class PenaltyWaiverRequestSearchRepo : IPenaltyWaiverSearchRepo
    {
        private readonly LmsDbContext _context;

        public PenaltyWaiverRequestSearchRepo(LmsDbContext context)
        {
            _context = context;
        }
    }
}
