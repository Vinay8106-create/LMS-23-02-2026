using Finance.Domain;
using Finance.Interfaces;
using LMS.Constants;

namespace Finance.Application
{
    public class CreditMemoAllocationService : ICreditMemoAllocationService
    {
        protected readonly IAllocationService _AllocationService;

        public CreditMemoAllocationService(IAllocationService AllocationService)
        {
            _AllocationService = AllocationService;
        }

        public async Task UnAllocateAsync(CreditMemo creditMemo)
        {
            await _AllocationService.UnAllocateSourceToRemittanceAsync(
                creditMemo.RemittanceId ?? 0,
                LmsCommonConstants.SourceType.CreditMemo,
                creditMemo.Id);
        }
    }
}
