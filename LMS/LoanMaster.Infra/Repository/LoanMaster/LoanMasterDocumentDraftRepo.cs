using AutoMapper;
using Galaxy.Infra;
using LMS.Dto;
using LMS.Persistence;
using LoanMasterModule.Application;
using LoanMasterModule.Domain;
using Microsoft.EntityFrameworkCore;

namespace LoanMasterModule.Infra
{
    public class LoanMasterDocumentDraftRepo : Repository<LoanMasterDocumentDraft>, ILoanMasterDocumentDraftRepo
    {
        private readonly LmsDbContext _dbContext;
        private readonly IServiceProvider _serviceProvider;
        private readonly IMapper _mapper;
        public LoanMasterDocumentDraftRepo(LmsDbContext context, IServiceProvider serviceProvider, IMapper mapper) : base(context)
        {
            _dbContext = context;
            _serviceProvider = serviceProvider;
            _mapper = mapper;
        }

        public async Task<LoanMasterDocumentDraft> GetLoanMasterDocumentDraftById(long loanMasterDocumentDraftId, bool isTracking = false)
        {
            return await GetByIdAsync(loanMasterDocumentDraftId, isTracking);
        }

        public async Task<LoanMasterDocumentDraftSectionDto> GetAllLoanMasterDocumentDraftById(long loanMasterDraftId)
        {
            var items = await _dbContext.LoanMasterDocumentDrafts
                                    .Where(x => x.LoanMasterDraftId == loanMasterDraftId)
                                    .OrderByDescending(x => x.Id)
                                    .ToListAsync();

            return new LoanMasterDocumentDraftSectionDto
            {
                Items = items.Select(x => _mapper.Map<LoanMasterDocumentDraftDto>(x)).ToList()
            };
        }
    }
}
