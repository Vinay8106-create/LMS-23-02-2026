using AutoMapper;
using Finance.Domain;
using Finance.Interfaces;
using Galaxy.Infra;
using LMS.Persistence;

namespace Finance.Infra
{
    public class ChangeReceiptNotesRepo : Repository<ChangeReceiptNotes>, IChangeReceiptNotesRepo
    {
        private readonly LmsDbContext _context;
        private readonly IMapper _mapper;
        private readonly IServiceProvider _serviceProvider;

        public ChangeReceiptNotesRepo(LmsDbContext context, IMapper mapper, IServiceProvider serviceProvider) : base(context)
        {
            _context = context;
            _mapper = mapper;
            _serviceProvider = serviceProvider;
        }
    }
}
