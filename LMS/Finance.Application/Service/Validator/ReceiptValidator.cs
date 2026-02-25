using AutoMapper;
using Finance.Domain;
using Finance.Interfaces;
using Galaxy.Domain.Exceptions;
using Galaxy.Domain.Models;
using LMS.Constants;
using LMS.Dto;
using LMS.S2SLogic;
using LMS.Utility;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System.Net;

namespace Finance.Application
{
    public class ReceiptValidator
    {
        protected readonly IMapper _mapper;
        protected readonly IS2SLogic _serviceCall;
        protected readonly IFinanceUow _FinanceUow;
        protected readonly BaseRequestProfile _UserProfile;
        protected readonly IServiceProvider _serviceProvider;
        protected readonly IRefNoWrapper _refNoWrapper;
        protected readonly ICreditMemoCommandService _creditMemoApplicationService;

        public ReceiptValidator(IMapper mapper, IFinanceUow FinanceUow, IS2SLogic s2SLogic,
            BaseRequestProfile UserProfile, IServiceProvider serviceProvider,
            IRefNoWrapper refNoWrapper, ICreditMemoCommandService creditMemoApplicationService)
        {
            _mapper = mapper;
            _FinanceUow = FinanceUow;
            _UserProfile = UserProfile;
            _serviceProvider = serviceProvider;
            _refNoWrapper = refNoWrapper;
            _serviceCall = s2SLogic;
            _creditMemoApplicationService = creditMemoApplicationService;
        }
        protected IDepositBookService depositBookService => _serviceProvider.GetRequiredService<IDepositBookService>();
        protected IAssignedCashierService assignedCashierService => _serviceProvider.GetRequiredService<IAssignedCashierService>();
        protected ICashCounterService cashCounterService => _serviceProvider.GetRequiredService<ICashCounterService>();
        //protected ICreditMemoService creditMemoService => _serviceProvider.GetRequiredService<ICreditMemoService>();


        protected async Task ValidateReceiptCreateStatus(DepositBookDto depositBook)
        {
            if (depositBook == null || depositBook.Id == 0) return;
            try
            {
                var existingReceipts = await _FinanceUow.ReceiptRepo
                    .Query(x => x.CashCounterDepositBookId == depositBook.Id)
                    .Where(x => x.ReceiptStatusValue == FinanceConstants.Receipt.Status.Created)
                    .ToListAsync();

                if (existingReceipts.Any())
                {
                    var message = await _FinanceUow.MessageRepo.GetMessageByNo(1027); // Receipt already exists in Created Status for this Selected Deposit Book.
                    throw new BusinessException(message.Msg, HttpStatusCode.BadRequest);
                }
            }
            catch (Exception EX)
            {
                throw EX;
            }
        }

        protected async Task<CashCounterCashierDto> GetValidAssignedCashier(long cashierId)
        {
            if (cashierId == 0 || await assignedCashierService.GetCashierByCashierId(cashierId) is not { Id: > 0 } cashier)
            {
                var message = await _FinanceUow.MessageRepo.GetMessageByNo(3580); // Assign Cashier has been not found
                throw new BusinessException(message, HttpStatusCode.BadRequest);
            }
            return cashier;
        }

        protected async Task<CashCounterDto> GetValidCashCounter(long cashCounterId)
        {
            if (cashCounterId == 0 || await cashCounterService.GetCashCounterById(cashCounterId) is not { Id: > 0 } cashCounter)
            {
                var message = await _FinanceUow.MessageRepo.GetMessageByNo(3582); // Cash Counter has been not found
                throw new BusinessException(message, HttpStatusCode.BadRequest);
            }
            return cashCounter;
        }

        protected async Task ValidateDepositBookHistory(long depositBookId)
        {
            var depositBookStatusHistory = await depositBookService.GetAllDepositBookStatusHistoryByDepositBookId(depositBookId);
            if (depositBookStatusHistory?.Items == null) return;

            if ((depositBookStatusHistory.Items.Count(x => x.StatusCode == FinanceConstants.DepositBook.DepositBookStatus.Open) > 1))
            {
                var errorMsg = await _FinanceUow.MessageRepo.GetMessageByNo(3583); // Receipt creation is not permitted in a deposit book that has been reopened
                throw new BusinessException(errorMsg.Msg, HttpStatusCode.BadRequest);
            }
        }

