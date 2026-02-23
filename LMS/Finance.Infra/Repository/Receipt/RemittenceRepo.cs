using AutoMapper;
using Finance.Domain;
using Finance.Interfaces;
using Galaxy.Domain.Models;
using Galaxy.Infra;
using LMS.Constants;
using LMS.Dto;
using LMS.Persistence;
using LMS.S2SLogic;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Finance.Infra
{
    public class RemittanceRepo : Repository<Remittance>, IRemittanceRepo
    {
        private readonly LmsDbContext _context;
        private readonly IMapper _mapper;
        private readonly IServiceProvider _serviceProvider;
        private readonly IS2SLogic _s2sLogic;
        private readonly BaseRequestProfile _UserProfile;

        public IS2SLogic GetServiceProvider() => _serviceProvider.GetRequiredService<IS2SLogic>();

        public RemittanceRepo(LmsDbContext context, IMapper mapper,
            IServiceProvider serviceProvider, BaseRequestProfile userProfile, IS2SLogic s2sLogic) : base(context)
        {
            _context = context;
            _mapper = mapper;
            _serviceProvider = serviceProvider;
            _UserProfile = userProfile;
            _s2sLogic = s2sLogic;
        }

        private static readonly SemaphoreSlim _refNoLock = new(1, 1);

        public async Task<Remittance> InsertAsync(Remittance remittance)
        {
            await AddAsync(remittance);
            return remittance;
        }

        public async Task<Domain.Remittance> UpdateAsync(RemittanceDto request)
        {
            var existingRecord = await dbSet
                .Where(x => x.Id == request.Id)
                .AsTracking()
                .FirstOrDefaultAsync();

            if (existingRecord is not null && existingRecord.Id > 0)
            {
                _mapper.Map(request, existingRecord);
            }
            return existingRecord ?? new Domain.Remittance();
        }

        public async Task<bool> IsPolicyUsedInOtherReceipt(long @RemittanceId, long @PolicyId, long @ReceiptId)
        {
            await _refNoLock.WaitAsync();
            try
            {
                var result = await StoredProcedureExecForBoolean(
                    FinanceConstants.StoredProcedure.SpGetPendingAndCompletedRemittance,
                   new {
                       @RemittanceId,
                       @PolicyId,
                       @ReceiptId
                   }
                );

                return result;
            }
            finally
            {
                _refNoLock.Release();
            }
        }

        private async Task<bool> StoredProcedureExecForBoolean(string storedProcedure, object parameters)
        {
            using var reader = await _context.ExecuteSpAsync(storedProcedure, parameters);
            var result = await reader.ReadAsync();

            // If any record exists, return true
            return result != null && result.Any();
        }

        public async Task<decimal?> GetRemittanceTotalAllocatedAmount(long remittanceID)
        {
            var allocations = await (
                from remAll in _context.RemittanceAllocations
                join remittance in _context.Remittances
                    on remAll.FromRemittanceId equals remittance.Id into remittanceJoin
                from remittance in remittanceJoin.DefaultIfEmpty()
                where remittance.Id == remittanceID
                select new {
                    AllocatedAmount = remAll.AllocatedAmount ?? 0.0m,
                    RemittanceAmount = remittance.RemittanceAmount
                }
            ).ToListAsync();

            if (allocations == null || allocations.Count == 0)
                return null;

            var remittanceAmount = allocations.First().RemittanceAmount;
            var allocatedSum = allocations.Sum(x => x.AllocatedAmount);

            return remittanceAmount - allocatedSum;
        }

        public async Task<List<Remittance>> GetPendingAllocationsAsync()
        {
            try
            {
                var remittances = await (from r in _context.Remittances
                                         join rec in _context.Set<Receipt>() on r.ReceiptId equals rec.Id
                                         join dp in _context.Set<DepositBook>() on rec.CashCounterDepositBookId equals dp.Id
                                         where
                                            // Remittance completed
                                            r.RemittanceStatusValue == FinanceConstants.Remittance.RemittanceStatus.Completed &&
                                            //// New,Adjustment,Transfer In Contribution
                                            //(r.RemittanceCodeValue == FinanceConstants.Receipt.Remittance.RemittanceCode.NewContribution ||
                                            // r.RemittanceCodeValue == FinanceConstants.Receipt.Remittance.RemittanceCode.AdjustmentContribution ||
                                            // r.RemittanceCodeValue == FinanceConstants.Receipt.Remittance.RemittanceCode.TransferIn) &&
                                            // Receipt completed
                                            rec.ReceiptStatusValue == FinanceConstants.Receipt.Status.Completed &&
                                            // Deposit Book Reconciled (Fully or Partially)
                                            (dp.StatusValue == FinanceConstants.DepositBook.DepositBookStatus.FullyReconciled ||
                                             dp.StatusValue == FinanceConstants.DepositBook.DepositBookStatus.PartlyReconciled) &&
                                            // Unallocated or Partially Allocated
                                            (r.AllocationStatusValue == FinanceConstants.Remittance.RemittanceAllocation.UnAllocated ||
                                             r.AllocationStatusValue == FinanceConstants.Remittance.RemittanceAllocation.PartiallyAllocated)
                                         select r)
                                    .ToListAsync();

                return remittances;
            }
            catch (Exception ex)
            {
                return new List<Remittance>();
            }
        }


        public async Task<bool> ValidateHigherOfficer(string metadataName)
        {
            var entityUser = await GetServiceProvider().Admin.LoadUserInformationByUserLoginId(_UserProfile.CurrentUser);

            if (entityUser != null && await GetServiceProvider().Admin.ValidateUserInConfiguredGroup(
                            FinanceConstants.Receipt.HasAccess.Id, FinanceConstants.Receipt.Status.Completed,
                            metadataName, entityUser.Id))
            {
                return true;
            }
            return false;
        }

        public async Task<RemittanceAllocations> GetRemittanceAllocationsAsync(long receiptId)
        {
            try
            {
                var query = from receipt in _context.Receipts.AsNoTracking()
                            join rem in _context.Remittances on receipt.Id equals rem.ReceiptId
                            join allocation in _context.RemittanceAllocations on rem.Id equals allocation.FromRemittanceId
                            where receipt.Id == receiptId && receipt.ReceiptStatusValue == FinanceConstants.Receipt.Status.Completed
                            select new {
                                Allocation = allocation,
                                Remittance = rem,
                                Receipt = receipt
                            };

                var results = await query.ToListAsync();

                var response = new RemittanceAllocations();

                foreach (var item in results)
                {
                    var dto = _mapper.Map<RemittanceAllocationDto>(item.Allocation);

                    dto.FromRemittanceId = item.Remittance.Id;
                    dto.AllocationStatusValue = item.Remittance.AllocationStatusValue;

                    dto.AllocationStatusDescription = await _context.ConfigValues
                        .Where(x => x.ConfigId == item.Remittance.AllocationStatusId && x.ConfigConstant == item.Remittance.AllocationStatusValue)
                        .Select(x => x.Description)
                        .FirstOrDefaultAsync() ?? string.Empty;

                    dto.RemittanceAmount = item.Remittance.RemittanceAmount;

                    if (item.Remittance.CustomerId.HasValue && item.Remittance.CustomerId > 0)
                    {

                        if (dto.ToReferenceValue == FinanceConstants.RemittanceAllocationConstant.Reference.CreditMemo)
                        {
                            dto.SourceRefNo = await _context.CreditMemos.Where(x => x.Id == dto.ReferenceSourceId)
                                .Select(x => x.CreditMemoRefNo)
                                .FirstOrDefaultAsync() ?? string.Empty;
                        }
                    }

                    response.Items.Add(dto);
                }

                return response;
            }
            catch
            {
                return new RemittanceAllocations();
            }
        }

        public async Task<int> GetMaxRemittanceSequenceAsync(long? receiptId)
        {
            var refNos = await _context.Remittances
                .Where(r => r.ReceiptId == receiptId && r.RemittanceRefNo != null)
                .Select(r => r.RemittanceRefNo)
                .ToListAsync();

            return refNos
                .Select(r => {
                    var parts = r.Split(new[] { "-RM" }, StringSplitOptions.None);
                    return parts.Length > 1 && int.TryParse(parts[1], out var n) ? n : 0;
                })
                .DefaultIfEmpty(0)
                .Max();
        }

        public async Task<Remittances> GetRemittancesByReceiptIdAsync(long receiptId)
        {
            var receipt = await _context.Receipts.AsNoTracking().FirstOrDefaultAsync(x => x.Id == receiptId);
            if (receipt == null || receipt.Id == 0) return new Remittances();

            using (var reader = await _context.ExecuteSpAsync("GetRemittancesByReceiptId", new { @ReceiptId = receiptId }))
            {
                var remittances = await reader.ReadAsync();

                var response = receipt.ReceiptStatusValue is FinanceConstants.Receipt.Status.Created
                    ? await LoadRemittancesWithDDLByReceiptIdAsync(receipt, remittances)
                    : await LoadRemittancesByReceiptIdAsync(receipt, remittances);

                response.TotalRemittanceAmount = response.Items.Sum(x => x.RemittanceAmount);
                response.Items = response.Items.OrderBy(x => x.Id).ToList();

                return response;
            }
        }

        private async Task<Remittances> LoadRemittancesWithDDLByReceiptIdAsync(Receipt receipt, IEnumerable<dynamic> remittances)
        {
            var response = new Remittances();

            var updatedRemittances = remittances.Select(r => {
                r.ConversionDate = r.ConversionDate != null
                    ? DateOnly.FromDateTime(r.ConversionDate)
                    : null;
                return r;
            }).ToList();

            foreach (var rem in updatedRemittances)
            {
                var dto = _mapper.Map<RemittanceDto>(rem);
                await ValidateRemittanceAccess(dto, receipt);

                //if (dto.CustomerId is not null && dto.CustomerId > 0)
                //{
                //    dto.PolicyItems = await _s2sLogic.Customer.GetPolicyDDLByCustomer(dto.CustomerId, "");

                //    bool hasPolicy = dto.InsurancePolicyId > 0;

                //    if (hasPolicy)
                //    {
                //        var policyList = dto.PolicyItems.Value as List<DDLClass> ?? new List<DDLClass>();

                //        bool policyExists = policyList.Any(x => x.Id == dto.InsurancePolicyId);

                //        if (!policyExists)
                //        {
                //            dto.PolicyItems.Value.Add(new DDLClass
                //            {
                //                Id = dto.InsurancePolicyId,
                //                Constant = dto.PolicyNo ?? "",
                //                Description = dto.PolicyNo ?? ""
                //            });
                //        }
                //    }

                //    response.Items ??= new List<RemittanceDto>();
                //    response.Items.Add(dto);
                //}
            }

            return response;
        }

        private async Task<Remittances> LoadRemittancesByReceiptIdAsync(Receipt receipt, IEnumerable<dynamic> remittances)
        {
            var response = new Remittances();

            var updatedRemittances = remittances.Select(r => {
                r.ConversionDate = r.ConversionDate != null ? DateOnly.FromDateTime(r.ConversionDate) : null;
                return r;
            }).ToList();


            foreach (var rem in updatedRemittances)
            {
                var dto = _mapper.Map<RemittanceDto>(rem);
                await ValidateRemittanceAccess(dto, receipt);

                if (dto.CustomerId is not null && dto.CustomerId > 0)
                {
                    //dto.PolicyItems = await _s2sLogic.Customer.GetPolicyDDLByCustomer(dto.CustomerId, "");
                    //if (dto.InsurancePolicyId > 0)
                    //{
                    //    var policyList = dto.PolicyItems.Value as List<DDLClass> ?? new List<DDLClass>();

                    //    bool policyExists = policyList.Any(x => x.Id == dto.InsurancePolicyId);

                    //    if (!policyExists)
                    //    {
                    //        dto.PolicyItems.Value.Add(new DDLClass
                    //        {
                    //            Id = dto.InsurancePolicyId,
                    //            Constant = dto.PolicyNo ?? "",
                    //            Description = dto.PolicyNo ?? ""
                    //        });
                    //    }

                    //}

                    response.Items ??= new List<RemittanceDto>();
                    response.Items.Add(dto);
                }
            }
            return response;
        }

        private async Task<RemittanceDto> ValidateRemittanceAccess(RemittanceDto dto, Receipt receipt)
        {
            dto.CanEditRemittance = false;

            bool isHigherOfficer = await ValidateHigherOfficer(FinanceConstants.Receipt.HasAccess.HasRemittanceEditAccess) &&
                   receipt.ReceiptStatusValue == FinanceConstants.Receipt.Status.Completed;

            bool isSameUser = receipt.CreatedBy == _UserProfile.CurrentUser;

            if (isSameUser || isHigherOfficer)
            {
                dto.CanEditRemittance = receipt.ReceiptStatusValue switch
                {
                    FinanceConstants.Receipt.Status.Cancelled => false,
                    var status when status != FinanceConstants.Receipt.Status.Completed => true,
                    //FinanceConstants.Receipt.ReceiptStatus.ReceiptCompleted when dto.InvoiceId is not null && dto.InvoiceId > 0 => false,
                    FinanceConstants.Receipt.Status.Completed when dto.AllocationStatusValue == FinanceConstants.Remittance.RemittanceAllocation.UnAllocated => true,
                    _ => false
                };
            }
            return dto;
        }
    }
}
