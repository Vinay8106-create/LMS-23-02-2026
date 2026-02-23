using AutoMapper;
using Galaxy.Infra;
using LMS.Dto;
using LMS.Persistence;
using LoanMasterModule.Application;
using LoanMasterModule.Domain;
using Microsoft.EntityFrameworkCore;

namespace LoanMasterModule.Infra
{
    public class LoanMasterAmountTypeRepo : Repository<LoanMasterAmountType>, ILoanMasterAmountTypeRepo
    {
        private readonly LmsDbContext _dbContext;
        private readonly IServiceProvider _serviceProvider;
        private readonly IMapper _mapper;
        public LoanMasterAmountTypeRepo(LmsDbContext context, IServiceProvider provider, IMapper mapper) : base(context)
        {
            _dbContext = context;
            _serviceProvider = provider;
            _mapper = mapper;
        }
        public async Task<LoanMasterAmountType> GetLoanMasterAmountTypeById(long loanMasterAmountTypeId, bool isTracking)
        {
            return await GetByIdAsync(loanMasterAmountTypeId);
        }
        public async Task<LoanMasterAmountTypeSectionDto> GetAllLoanMasterAmountTypeById(long loanMasterId)
        {
            var items = await _dbContext.LoanMasterAmountTypes
                                .Where(x => x.LoanMasterId == loanMasterId)
                                .OrderByDescending(x => x.Id)
                                .ToListAsync();

            return new LoanMasterAmountTypeSectionDto
            {
                Items = items.Select(x => _mapper.Map<LoanMasterAmountTypeDto>(x)).ToList(),
            };
        }
    }
}
