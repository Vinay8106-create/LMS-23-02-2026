using AutoMapper;
using Finance.Domain;
using Finance.Interfaces;
using Galaxy.Infra;
using LMS.Persistence;

namespace Finance.Infra
{
    public class TaxHistoryRepo : Repository<TaxHistory>, ITaxHistoryRepo
    {
        private readonly LmsDbContext _context;
        private readonly IServiceProvider _serviceProvider;
        private readonly IMapper _mapper;

        public TaxHistoryRepo(LmsDbContext context, IMapper mapper, IServiceProvider serviceProvider) : base(context)
        {
            _context = context;
            _serviceProvider = serviceProvider;
            _mapper = mapper;
        }
    }
}