        protected async Task ValidateReceiptReceivedDate(ReceiptDto request)
        {
            var receipt = await _FinanceUow.ReceiptRepo.GetByIdAsync(request.Id);
            if (receipt != null && receipt.ReceivedDate.HasValue && request.ReceivedDate.HasValue && receipt.ReceivedDate.Value != request.ReceivedDate.Value)
            {
                if (receipt.Remittances == null || receipt.Remittances.Count == 0) return;

                var message = await _FinanceUow.MessageRepo.GetMessageByNo(3584); // The receipt received date cannot be changed unless the existing remittances are deleted.
                throw new BusinessException(message.Msg, HttpStatusCode.BadRequest);
            }
        }

        protected async Task<DepositBookDto> GetValidDepositBook()
        {
            if (await depositBookService.GetOpenedDepositBook(_UserProfile.CurrentUser, FinanceConstants.DepositBook.DepositBookStatus.Open) is not { Id: > 0 } depositBook)
            {
                var message = await _FinanceUow.MessageRepo.GetMessageByNo(3577); // No Deposit book has been found in Opened Status.
                throw new BusinessException(message, HttpStatusCode.BadRequest);
            }
            return depositBook;
        }

        protected async Task ValidateCurrencyChanged(ReceiptDto request)
        {
            if (request == null || request.Id == 0) return;

            var receipt = await _FinanceUow.ReceiptRepo.GetByIdAsync(request.Id);

            if (receipt is not null && request.ReceiptCurrencyValue != receipt.ReceiptCurrencyValue && receipt.Remittances.Count > 0)
            {
                var message = await _FinanceUow.MessageRepo.GetMessageByNo(1028, receipt.ReceiptCurrencyValue); // Cannot  change the Receipt Currency because there are existing remittances with {0} Currency for this receipt.
                throw new BusinessException(message, HttpStatusCode.BadRequest);
            }
        }

        protected async Task ValidateCompleteStatus(Receipt receipt)
        {
            var existingReceipt = await _FinanceUow.ReceiptRepo.GetByIdAsync(receipt.Id);
            if (existingReceipt == null || existingReceipt.Id == 0) return;

            if (existingReceipt.ReceiptStatusValue == FinanceConstants.Receipt.Status.Completed)
            {
                var errorMsg = await _FinanceUow.MessageRepo.GetMessageByNo(1029); // Receipt has already been completed.
                throw new BusinessException(errorMsg.Msg, HttpStatusCode.BadRequest);
            }
        }

        //protected async Task ValidateReUsageOfInvoice(Remittance remittance)
        //{
        //    if ((remittance.CustomerId != null && remittance.CustomerId > 0) ||
        //        remittance.InvoiceId == null || remittance.InvoiceId == 0)
        //        return;

        //    var existingRemittances = await _FinanceUow.RemittanceRepo
        //        .Query(x => x.ReceiptId == remittance.ReceiptId)
        //        .ToListAsync();

        //    bool isInvoiceAlreadyUsed = existingRemittances
        //        .Any(r => r.InvoiceId == remittance.InvoiceId && r.Id != remittance.Id);

        //    if (isInvoiceAlreadyUsed)
        //    {
        //        var message = await _FinanceUow.MessageRepo.GetMessageByNo(3586); // Same Invoice Already Used for this Receipt
        //        throw new BusinessException(message.Msg, HttpStatusCode.BadRequest);
        //    }
        //}

        protected async Task ValidateReceiptAndRemittanceCurrency(Remittance remittance, Receipt receipt)
        {
            if (receipt.ReceiptCurrencyValue != remittance.RemittanceCurrencyValue)
            {
                var message = await _FinanceUow.MessageRepo.GetMessageByNo(3615);//Kindly ensure Remittance Currency and Receipt Currency should be same before saving remittance.
                throw new BusinessException(message.Msg, HttpStatusCode.BadRequest);
            }
        }

        //protected async Task ValidatePolicyRemittanceAsync(RemittanceDto r)
        //{
        //    try
        //    {
        //        if (r.InsurancePolicyId <= 0) return;

        //        if (r.ConversionAmount == 0)
        //            throw new BusinessException((await _FinanceUow.MessageRepo.GetMessageByNo(3589)).Msg, HttpStatusCode.BadRequest); // Reporting currency cannot be zero check conversion rate and remittance amount.

