using Finance.Domain;
using Finance.Interfaces;
using Galaxy.Domain.Exceptions;
using LMS.Constants;
using Microsoft.EntityFrameworkCore;
using System.Net;

namespace Finance.Application
{
    public class AllocationService : IAllocationService
    {
        protected readonly IFinanceUow _financeUow;
        public AllocationService(IFinanceUow financeUow)
        {
            _financeUow = financeUow;
        }

        public virtual async Task<decimal> GetTotalAllocatedAmountForRemittanceAsync(long remittanceId)
        {
            if (remittanceId <= 0)
                return 0;
            return await _financeUow.RemittanceAllocationRepo.GetTotalAllocatedAmountForRemittanceAsync(remittanceId);
        }
        public virtual async Task AllocateSourceToRemittanceAsync(long remittanceId, string sourceType, long sourceId)
        {
            if (remittanceId <= 0 || string.IsNullOrWhiteSpace(sourceType) || sourceId <= 0)
                return;

            var remittance = await _financeUow.RemittanceRepo.GetByIdAsync(remittanceId);
            if (remittance == null)
                return;

            var sourceAmount = await GetSourceAmountAsync(sourceType, sourceId);
            if (sourceAmount <= 0)
                throw new BusinessException("Allocation failed: Source amount is zero or negative.", HttpStatusCode.BadRequest);

            var allocatedSourceAmount = await GetTotalAllocatedToSourceAsync(sourceType, sourceId);
            if (allocatedSourceAmount >= sourceAmount)
                throw new BusinessException("Allocation failed: Source is already fully allocated.", HttpStatusCode.BadRequest);

            var allocatedRemittanceAmount = await _financeUow.RemittanceAllocationRepo.GetTotalAllocatedAmountForRemittanceAsync(remittanceId);
            if (allocatedRemittanceAmount >= remittance.RemittanceAmount)
                throw new BusinessException("Allocation failed: Remittance is already fully allocated.", HttpStatusCode.BadRequest);

            decimal receivableAmount = sourceAmount - allocatedSourceAmount;
            decimal availableRemittance = remittance.RemittanceAmount.Value - allocatedRemittanceAmount;
            decimal allocationAmount = Math.Min(receivableAmount, availableRemittance);

            if (allocationAmount == 0.0M)
                return;

            var allocation = new RemittanceAllocation
            {
                FromRemittanceId = remittance.Id,
                ToReferenceValue = sourceType,
                ReferenceSourceId = sourceId,
                AllocationDate = DateTime.UtcNow,
                AllocatedAmount = allocationAmount
            };

            await _financeUow.RemittanceAllocationRepo.AddAsync(allocation);
            await _financeUow.SaveChangesAsync();

            await FinalizeAllocationStatusAsync(sourceType, sourceId, remittance);
        }
        private async Task FinalizeAllocationStatusAsync(string sourceType, long sourceId, Remittance remittance)
        {
            var totalAllocatedFromRemittance = await GetTotalAllocatedAmountForRemittanceAsync(remittance.Id);

            remittance = await _financeUow.RemittanceRepo.GetByIdAsync(remittance.Id, true);

            decimal availableRemittance = remittance.RemittanceAmount.Value - totalAllocatedFromRemittance;

            remittance.AllocationStatusValue = availableRemittance switch
            {
                0.0M => FinanceConstants.Remittance.RemittanceAllocation.FullyAllocated,
                > 0.0M => FinanceConstants.Remittance.RemittanceAllocation.PartiallyAllocated,
                _ => FinanceConstants.Remittance.RemittanceAllocation.UnAllocated
            };

            await _financeUow.SaveChangesAsync();
        }
        private async Task<decimal> GetSourceAmountAsync(string sourceType, long sourceId)
        {
            return sourceType switch
            {
                var s when s == FinanceConstants.RemittanceAllocationConstant.Reference.CreditMemo =>
                    await _financeUow.CreditMemoRepo.Query(x => x.Id == sourceId)
                        .Select(x => (decimal?)x.CreditMemoAmount)
                        .FirstOrDefaultAsync() ?? 0.0M
            };
        }
        private async Task<decimal> GetTotalAllocatedToSourceAsync(string sourceType, long sourceId)
        {
            return await _financeUow.RemittanceAllocationRepo
                .Query(x => x.ToReferenceValue == sourceType && x.ReferenceSourceId == sourceId)
                .SumAsync(x => (decimal?)x.AllocatedAmount) ?? 0.0M;
        }
        public virtual async Task UnAllocateSourceToRemittanceAsync(long remittanceId, string SourceType, long SourceId)
        {
            if (remittanceId <= 0 || string.IsNullOrWhiteSpace(SourceType) || SourceId <= 0)
                return;

            var remittance = await _financeUow.RemittanceRepo.GetByIdAsync(remittanceId);
            if (remittance == null)
                throw new BusinessException("Remittance not found.", HttpStatusCode.NotFound);

            var totalAllocatedToSource = await _financeUow.RemittanceAllocationRepo
                .Query(x => x.ToReferenceValue == SourceType && x.ReferenceSourceId == SourceId && x.FromRemittanceId == remittanceId)
                .SumAsync(x => (decimal?)x.AllocatedAmount) ?? 0.0M;

            if (totalAllocatedToSource == 0.0M)
                throw new BusinessException("Unallocation failed: Source is not allocated to this remittance.", HttpStatusCode.BadRequest);

            var allocation = new RemittanceAllocation
            {
                FromRemittanceId = remittanceId,
                ToReferenceValue = SourceType,
                ReferenceSourceId = SourceId,
                AllocationDate = DateTime.UtcNow,
                AllocatedAmount = totalAllocatedToSource * -1
            };
            await _financeUow.RemittanceAllocationRepo.AddAsync(allocation);
            await _financeUow.SaveChangesAsync();

            await FinalizeAllocationStatusAsync(SourceType, SourceId, remittance);
        }

        public async Task UnAllocateAsync(CreditMemo creditMemo)
        {
            await UnAllocateSourceToRemittanceAsync(creditMemo.RemittanceId ?? 0, LmsCommonConstants.SourceType.CreditMemo,
                creditMemo.Id);
        }
    }
}
