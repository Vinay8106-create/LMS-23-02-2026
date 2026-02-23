using AutoMapper;
using Finance.Domain;
using Finance.Interfaces;
using Galaxy.Infra;
using LMS.Persistence;
using LMS.S2SLogic;

namespace Finance.Infra
{
    public class ChangeRemittanceRepo : Repository<ChangeRemittance>, IChangeRemittanceRepo
    {
        public readonly LmsDbContext _context;
        public readonly IMapper _mapper;
        public readonly IS2SLogic _s2sLogic;
        public readonly IServiceProvider _serviceProvider;
        public ChangeRemittanceRepo(LmsDbContext dbContext, IMapper mapper, IS2SLogic s2sLogic, IServiceProvider serviceProvider) : base(dbContext)
        {
            _context = dbContext;
            _mapper = mapper;
            _serviceProvider = serviceProvider;
            _s2sLogic = s2sLogic;
        }
    }
}