        //        if (await _FinanceUow.RemittanceRepo.Query(x => x.ReceiptId == r.ReceiptId
        //            && x.InsurancePolicyId == r.InsurancePolicyId && x.Id != r.Id).AnyAsync())
        //            throw new BusinessException((await _FinanceUow.MessageRepo.GetMessageByNo(3590)).Msg, HttpStatusCode.BadRequest); //Policy already used.

        //        if (await _FinanceUow.RemittanceRepo.IsPolicyUsedInOtherReceipt(r.Id, r.InsurancePolicyId, r.ReceiptId))
        //            throw new BusinessException((await _FinanceUow.MessageRepo.GetMessageByNo(3591)).Msg, HttpStatusCode.BadRequest); //Selected Policy is already in Inprogress or Completed status in another receipt.

        //        //if (await _FinanceUow.RemittanceRepo.Query(x => x.ReceiptId == r.ReceiptId && x.InvoiceId == r.InvoiceId && x.Id != r.Id).AnyAsync())
        //        //    throw new BusinessException((await _FinanceUow.MessageRepo.GetMessageByNo(3613)).Msg, HttpStatusCode.BadRequest); // Invoice already used in same receipt
        //    }
        //    catch
        //    {
        //        throw;
        //    }
        //}

        protected async Task ValidateEntireReceipt(Receipt receipt)
        {
            await ValidateReceiptStatus(receipt);
            await ValidateDepositBookStatus(receipt);
            await ValidateRemittanceAndDetail(receipt);
            await ValidateMismatchAmounts(receipt);
            await ValidateCreditMemoAndReceiptAmounts(receipt);
        }
        protected async Task ValidateCreditMemoAndReceiptAmounts(Receipt receipt)
        {
            if (receipt.ReceiptDetails == null || receipt.ReceiptDetails.Count == 0) return;

            foreach (var detail in receipt.ReceiptDetails)
            {
                if (detail.ReceiptModeValue != FinanceConstants.ReceiptDetail.ReceiptMode.CreditMemo) continue;

                var creditMemo = await _FinanceUow.CreditMemoRepo.Query(x => x.CreditMemoRefNo == detail.TransactionNumber).FirstOrDefaultAsync();
                if (creditMemo == null) continue;

                var availableAmount = await _creditMemoApplicationService.CalculateCustomerAvailableAmount(creditMemo);

                if (detail.ReceiptAmount > availableAmount)
                {
                    var message = await _FinanceUow.MessageRepo.GetMessageByNo(3623, detail.TransactionNumber); // The total amount of Credit Memo - {0} used in the receipt detail exceeds its available amount.
                    throw new BusinessException(message, HttpStatusCode.BadRequest);
                }
            }
        }

        protected async Task ValidateReceiptStatus(Receipt receipt)
        {
            if (receipt.ReceiptStatusValue == FinanceConstants.Receipt.Status.Completed)
            {
                var message = await _FinanceUow.MessageRepo.GetMessageByNo(3585); // Receipt has already been completed.
                throw new BusinessException(message.Msg, HttpStatusCode.BadRequest);
            }
        }

        protected async Task ValidateDepositBookStatus(Receipt receipt)
        {
            var depositBook = await _FinanceUow.DepositBookRepo.Query(x => x.Id == receipt.CashCounterDepositBookId).FirstOrDefaultAsync();

            if (depositBook == null || depositBook.Id == 0)
            {
                var message = await _FinanceUow.MessageRepo.GetMessageByNo(70);
                throw new BusinessException(message, HttpStatusCode.BadRequest);
            }

            if (depositBook.StatusValue != FinanceConstants.DepositBook.DepositBookStatus.Open)
            {
                var message = await _FinanceUow.MessageRepo.GetMessageByNo(3593); // Receipt can be completed only if the deposit book is in Open status.
                throw new BusinessException(message, HttpStatusCode.BadRequest);
            }
        }

