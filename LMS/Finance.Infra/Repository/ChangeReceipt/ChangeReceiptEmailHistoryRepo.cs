using AutoMapper;
using Finance.Domain;
using Finance.Interfaces;
using Galaxy.Infra;
using LMS.Persistence;

namespace Finance.Infra
{
    public class ChangeReceiptEmailHistoryRepo : Repository<ChangeReceiptEmailHistory>, IChangeReceiptEmailHistoryRepo
    {
        private readonly LmsDbContext _context;
        private readonly IMapper _mapper;
        private readonly IServiceProvider _serviceProvider;

        public ChangeReceiptEmailHistoryRepo(LmsDbContext context, IMapper mapper, IServiceProvider serviceProvider)
            : base(context)
        {
            _context = context;
            _mapper = mapper;
            _serviceProvider = serviceProvider;
        }
    }
}
