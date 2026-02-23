using AutoMapper;
using Finance.Domain;
using Finance.Interfaces;
using Galaxy.Infra;
using LMS.Persistence;

namespace Finance.Infra
{
    public class TaxRepo : Repository<Tax>, ITaxRepo
    {
        private readonly LmsDbContext _context;
        private readonly IServiceProvider _serviceProvider;
        private readonly IMapper _mapper;

        public TaxRepo(LmsDbContext context, IMapper mapper, IServiceProvider serviceProvider) : base(context)
        {
            _context = context;
            _serviceProvider = serviceProvider;
            _mapper = mapper;
        }
    }
}