        protected async Task ValidateRemittanceAndDetail(Receipt receipt)
        {
            if (receipt.Remittances == null || receipt.Remittances.Count == 0)
            {
                var message = await _FinanceUow.MessageRepo.GetMessageByNo(3594, "Remittance", "Remittance"); // {0} information is missing for the current receipt. Kindly add {1} before completing the receipt.
                throw new BusinessException(message, HttpStatusCode.BadRequest);
            }

            if (receipt.ReceiptDetails == null || receipt.ReceiptDetails.Count == 0)
            {
                var message = await _FinanceUow.MessageRepo.GetMessageByNo(3594, "Receipt Detail", "Receipt Detail"); // {0} information is missing for the current receipt. Kindly add {1} before completing the receipt.
                throw new BusinessException(message, HttpStatusCode.BadRequest);
            }
        }

        protected async Task ValidateMismatchAmounts(Receipt receipt)
        {
            var remittanceAmounts = receipt.Remittances?.Sum(x => x.RemittanceAmount) ?? 0;
            var detailAmounts = receipt.ReceiptDetails?.Sum(x => x.ReceiptAmount) ?? 0;

            if (detailAmounts == remittanceAmounts) return;

            var message = await _FinanceUow.MessageRepo.GetMessageByNo(3595); // Receipt cannot be completed as the total remittance amount does not match the total receipt amount.
            throw new BusinessException(message, HttpStatusCode.BadRequest);
        }

        protected async Task ValidateCancelReceipt(Receipt receipt)
        {
            if (receipt.ReceiptStatusValue is not (FinanceConstants.Receipt.Status.Created or FinanceConstants.Receipt.Status.Completed))
            {
                var message = await _FinanceUow.MessageRepo.GetMessageByNo(3597); // Only Created or Completed Receipt allowed to Cancel.
                throw new BusinessException(message, HttpStatusCode.BadRequest);
            }
        }

        protected async Task ValidateCreditMemo(string receiptModeValue, decimal? availableAmount, decimal? receiptAmount)
        {
            if (receiptModeValue == FinanceConstants.ReceiptDetail.ReceiptMode.CreditMemo)
            {
                if (receiptAmount > availableAmount)
                {
                    var message = await _FinanceUow.MessageRepo.GetMessageByNo(3622); // Receipt Amount should not be greater than Credit Memo Available Amount.
                    throw new BusinessException(message, HttpStatusCode.BadRequest);
                }
            }
        }

        protected async Task ValidateReUsageOfCreditMemo(ReceiptDetail receiptDetail)
        {
            if (receiptDetail.ReceiptModeValue != FinanceConstants.ReceiptDetail.ReceiptMode.CreditMemo) return;

            var receipt = await _FinanceUow.ReceiptRepo.GetByIdAsync(receiptDetail.ReceiptId);
            if (receipt == null || receipt.Id == 0) return;

            var sameCreditMemoDetail = receipt.ReceiptDetails
                .Where(x => x.Id != receiptDetail.Id &&
                            x.ReceiptModeValue == FinanceConstants.ReceiptDetail.ReceiptMode.CreditMemo &&
                            x.TransactionNumber == receiptDetail.TransactionNumber)
                .FirstOrDefault();

            if (sameCreditMemoDetail == null) return;

            var message = await _FinanceUow.MessageRepo.GetMessageByNo(3599, receiptDetail.TransactionNumber); // Credit Memo - {0} already exists under this receipt.
            throw new BusinessException(message, HttpStatusCode.BadRequest);

        }

        protected async Task ValidateTotalReceiptAmounts(ReceiptDetailDto request)
        {
            var receipt = await _FinanceUow.ReceiptRepo.GetByIdAsync(request.ReceiptId);
            if (receipt == null) return;

            if (receipt.Remittances == null || receipt.Remittances.Count == 0)
            {
                var message = await _FinanceUow.MessageRepo.GetMessageByNo(3601); // Kindly add remittance before saving receipt detail.
                throw new BusinessException(message.Msg, HttpStatusCode.BadRequest);
            }

            var totalRemittanceAmounts = receipt.Remittances.Sum(x => x.RemittanceAmount);

            var existingReceiptAmounts = receipt.ReceiptDetails
                .Where(x => x.Id != request.Id)
                .Sum(x => x.ReceiptAmount);

            var totalReceiptAmounts = existingReceiptAmounts + request.ReceiptAmount;

            if (totalReceiptAmounts > totalRemittanceAmounts)
            {
                var message = await _FinanceUow.MessageRepo.GetMessageByNo(3600); // Receipt Detail cannot be added because the total remittance amount has already been equalized.
                throw new BusinessException(message.Msg, HttpStatusCode.BadRequest);
            }
        }

