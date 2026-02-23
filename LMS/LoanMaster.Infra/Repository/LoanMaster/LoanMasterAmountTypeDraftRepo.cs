using AutoMapper;
using Galaxy.Infra;
using LMS.Dto;
using LMS.Persistence;
using LoanMasterModule.Application;
using LoanMasterModule.Domain;
using Microsoft.EntityFrameworkCore;

namespace LoanMasterModule.Infra
{
    public class LoanMasterAmountTypeDraftRepo : Repository<LoanMasterAmountTypeDraft>, ILoanMasterAmountTypeDraftRepo
    {
        private readonly LmsDbContext _dbContext;
        private readonly IServiceProvider _serviceProvider;
        private readonly IMapper _mapper;
        public LoanMasterAmountTypeDraftRepo(LmsDbContext context, IServiceProvider provider, IMapper mapper) : base(context)
        {
            _dbContext = context;
            _serviceProvider = provider;
            _mapper = mapper;
        }

        public async Task<LoanMasterAmountTypeDraft> GetLoanMasterAmountTypeDraftById(long loanMasterAmountTypeDraftId, bool isTracking = false)
        {
            return await GetByIdAsync(loanMasterAmountTypeDraftId, isTracking);
        }

        public async Task<LoanMasterAmountTypeDraftSectionDto> GetAllLoanMasterAmountTypeDraftById(long loanMasterDraftId)
        {
            var items = await _dbContext.LoanMasterAmountTypeDrafts
                                    .Where(x => x.LoanMasterDraftId == loanMasterDraftId)
                                    .OrderByDescending(x => x.Id)
                                    .ToListAsync();

            return new LoanMasterAmountTypeDraftSectionDto
            {
                Items = items.Select(x => _mapper.Map<LoanMasterAmountTypeDraftDto>(x)).ToList()
            };
        }
    }
}
