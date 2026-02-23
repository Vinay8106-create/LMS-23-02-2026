using AutoMapper;
using Finance.Domain;
using Finance.Interfaces;
using Galaxy.Infra;
using LMS.Persistence;

namespace Finance.Infra
{
    public class PenaltyWaiverRequestStatusHistoryRepo : Repository<PenaltyWaiverRequestStatusHistory>, IPenaltyWaiverRequestStatusHistoryRepo
    {
        private readonly LmsDbContext _context;
        private readonly IMapper _mapper;
        private readonly IServiceProvider _serviceProvider;
        public PenaltyWaiverRequestStatusHistoryRepo(LmsDbContext dbContext, IMapper mapper, IServiceProvider serviceProvider) : base(dbContext)
        {
            _context = dbContext;
            _mapper = mapper;
            _serviceProvider = serviceProvider;
        }

    }
}
