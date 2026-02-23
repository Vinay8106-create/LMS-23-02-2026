using AutoMapper;
using Galaxy.Infra;
using LMS.Dto;
using LMS.Persistence;
using LoanMasterModule.Application;
using LoanMasterModule.Domain;
using Microsoft.EntityFrameworkCore;

namespace LoanMasterModule.Infra
{
    public class LoanMasterFeeDraftRepo : Repository<LoanMasterFeeDraft>, ILoanMasterFeeDraftRepo
    {
        private readonly LmsDbContext _dbContext;
        private readonly IServiceProvider _serviceProvider;
        private readonly IMapper _mapper;
        public LoanMasterFeeDraftRepo(LmsDbContext context, IServiceProvider serviceProvider, IMapper mapper) : base(context)
        {
            _dbContext = context;
            _serviceProvider = serviceProvider;
            _mapper = mapper;
        }

        public async Task<LoanMasterFeeDraft> GetLoanMasterFeeDraftById(long loanMasterDraftId, bool isTracking = false)
        {
            return await GetByIdAsync(loanMasterDraftId, isTracking);
        }

        public async Task<LoanMasterFeeDraftSectionDto> GetAllLoanMasterFeeDraftById(long loanMasterDraftId)
        {
            var items = await _dbContext.LoanMasterFeeDrafts
                                    .Where(x => x.LoanMasterDraftId == loanMasterDraftId)
                                    .OrderByDescending(x => x.Id)
                                    .ToListAsync();

            return new LoanMasterFeeDraftSectionDto
            {
                Items = items.Select(x => _mapper.Map<LoanMasterFeeDraftDto>(x)).ToList()
            };
        }
    }
}
