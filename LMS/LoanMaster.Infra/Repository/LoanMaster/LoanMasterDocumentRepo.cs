using AutoMapper;
using Galaxy.Infra;
using LMS.Dto;
using LMS.Persistence;
using LoanMasterModule.Application;
using LoanMasterModule.Domain;
using Microsoft.EntityFrameworkCore;

namespace LoanMasterModule.Infra
{
    public class LoanMasterDocumentRepo : Repository<LoanMasterDocument>, ILoanMasterDocumentRepo
    {
        private readonly LmsDbContext _dbContext;
        private readonly IServiceProvider _provider;
        private readonly IMapper _mapper;
        public LoanMasterDocumentRepo(LmsDbContext context, IServiceProvider Provider, IMapper mapper) : base(context)
        {
            _dbContext = context;
            _provider = Provider;
            _mapper = mapper;
        }
        public async Task<LoanMasterDocument> GetLoanMasterDocumentById(long loanMasterDocumentId, bool isTracking = false)
        {
            return await GetByIdAsync(loanMasterDocumentId);
        }
        public async Task<LoanMasterDocumentSectionDto> GetAllLoanMasterDocumentById(long loanMasterId)
        {
            var items = await _dbContext.LoanMasterDocuments
                                .Where(x => x.LoanMasterId == loanMasterId)
                                .OrderByDescending(x => x.Id)
                                .ToListAsync();

            return new LoanMasterDocumentSectionDto
            {
                Items = items.Select(x => _mapper.Map<LoanMasterDocumentDto>(x)).ToList(),
            };
        }
    }
}
