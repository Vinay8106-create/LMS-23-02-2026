using AutoMapper;
using Finance.Domain;
using Finance.Interfaces;
using Galaxy.Domain.Exceptions;
using Galaxy.Dto;
using LMS.Constants;
using LMS.Dto;
using LMS.Utility;
using Master.Application;
using Microsoft.Extensions.DependencyInjection;
using System.Net;

namespace Finance.Application
{
    public class CreditMemoCommandService : ICreditMemoCommandService
    {
        protected readonly IMapper _mapper;
        protected readonly IFinanceUow _financeUow;
        protected readonly IServiceProvider _serviceProvider;
        protected readonly ICreditMemoWorkFlowService _creditMemoWorkFlowService;
        protected readonly ICustomerService _customerService;
        protected readonly ICreditMemoValidatorService _creditMemoValidatorService;
        protected readonly IAllocationService _allocationService;
        protected readonly ICreditMemoLedgerService _creditMemoLedgerService;
        protected readonly ICreditMemoAllocationService _creditMemoAllocationService;

        public CreditMemoCommandService(IMapper mapper, IFinanceUow financeUow,
            IServiceProvider serviceProvider, ICreditMemoWorkFlowService creditMemoWorkFlowService,
            ICustomerService customerService, ICreditMemoValidatorService creditMemoValidatorService,
            IAllocationService allocationService, ICreditMemoLedgerService creditMemoLedgerService, ICreditMemoAllocationService creditMemoAllocationService)
        {
            _mapper = mapper;
            _financeUow = financeUow;
            _serviceProvider = serviceProvider;
            _creditMemoWorkFlowService = creditMemoWorkFlowService;
            _customerService = customerService;
            _creditMemoValidatorService = creditMemoValidatorService;
            _allocationService = allocationService;
            _creditMemoLedgerService = creditMemoLedgerService;
            _creditMemoAllocationService = creditMemoAllocationService;
        }

        #region Search Credit Memo
        public virtual async Task<SearchResult<CreditMemoSearchResultsDto>> SearchCreditMemosAsync(CreditMemoSearchDto request)
        {
            ArgumentNullException.ThrowIfNull(request);

            request.OrderByColumnName ??= nameof(CreditMemoSearchResultsDto.Id);

            var result = await _financeUow.CreditMemoSearchRepo.SearchAsync(request)
                            ?? new SearchResult<CreditMemoSearchResultsDto>();

            result.Msg ??= new AppMessage();
            var message = await _financeUow.MessageRepo.GetMessageByNo(result.TotalCount > 0 ? 4 : 3, result.TotalCount);

            result.Msg.InfoMessage = _mapper.Map(message, result.Msg.InfoMessage);

            return result;
        }
        #endregion

        #region Create Credit Memo
        public virtual async Task<CreditMemoHeaderInformationDto> CreateCreditMemo()
        {
            return new CreditMemoHeaderInformationDto
            {
                CreditMemoDate = DateOnly.FromDateTime(DateTime.UtcNow),
                CreditMemoStatusId = FinanceConstants.CreditMemoConstant.Status.Id,
                CreditMemoStatusValue = FinanceConstants.CreditMemoConstant.Status.PendingVerification,
                Msg = new AppMessage
                {
                    InfoMessage = new uMessageDto
                    {
                        Msg = string.Empty,
                    }
                }
            };
        }
        #endregion

