using AutoMapper;
using Finance.Domain;
using Finance.Interfaces;
using Galaxy.Domain.Models;
using Galaxy.Infra;
using LMS.Persistence;

namespace Finance.Infra
{
    public class RefundRequestEmailHistoryRepo : Repository<RefundRequestEmailHistory>, IRefundRequestEmailHistoryRepo
    {
        private readonly LmsDbContext _context;
        public RefundRequestEmailHistoryRepo(LmsDbContext context, IMapper mapper, BaseRequestProfile _userProfile) : base(context)
        {
            _context = context;
        }
    }
}
