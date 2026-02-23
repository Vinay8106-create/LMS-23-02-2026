using AutoMapper;
using Finance.Domain;
using Finance.Interfaces;
using Galaxy.Domain.Models;
using Galaxy.Infra;
using LMS.Persistence;

namespace Finance.Infra
{
    public class RefundRequestNotesRepo : Repository<RefundRequestNotes>, IRefundRequestNotesRepo
    {
        private readonly LmsDbContext _context;
        private readonly BaseRequestProfile _UserProfile;
        private readonly IMapper _mapper;
        public RefundRequestNotesRepo(LmsDbContext context, IMapper mapper, BaseRequestProfile _userProfile) : base(context)
        {
            _context = context;
            _mapper = mapper;
            _UserProfile = _userProfile;
        }
    }
}
