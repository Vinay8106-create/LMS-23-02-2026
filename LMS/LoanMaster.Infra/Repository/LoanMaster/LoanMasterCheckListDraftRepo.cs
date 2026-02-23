using AutoMapper;
using Galaxy.Infra;
using LMS.Dto;
using LMS.Persistence;
using LoanMasterModule.Application;
using LoanMasterModule.Domain;
using Microsoft.EntityFrameworkCore;

namespace LoanMasterModule.Infra
{
    public class LoanMasterCheckListDraftRepo : Repository<LoanMasterCheckListDraft>, ILoanMasterCheckListDraftRepo
    {
        private readonly LmsDbContext _dbContext;
        private readonly IServiceProvider _serviceProvider;
        private readonly IMapper _mapper;
        public LoanMasterCheckListDraftRepo(LmsDbContext context, IServiceProvider provider, IMapper mapper) : base(context)
        {
            _dbContext = context;
            _serviceProvider = provider;
            _mapper = mapper;
        }

        public async Task<LoanMasterCheckListDraft> GetLoanMasterCheckListDraftById(long loanMasterDraftId, bool isTracking = false)
        {
            return await GetByIdAsync(loanMasterDraftId, isTracking);
        }

        public async Task<LoanMasterCheckListDraftSectionDto> GetAllLoanMasterCheckListDraftById(long loanMasterDraftId)
        {
            var items = await _dbContext.LoanMasterCheckListDrafts
                                .Where(x => x.LoanMasterDraftId == loanMasterDraftId)
                                .OrderByDescending(x => x.Id)
                                .ToListAsync();

            return new LoanMasterCheckListDraftSectionDto
            {
                Items = items.Select(x => _mapper.Map<LoanMasterCheckListDraftDto>(x)).ToList()
            };
        }
    }
}
