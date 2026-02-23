using AutoMapper;
using Galaxy.Infra;
using LMS.Dto;
using LMS.Persistence;
using LoanMasterModule.Application;
using LoanMasterModule.Domain;
using Microsoft.EntityFrameworkCore;

namespace LoanMasterModule.Infra
{
    public class LoanMasterDraftDetailRepo : Repository<LoanMasterDraftDetail>, ILoanMasterDraftDetailRepo
    {
        private readonly LmsDbContext _dbContext;
        private readonly IServiceProvider _serviceProvider;
        private readonly IMapper _mapper;
        public LoanMasterDraftDetailRepo(LmsDbContext context, IServiceProvider serviceProvider, IMapper mapper) : base(context)
        {
            _dbContext = context;
            _serviceProvider = serviceProvider;
            _mapper = mapper;
        }

        public async Task<LoanMasterDraftDetail> GetLoanMasterDraftDetailById(long loanMasterDraftId, bool isTracking = false)
        {
            return await GetByIdAsync(loanMasterDraftId, isTracking);
        }

        public async Task<LoanMasterDraftDetailSectionDto> GetAllLoanMasterDraftDetailById(long loanMasterDraftDetailId)
        {
            var items = await _dbContext.LoanMasterDraftDetails
                                .Where(x => x.LoanMasterDraftId == loanMasterDraftDetailId)
                                .OrderByDescending(x => x.Id)
                                .AsTracking()
                                .ToListAsync();

            return new LoanMasterDraftDetailSectionDto
            {
                Items = items.Select(x => _mapper.Map<LoanMasterDraftDetailDto>(x)).ToList()
            };
        }
    }
}

