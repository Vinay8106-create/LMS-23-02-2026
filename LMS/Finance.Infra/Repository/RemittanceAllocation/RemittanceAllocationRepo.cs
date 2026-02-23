using AutoMapper;
using Finance.Domain;
using Finance.Interfaces;
using Galaxy.Infra;
using LMS.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Finance.Infra
{
    public class RemittanceAllocationRepo : Repository<RemittanceAllocation>, IRemittanceAllocationRepo
    {
        private readonly LmsDbContext _context;
        private readonly IMapper _mapper;
        private readonly IServiceProvider _serviceProvider;
        public RemittanceAllocationRepo(LmsDbContext dbContext, IMapper mapper, IServiceProvider serviceProvider) : base(dbContext)
        {
            _context = dbContext;
            _mapper = mapper;
            _serviceProvider = serviceProvider;
        }

        public async Task<decimal> GetTotalAllocatedAmountForRemittanceAsync(long remittanceId)
        {
            var TotalAllocatedAmount = await _context.Set<RemittanceAllocation>()
                .Where(x => x.FromRemittanceId == remittanceId)
                .SumAsync(x => x.AllocatedAmount ?? 0);

            return TotalAllocatedAmount;
        }
    }
}
