using AutoMapper;
using Galaxy.Infra;
using LMS.Dto;
using LMS.Persistence;
using LoanMasterModule.Application;
using LoanMasterModule.Domain;
using Microsoft.EntityFrameworkCore;

namespace LoanMasterModule.Infra
{
    public class LoanMasterDetailRepo : Repository<LoanMasterDetail>, ILoanMasterDetailRepo
    {
        private readonly LmsDbContext _dbContext;
        private readonly IServiceProvider _provider;
        private readonly IMapper _mapper;
        public LoanMasterDetailRepo(LmsDbContext context, IServiceProvider Provider, IMapper mapper) : base(context)
        {
            _dbContext = context;
            _provider = Provider;
            _mapper = mapper;
        }
        public async Task<LoanMasterDetail> GetLoanMasterDetailById(long loanMasterDetailId, bool isTracking = false)
        {
            return await GetByIdAsync(loanMasterDetailId);
        }
        public async Task<LoanMasterDetailSectionDto> GetAllLoanMasterDetailById(long loanMasterId)
        {
            var items = await _dbContext.LoanMasterDetails
                            .Where(x => x.LoanMasterId == loanMasterId)
                            .OrderByDescending(x => x.Id)
                            .ToListAsync();

            return new LoanMasterDetailSectionDto
            {
                Items = items.Select(x => _mapper.Map<LoanMasterDetailDto>(x)).ToList()
            };
        }
    }
}