        protected async Task ValidateReceiptNo(Receipt receipt)
        {
            if (receipt == null)
            {
                var message = await _FinanceUow.MessageRepo.GetMessageByNo(3617); // No Receipt found for the specified Receipt No
                throw new BusinessException(message, HttpStatusCode.BadRequest);
            }
        }

        protected async Task ValidateActualReceiptStatus(ReceiptDto receiptDto)
        {
            if (receiptDto.ReceiptStatusValue == FinanceConstants.Receipt.Status.Completed) return;

            var message = await _FinanceUow.MessageRepo.GetMessageByNo(3618); // A Change Receipt can be retreived only when the receipt is in the 'Completed' state.
            throw new BusinessException(message, HttpStatusCode.BadRequest);
        }

        protected async Task ValidateTotalReceiptAmounts(ChangeReceiptDetailDto request)
        {
            var changeReceipt = await _FinanceUow.ChangeReceiptRepo.GetByIdAsync(request.ChangeReceiptId);
            if (changeReceipt == null) return;

            var totalRemittanceAmounts = changeReceipt.ChangeRemittances.Sum(x => x.RemittanceAmount);

            var existingReceiptAmounts = changeReceipt.ChangeReceiptDetails
                .Where(x => x.Id != request.Id)
                .Sum(x => x.ReceiptAmount);

            var totalReceiptAmounts = existingReceiptAmounts + request.ReceiptAmount;

            if (totalReceiptAmounts > totalRemittanceAmounts)
            {
                var message = await _FinanceUow.MessageRepo.GetMessageByNo(3600); // Receipt Detail cannot be added because the total remittance amount has already been equalized.
                throw new BusinessException(message.Msg, HttpStatusCode.BadRequest);
            }
        }

        protected virtual async Task ValidateLoginUser(long changeReceiptId, string userLoginId)
        {
            if (!await IsCurrentUserSameAsLastAssignedUser(changeReceiptId, userLoginId))
            {
                var message = await _FinanceUow.MessageRepo.GetMessageByNo(FinanceConstants.MessageNo.No_1025); // // A logged-in user is not allowed to change the status as the user is not in a configured group.
                throw new BusinessException(message, HttpStatusCode.BadRequest);
            }
        }

        public virtual async Task<bool> IsCurrentUserSameAsLastAssignedUser(long changeReceiptId, string userLoginId)
        {
            var lastAssignedOfficer = await _FinanceUow.ChangeReceiptAssignedOfficerHistoryRepo
                .Query(x => x.ChangeReceiptId == changeReceiptId)
                .OrderByDescending(x => x.Id)
                .FirstOrDefaultAsync();

            return lastAssignedOfficer is not null && string.Equals(userLoginId, lastAssignedOfficer.AssignedTo);
        }

        protected async Task ValidatChangeRemittanceStatus(ChangeRemittance changeRemittance)
        {
            var changeReceipt = await _FinanceUow.ChangeReceiptRepo.GetByIdAsync(changeRemittance.ChangeReceiptId, true);
            if (changeReceipt == null) return;

            if (changeReceipt.ChangeReceiptStatusValue is FinanceConstants.ChangeReceipt.Status.Approved or FinanceConstants.ChangeReceipt.Status.Cancelled)
            {
                var message = await _FinanceUow.MessageRepo.GetMessageByNo(3620, "Remittance"); // {0} details Cannot be Changed Once the Receipt has been Approved or Cancelled.
                throw new BusinessException(message, HttpStatusCode.BadRequest);
            }
        }


        protected async Task ValidateRemittanceCurrency(string baseCurrency, string targetCurrency)
        {
            if (baseCurrency != targetCurrency)
            {
                var companyCurrency = ApplicationWrapper.GetCompanyInfoFromToken(_UserProfile.Token).CurrencyValue;

                if ((baseCurrency != companyCurrency) && (companyCurrency != targetCurrency))
                    throw new BusinessException($"Remittance Currency '{baseCurrency}' or Conversion Currency '{targetCurrency}' must be same as Company Currency '{companyCurrency}'.");
            }
        }

        protected async Task ValidateChangeReceiptAndChangeRemittanceCurrency(ChangeRemittanceDto request)
        {
            if (request.ReceiptCurrenyValue != request.RemittanceCurrencyValue)
            {
                var message = await _FinanceUow.MessageRepo.GetMessageByNo(3615);
                throw new BusinessException(message.Msg, HttpStatusCode.BadRequest);
            }
        }

