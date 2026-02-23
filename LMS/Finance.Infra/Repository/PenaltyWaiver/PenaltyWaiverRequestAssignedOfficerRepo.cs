using AutoMapper;
using Finance.Domain;
using Finance.Interfaces;
using Galaxy.Infra;
using LMS.Persistence;

namespace Finance.Infra
{
    public class PenaltyWaiverRequestAssignedOfficerRepo : Repository<PenaltyWaiverRequestAssignedOfficer>, IPenaltyWaiverRequestAssignedOfficerRepo
    {
        private readonly LmsDbContext _context;
        private readonly IMapper _mapper;
        private readonly IServiceProvider _serviceProvider;
        public PenaltyWaiverRequestAssignedOfficerRepo(LmsDbContext dbContext, IMapper mapper, IServiceProvider serviceProvider) : base(dbContext)
        {
            _context = dbContext;
            _mapper = mapper;
            _serviceProvider = serviceProvider;
        }
    }
}
