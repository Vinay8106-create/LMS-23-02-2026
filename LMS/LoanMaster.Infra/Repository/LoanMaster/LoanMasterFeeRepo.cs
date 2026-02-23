using AutoMapper;
using Galaxy.Infra;
using LMS.Dto;
using LMS.Persistence;
using LoanMasterModule.Application;
using LoanMasterModule.Domain;
using Microsoft.EntityFrameworkCore;

namespace LoanMasterModule.Infra
{
    public class LoanMasterFeeRepo : Repository<LoanMasterFee>, ILoanMasterFeeRepo
    {
        private readonly LmsDbContext _dbContext;
        private readonly IServiceProvider _provider;
        private readonly IMapper _mapper;
        public LoanMasterFeeRepo(LmsDbContext context, IServiceProvider Provider, IMapper mapper) : base(context)
        {
            _dbContext = context;
            _provider = Provider;
            _mapper = mapper;
        }
        public async Task<LoanMasterFee> GetLoanMasterFeeById(long loanMasterFeeId, bool isTracking = false)
        {
            return await GetByIdAsync(loanMasterFeeId);
        }
        public async Task<LoanMasterFeeSectionDto> GetAllLoanMasterFeeById(long loanMasterId)
        {
            var items = await _dbContext.LoanMasterFees
                                .Where(x => x.LoanMasterId == loanMasterId)
                                .OrderByDescending(x => x.Id)
                                .ToListAsync();

            return new LoanMasterFeeSectionDto
            {
                Items = items.Select(x => _mapper.Map<LoanMasterFeeDto>(x)).ToList()
            };
        }
    }
}