        protected async Task ValidateCurrencyChanged(ChangeReceiptDto request)
        {
            if (request == null || request.Id == 0) return;

            var changeReceipt = await _FinanceUow.ChangeReceiptRepo.GetByIdAsync(request.Id);

            if (changeReceipt is not null && request.ReceiptCurrencyValue != changeReceipt.ReceiptCurrencyValue && changeReceipt.ChangeRemittances?.Count > 0)
            {
                var message = await _FinanceUow.MessageRepo.GetMessageByNo(3619, changeReceipt.ReceiptCurrencyValue); // Cannot  change the Receipt Currency because there are existing remittances with {0} Currency for this receipt.
                throw new BusinessException(message, HttpStatusCode.BadRequest);
            }
        }
        protected async Task ValidateChangeReceiptReceivedDate(ChangeReceiptDto request)
        {
            var changeReceipt = await _FinanceUow.ChangeReceiptRepo.GetByIdAsync(request.Id);
            if (changeReceipt != null && changeReceipt.ReceiptReceivedDate.HasValue && request.ReceivedDate.HasValue && changeReceipt.ReceiptReceivedDate.Value != request.ReceivedDate.Value)
            {
                if (changeReceipt.ChangeRemittances == null || changeReceipt.ChangeRemittances.Count == 0) return;

                var message = await _FinanceUow.MessageRepo.GetMessageByNo(3584); // The receipt received date cannot be changed unless the existing remittances are deleted.
                throw new BusinessException(message.Msg, HttpStatusCode.BadRequest);
            }
        }
        protected async Task ValidateOrginalReceipt(ChangeReceiptDto request)
        {
            var receipt = await _FinanceUow.ReceiptRepo.Query(x => x.ReceiptRefNo == request.OriginalReceiptTransactionNo).FirstOrDefaultAsync();
            await ValidateReceiptNo(receipt);

            if (request.OriginalReceiptId == 0 || request.OriginalReceiptId == null)
            {
                var message = await _FinanceUow.MessageRepo.GetMessageByNo(2, "Receipt No");
                throw new BusinessException(message, HttpStatusCode.BadRequest);
            }
        }
        protected async Task ValidateChangeReceiptDetail(ChangeReceiptDetail changeReceiptDetail)
        {
            var changeReceipt = await _FinanceUow.ChangeReceiptRepo.GetByIdAsync(changeReceiptDetail.ChangeReceiptId, true);
            if (changeReceipt == null) return;

            if (changeReceipt.ChangeReceiptStatusValue is FinanceConstants.ChangeReceipt.Status.Approved or FinanceConstants.ChangeReceipt.Status.Cancelled)
            {
                var message = await _FinanceUow.MessageRepo.GetMessageByNo(3600, "Receipt Detail"); // {0} details Cannot be Changed Once the Receipt has been Approved or Cancelled.
                throw new BusinessException(message, HttpStatusCode.BadRequest);
            }
        }

        protected async Task ValidateDepositBookIsReconciled(long? depositBookId)
        {
            var depositBook = await depositBookService.GetDepositBookByDepositBookId(depositBookId ?? 0);

            if (depositBook.StatusValue is not (FinanceConstants.DepositBook.DepositBookStatus.Open or FinanceConstants.DepositBook.DepositBookStatus.Closed))
            {
                var message = await _FinanceUow.MessageRepo.GetMessageByNo(3626); // Receipt cannot be Completed or Cancelled while the deposit book is under reconciliation.
                throw new BusinessException(message, HttpStatusCode.BadRequest);
            }
        }

        protected async Task ValidateReceiptIsChangeInProcess(ChangeReceipt changeReceipt)
        {
            var receipt = await _FinanceUow.ReceiptRepo.GetByIdAsync(changeReceipt.OriginalReceiptId);
            if (receipt?.ReceiptStatusValue == FinanceConstants.Receipt.Status.ChangeInProgress) return;

            var message = await _FinanceUow.MessageRepo.GetMessageByNo(3625); // Please ensure the Actual receipt is in 'Change In Process' status before attempting to approve the Change Receipt.
            throw new BusinessException(message, HttpStatusCode.BadRequest);
        }