        #region Save Credit Memo
        public virtual async Task<CreditMemoHeaderInformationDto> SaveCreditMemo(CreditMemoHeaderInformationDto creditMemoHeaderInformationDto)
        {
            try
            {
                if (creditMemoHeaderInformationDto == null) return new CreditMemoHeaderInformationDto();

                var creditMemo = _mapper.Map<CreditMemo>(creditMemoHeaderInformationDto);

                await _creditMemoValidatorService.ValidateCreditMemo(creditMemo, creditMemoHeaderInformationDto);
                int affectedRows = 0;
                if (creditMemo.Id > 0)
                {
                    creditMemo = await _financeUow.CreditMemoRepo.UpdateCreditMemo(creditMemoHeaderInformationDto);
                    affectedRows = await _financeUow.SaveChangesAsync();
                }
                else
                {
                    if (string.IsNullOrEmpty(creditMemo.CreditMemoRefNo))
                        creditMemo.CreditMemoRefNo = await _serviceProvider.GetRequiredService<IRefNoWrapper>().GenerateRefNo(LmsCommonConstants.ApplicationRefNo.CreditMemo);

                    await _financeUow.CreditMemoRepo.InsertCreditMemo(creditMemo);
                    affectedRows = await _financeUow.SaveChangesAsync();

                    await _creditMemoWorkFlowService.InitiateWorkflow(creditMemo);
                }
                creditMemo.AddUpdateInfo(affectedRows);
                var response = _mapper.Map<CreditMemoHeaderInformationDto>(creditMemo);
                response.CustomerName = creditMemoHeaderInformationDto.CustomerName;
                response.CustomerRefNo = creditMemoHeaderInformationDto.CustomerRefNo;
                response.CreditMemoAvailableAmount = creditMemoHeaderInformationDto.CreditMemoAvailableAmount;
                response.IsReloadAccess = true;
                response.IsReladAssignedOfficerPanel = true;
                response.IsReloadEmailHistroyPanel = true;
                response.IsReloadParent = true;
                response.IsReloadStatusPanel = true;
                response.IsReloadReciept = false;
                response.IsReloadRefund = false;
                return response;
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region Get Credit Memo By Id
        public virtual async Task<CreditMemoHeaderInformationDto> GetCreditMemoById(long creditMemoId)
        {
            if (creditMemoId == 0) throw new BusinessException(await _financeUow.MessageRepo.GetMessageByNo(1, "Credit Memo Id"), HttpStatusCode.BadRequest);

            var creditMemo = await _financeUow.CreditMemoRepo.GetCreditMemoById(creditMemoId);

            if (creditMemo == null)
                throw new BusinessException(await _financeUow.MessageRepo.GetMessageByNo(70), HttpStatusCode.BadRequest);


            var response = _mapper.Map<CreditMemoHeaderInformationDto>(creditMemo);

            if (response.CreditMemoStatusValue == FinanceConstants.CreditMemoConstant.Status.Approved)
            {
                response.CreditMemoAvailableAmount = await CalculateCustomerAvailableAmount(creditMemo);
                response.IsReloadReciept = true;
                response.IsReloadRefund = true;
            }
            else
            {
                response.CreditMemoAvailableAmount = creditMemo.CreditMemoAmount;
                response.IsReloadReciept = false;
                response.IsReloadRefund = false;
            }
            await GetCustomerDetailForCreditMemo(response);
            response.IsReloadAccess = true;
            response.IsReladAssignedOfficerPanel = true;
            response.IsReloadEmailHistroyPanel = true;
            response.IsReloadParent = true;
            response.IsReloadStatusPanel = true;
            response.CurrentAssignedOfficer = creditMemo?.CreditMemoAssignedOfficerHistories?.Select(x => x.AssignedTo).LastOrDefault();
            response.Msg.InfoMessage = _mapper.Map<uMessageDto>(await _financeUow.MessageRepo.GetMessageByNo(71));
            return response;
        }

        public virtual async Task<decimal> CalculateCustomerAvailableAmount(CreditMemo creditMemo)
        {
            var RefundRequestUsageAmount = await GetRefundRequestUsageAmount(creditMemo.Id);
            var ReceiptUsageAmount = await GetReceiptUsageAmount(creditMemo.Id);
            var ToatalUsageAmount = RefundRequestUsageAmount + ReceiptUsageAmount;

            if (ToatalUsageAmount != null && ToatalUsageAmount > 0)
            {
                return creditMemo.CreditMemoAmount - ToatalUsageAmount;
            }
            return creditMemo.CreditMemoAmount;

        }

        public virtual async Task<decimal> GetRefundRequestUsageAmount(long creditMemoId)
        {
            return await _financeUow.CreditMemoRepo.GetAllRefundRequestTotalAmountByCreditMemoId(creditMemoId);
        }

        public virtual async Task<decimal> GetReceiptUsageAmount(long creditMemoId)
        {
            return await _financeUow.CreditMemoRepo.GetAllReceiptTotalAmountByCreditMemoId(creditMemoId);
        }

        private async Task GetCustomerDetailForCreditMemo(CreditMemoHeaderInformationDto response)
        {
            var Customer = await _customerService.GetCustomerByIdAsync(response.CustomerId);
            if (Customer != null)
            {
                response.CustomerRefNo = Customer.CustomerRefNo;
                response.CustomerName = Customer.FirstName;
            }
        }
        #endregion

        #region Delete Credit Memo
        public virtual async Task DeleteCreditMemoById(long CreditMemoId)
        {
            if (CreditMemoId <= 0) throw new BusinessException(await _financeUow.MessageRepo.GetMessageByNo(1033, "Credit Memo Id"), HttpStatusCode.BadRequest);
            var CreditMemo = await _financeUow.CreditMemoRepo.GetCreditMemoById(CreditMemoId);

            if (CreditMemo.CreditMemoStatusValue != FinanceConstants.CreditMemoConstant.Status.PendingVerification)
            {
                // Deletion not possible
                throw new BusinessException(await _financeUow.MessageRepo.GetMessageByNo(1036), HttpStatusCode.BadRequest);
            }
            CreditMemo.IsDeleted = true;
            await _financeUow.SaveChangesAsync();
        }
        #endregion

        #region Save Credit Memo Notes
        public async Task<NoteDetails> SaveCreditMemoNotes(NoteDetails noteDetails)
        {
            try
            {
                if (noteDetails == null) throw new ArgumentNullException(nameof(noteDetails));

                await _financeUow.BeginTransactionAsync();

                var creditMemoNotes = _mapper.Map<CreditMemoNotes>(noteDetails);
                await _creditMemoValidatorService.ValidateCreditMemoNotes(creditMemoNotes);

                if (noteDetails.ForeignKey > 0)
                {
                    var creditMemo = await _financeUow.CreditMemoRepo.GetCreditMemoById(noteDetails.ForeignKey);
                    if (creditMemo == null)
                        throw new BusinessException(await _financeUow.MessageRepo.GetMessageByNo(70), HttpStatusCode.BadRequest);

                    await _creditMemoValidatorService.ValidateCreditMemostatus(creditMemo, creditMemoNotes);

                    if (creditMemoNotes.CreditMemoStatusValue != creditMemo.CreditMemoStatusValue)
                    {
                        var oldStatusValue = creditMemo.CreditMemoStatusValue;

                        if (oldStatusValue != FinanceConstants.CreditMemoConstant.Status.Approved)
                        {
                            creditMemo.CreditMemoStatusValue = creditMemoNotes.CreditMemoStatusValue;
                            await _creditMemoWorkFlowService.CompleteWorkFlow(creditMemo, creditMemoNotes);  // Changed Here

                            if (creditMemo.CreditMemoStatusValue == FinanceConstants.CreditMemoConstant.Status.Approved)
                            {
                                await EntryBasedOnCreditMemoInRemittanceAllocation(creditMemo);
                                await _creditMemoLedgerService.PostLedgerAsync(creditMemo);     // Changed here
                                await _creditMemoAllocationService.UnAllocateAsync(creditMemo);  // Changed here
                            }
                        }
                        if (creditMemoNotes.CreditMemoStatusValue == FinanceConstants.CreditMemoConstant.Status.Cancelled && oldStatusValue == FinanceConstants.CreditMemoConstant.Status.Approved)
                        {
                            await _creditMemoValidatorService.ValidateIfCreditMemoStatusIsCancelled(creditMemo.Id);

                            var CreditMem = await _financeUow.CreditMemoRepo.GetByIdAsync(creditMemo.Id, true);
                            CreditMem.CreditMemoStatusValue = creditMemoNotes.CreditMemoStatusValue;
                            await _creditMemoWorkFlowService.InsertCreditMemoStatusHistory(creditMemo);
                            await _financeUow.SaveChangesAsync();
                            await _creditMemoLedgerService.ReverseLedgerAsync(creditMemo);
                        }
                    }
                    creditMemoNotes = await InsertCreditMemoNotes(creditMemo, creditMemoNotes);
                }
                await _financeUow.CommitTransactionAsync();
                var response = _mapper.Map<NoteDetails>(creditMemoNotes);
                response.IsReloadParent = true;
                response.IsReloadStatus = true;
                response.IsReloadAssignOfficer = true;
                response.IsReloadEmail = true;
                return response;
            }
            catch (Exception)
            {
                await _financeUow.RollbackAsync();
                throw;
            }
        }

        private async Task EntryBasedOnCreditMemoInRemittanceAllocation(CreditMemo creditMemo)
        {
            await _allocationService.AllocateSourceToRemittanceAsync(creditMemo.RemittanceId ?? 0, LmsCommonConstants.SourceType.CreditMemo, creditMemo.Id);
        }

        public virtual async Task<CreditMemoNotes> InsertCreditMemoNotes(CreditMemo CreditMemo, CreditMemoNotes CreditMemoNotes)
        {
            await _financeUow.CreditMemoNotesRepo.AddAsync(CreditMemoNotes);
            await _financeUow.SaveChangesAsync();
            return CreditMemoNotes;
        }
        #endregion
    }
}
