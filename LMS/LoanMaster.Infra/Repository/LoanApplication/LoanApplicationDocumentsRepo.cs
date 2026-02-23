using AutoMapper;
using Galaxy.Domain.Exceptions;
using Galaxy.Infra;
using LMS.Dto;
using LMS.Persistence;
using LoanMasterModule.Application;
using Microsoft.EntityFrameworkCore;

namespace LoanMasterModule.Infra
{
    public class LoanApplicationDocumentsRepo : Repository<Domain.LoanApplicationDocuments>, ILoanApplicationDocumentsRepo
    {
        private readonly LmsDbContext _loanMasterDbContext;
        private readonly IMapper _mapper;

        public LoanApplicationDocumentsRepo(LmsDbContext loanMasterDbContext, IMapper mapper) : base(loanMasterDbContext)
        {
            _loanMasterDbContext = loanMasterDbContext;
            _mapper = mapper;
        }
        public async Task<Domain.LoanApplicationDocuments> GetLoanApplicationDocumentById(long loanApplicationDocumentId, bool isTracking)
        {
            return await GetByIdAsync(loanApplicationDocumentId, isTracking);
        }
        public async Task<LoanApplicationDocumentsSectionDto> GetAllLoanApplicationDocumentsByIdAsync(long loanApplicationId)
        {
            var result = await _loanMasterDbContext.LoanApplicationDocuments
                            .Where(x => x.LoanApplicationId == loanApplicationId)
                            .OrderByDescending(x => x.Id)
                            .ToListAsync();
            if (result.Count == 0) throw new BusinessException("Invalid Loan Appliocation Id");

            return new LoanApplicationDocumentsSectionDto
            {
                Items = result.Select(x => _mapper.Map<LoanApplicationDocumentsDto>(x)).ToList() ?? new List<LoanApplicationDocumentsDto>()
            };
        }
    }
}