        protected async Task ValidateMismatchAmounts(ChangeReceipt changeReceipt)
        {
            var remittanceAmounts = changeReceipt.ChangeRemittances?.Sum(x => x.RemittanceAmount) ?? 0;
            var detailAmounts = changeReceipt.ChangeReceiptDetails?.Sum(x => x.ReceiptAmount) ?? 0;

            if (detailAmounts == remittanceAmounts) return;

            var message = await _FinanceUow.MessageRepo.GetMessageByNo(3624); // Receipt cannot be completed as the total remittance amount does not match the total receipt amount.
            throw new BusinessException(message, HttpStatusCode.BadRequest);
        }

        protected async Task ValidateReceiptNotesMandatoryFields(ChangeReceiptNotes notes)
        {
            if (string.IsNullOrEmpty(notes.StatusValue))
            {
                var message = await _FinanceUow.MessageRepo.GetMessageByNo(2, "Notes Status");
                throw new BusinessException(message, HttpStatusCode.BadRequest);
            }

            if (string.IsNullOrEmpty(notes.Notes))
            {
                var message = await _FinanceUow.MessageRepo.GetMessageByNo(2, "Notes");
                throw new BusinessException(message, HttpStatusCode.BadRequest);
            }
        }

        protected async Task ValidateLoggedInUserAccessForStatusUpdate(ChangeReceipt changeReceipt, ChangeReceiptNotes notes)
        {
            if (!string.Equals(changeReceipt.ChangeReceiptStatusValue, notes.StatusValue, StringComparison.OrdinalIgnoreCase))
            {
                var entityUser = await _serviceCall.Admin.LoadUserInformationByUserLoginId(_UserProfile.CurrentUser);
                if (entityUser == null) return;

                if (!await _serviceCall.Admin.ValidateUserInConfiguredGroup(FinanceConstants.ChangeReceipt.Status.Id, notes.StatusValue,
                     FinanceConstants.ChangeReceipt.Status.HasAccess, entityUser.Id))
                {
                    var message = await _FinanceUow.MessageRepo.GetMessageByNo(FinanceConstants.MessageNo.No_1026);
                    throw new BusinessException(message, HttpStatusCode.BadRequest);// A logged-in user is not allowed to change the status as the user is not in a configured group.
                }
            }
        }

        protected async Task ValidateReUsageOfCreditMemo(ChangeReceiptDetail changeReceiptDetail)
        {
            if (changeReceiptDetail.ReceiptModeValue != FinanceConstants.ReceiptDetail.ReceiptMode.CreditMemo) return;

            var changeReceipt = await _FinanceUow.ChangeReceiptRepo.GetByIdAsync(changeReceiptDetail.ChangeReceiptId);
            if (changeReceipt == null || changeReceipt.Id == 0) return;

            foreach (var detail in changeReceipt.ChangeReceiptDetails.Where(x => x.Id != changeReceiptDetail.Id) ?? [])
            {
                if (detail.ReceiptModeValue is not FinanceConstants.ReceiptDetail.ReceiptMode.CreditMemo) continue;

                var message = await _FinanceUow.MessageRepo.GetMessageByNo(3621); // Credit Memo already used for this receipt.
                throw new BusinessException(message, HttpStatusCode.BadRequest);
            }
        }

        protected async Task ValidateReceiptMandatoryFields<T>(T receiptDto) where T : ICommonReceiptDto
        {
            if (string.IsNullOrEmpty(receiptDto.ReceiptCurrencyValue))
            {
                var message = await _FinanceUow.MessageRepo.GetMessageByNo(2, "Receipt Currency"); // Receipt Currency is mandatory.
                throw new BusinessException(message.Msg, HttpStatusCode.BadRequest);
            }
            if (string.IsNullOrEmpty(receiptDto.CustomerName))
            {
                throw new BusinessException("Customer Name is Mandatory", HttpStatusCode.BadRequest);
            }
            if (string.IsNullOrEmpty(receiptDto.CustomerNo))
            {
                throw new BusinessException("Customer No is Mandatory", HttpStatusCode.BadRequest);
            }
            if (receiptDto.CustomerId <= 0)
            {
                throw new BusinessException("Customer Id is Mandatory", HttpStatusCode.BadRequest);
            }
        }

