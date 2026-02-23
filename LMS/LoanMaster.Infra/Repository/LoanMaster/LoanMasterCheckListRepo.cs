using AutoMapper;
using Galaxy.Infra;
using LMS.Dto;
using LMS.Persistence;
using LoanMasterModule.Application;
using LoanMasterModule.Domain;
using Microsoft.EntityFrameworkCore;

namespace LoanMasterModule.Infra
{
    public class LoanMasterCheckListRepo : Repository<LoanMasterCheckList>, ILoanMasterCheckListRepo
    {
        private readonly LmsDbContext _dbContext;
        private readonly IServiceProvider _provider;
        private readonly IMapper _mapper;
        public LoanMasterCheckListRepo(LmsDbContext context, IServiceProvider Provider, IMapper mapper) : base(context)
        {
            _dbContext = context;
            _provider = Provider;
            _mapper = mapper;
        }
        public async Task<LoanMasterCheckList> GetLoanMasterCheckListById(long loanMasterCheckListId, bool isTracking = false)
        {
            return await GetByIdAsync(loanMasterCheckListId);
        }
        public async Task<LoanMasterCheckListSectionDto> GetAllLoanMasterCheckListById(long loanMasterId)
        {
            var items = await _dbContext.LoanMasterCheckLists
                                .Where(x => x.LoanMasterId == loanMasterId)
                                .OrderByDescending(x => x.Id)
                                .ToListAsync();
            return new LoanMasterCheckListSectionDto
            {
                Items = items.Select(x => _mapper.Map<LoanMasterCheckListDto>(x)).ToList()
            };
        }
    }
}
