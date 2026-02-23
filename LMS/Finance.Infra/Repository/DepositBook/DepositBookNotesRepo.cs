using Finance.Domain;
using Finance.Interfaces;
using Galaxy.Infra;
using LMS.Persistence;

namespace Finance.Infra
{
    public class DepositBookNotesRepo : Repository<DepositBookNotes>, IDepositBookNotesRepo
    {
        private readonly LmsDbContext _context;
        public DepositBookNotesRepo(LmsDbContext context) : base(context)
        {
            _context = context;
        }
    }
}