        protected async Task ValidateReceiptInformations<T>(T receiptDto) where T : ICommonReceiptDto
        {

            if (receiptDto.CustomerId == 0 && receiptDto.CustomerId == null)
            {
                var message = await _FinanceUow.MessageRepo.GetMessageByNo(3612);
                throw new BusinessException(message.Msg, HttpStatusCode.BadRequest);
            }
        }

        protected async Task ValidateRemittanceMandatoryFields<T>(T dto) where T : ICommonRemittanceDto
        {
            if (dto.CustomerId == null || dto.CustomerId <= 0)
            {
                var message = await _FinanceUow.MessageRepo.GetMessageByNo(2, "Customer Id");
                throw new BusinessException(message.Msg, HttpStatusCode.BadRequest);
            }
            if (dto.CustomerName == null)
            {
                var message = await _FinanceUow.MessageRepo.GetMessageByNo(2, "Customer Name");
                throw new BusinessException(message.Msg, HttpStatusCode.BadRequest);
            }
            if (dto.CustomerNo == null)
            {
                var message = await _FinanceUow.MessageRepo.GetMessageByNo(2, "Customer No");
                throw new BusinessException(message.Msg, HttpStatusCode.BadRequest);
            }
            if (dto.RemittanceAmount == null || dto.RemittanceAmount == 0)
            {
                var message = await _FinanceUow.MessageRepo.GetMessageByNo(2, "Remittance Amount"); // Remittance Amount is Mandatory
                throw new BusinessException(message.Msg, HttpStatusCode.BadRequest);
            }
            else if (dto.ConversionAmount == null || dto.ConversionAmount == 0)
            {
                var message = await _FinanceUow.MessageRepo.GetMessageByNo(2, "Conversion Amount"); // Conversion Amount is Mandatory
                throw new BusinessException(message.Msg, HttpStatusCode.BadRequest);
            }
            else if (string.IsNullOrEmpty(dto.RemittanceCurrencyValue))
            {
                var message = await _FinanceUow.MessageRepo.GetMessageByNo(2, "Remittance Currency"); // Remittance Currency is Mandatory
                throw new BusinessException(message.Msg, HttpStatusCode.BadRequest);
            }
        }

        protected async Task ValidateReceiptDetailMandatoryFields<T>(T dto) where T : ICommonReceiptDetailDto
        {

            if (string.IsNullOrEmpty(dto.ReceiptModeValue))
            {
                var message = await _FinanceUow.MessageRepo.GetMessageByNo(2, "Receipt Mode"); // Receipt Mode is Mandatory.
                throw new BusinessException(message, HttpStatusCode.BadRequest);
            }

            if (dto.ReceiptModeValue == FinanceConstants.ReceiptDetail.ReceiptMode.CreditMemo)
            {
                if (string.IsNullOrEmpty(dto.TransactionNumber))
                {
                    var message = await _FinanceUow.MessageRepo.GetMessageByNo(2, "Transaction Number"); // Transaction Number is Mandatory.
                    throw new BusinessException(message, HttpStatusCode.BadRequest);
                }
            }

            if (dto.ReceiptModeValue == FinanceConstants.ReceiptDetail.ReceiptMode.Cheque)
            {
                if (string.IsNullOrEmpty(dto.ChequeNumber))
                {
                    var message = await _FinanceUow.MessageRepo.GetMessageByNo(2, "Transaction Number"); // Transaction Number is Mandatory.
                    throw new BusinessException(message, HttpStatusCode.BadRequest);
                }

                if (dto.ChequeDate == DateTime.MinValue || dto.ChequeDate == DateTime.MaxValue)
                {
                    var message = await _FinanceUow.MessageRepo.GetMessageByNo(2, "Cheque Date");
                    throw new BusinessException(message, HttpStatusCode.BadRequest);
                }

                if (string.IsNullOrEmpty(dto.BankBranchCode))
                {
                    var message = await _FinanceUow.MessageRepo.GetMessageByNo(2, "Bank Branch Code");
                    throw new BusinessException(message, HttpStatusCode.BadRequest);
                }

                if (string.IsNullOrEmpty(dto.BankName))
                {
                    var message = await _FinanceUow.MessageRepo.GetMessageByNo(2, "Bank Name");
                    throw new BusinessException(message, HttpStatusCode.BadRequest);
                }
            }
        }

    }
}
