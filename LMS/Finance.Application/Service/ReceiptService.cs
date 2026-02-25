using AutoMapper;
using Finance.Domain;
using Finance.Interfaces;
using Galaxy.Domain.Exceptions;
using Galaxy.Domain.Models;
using Galaxy.Dto;
using Galaxy.Utility;
using ITGAcc.Integration.Application;
using ITGAdmin.Constant.Constants;
using LMS.Constants;
using LMS.Dto;
using LMS.S2SLogic;
using LMS.Utility;
using LoanMasterModule.Application;
using Master.Application;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System.Net;

namespace Finance.Application
{
    public class ReceiptService : ReceiptValidator, IReceiptService
    {
        protected readonly IS2SLogic _S2SLogic;
        protected readonly IAccBaseCompanyService _accBaseCompanyService;
        private readonly IReceiptHelper _receiptHelper;
        private readonly ILoanApplicationUow _loanApplicationUow;
        private readonly IMasterUow _masterUow;
        private readonly IAddressService _addressService;
        private readonly FinanceTemplateService _financeTemplateService;
        protected readonly IAllocationService _allocationJobService;
        protected readonly ICreditMemoCommandService _creditMemoApplicationService;

        public ReceiptService(IMapper mapper, IRefNoWrapper refNoWrapper, IFinanceUow FinanceUow,
            BaseRequestProfile UserProfile, IS2SLogic S2SLogic, IServiceProvider serviceProvider,
            IAccBaseCompanyService accBaseCompanyService, IReceiptHelper receiptHelper,
            ILoanApplicationUow LoanApplicationUow, IMasterUow masterUow, IAddressService addressService,
            FinanceTemplateService financeTemplateService, IAllocationService allocationJobService, ICreditMemoCommandService creditMemoApplicationService)
         : base(mapper, FinanceUow, S2SLogic, UserProfile, serviceProvider, refNoWrapper, creditMemoApplicationService)
        {
            _S2SLogic = S2SLogic;
            _accBaseCompanyService = accBaseCompanyService;
            _receiptHelper = receiptHelper;
            _loanApplicationUow = LoanApplicationUow;
            _masterUow = masterUow;
            _addressService = addressService;
            _financeTemplateService = financeTemplateService;
            _allocationJobService = allocationJobService;
            _creditMemoApplicationService = creditMemoApplicationService;
        }
        private ICustomerService customerService => _serviceProvider.GetRequiredService<ICustomerService>();
        //protected ICreditMemoService CreditMemoService => _serviceProvider.GetRequiredService<ICreditMemoService>();

        #region Receipt
        public virtual async Task<DDLData> GetSearchReceiptInitialDataAsync()
        {
            Dictionary<int, string> keyValuePairs = new Dictionary<int, string>
            {
                { FinanceConstants.Receipt.Status.Id, "DDLReceiptStatus" }
            };

            var ddlList = await _FinanceUow.ConfigValueRepo.LoadConfigDDLs(keyValuePairs);

            return new DDLData { data = ddlList };
        }

        public async Task<ReceiptDto> CreateReceiptAsync(long cashCounterId, long depositBookId, long cashierId)
        {
            var depositBook = await depositBookService.GetDepositBookByDepositBookId(depositBookId);

            if (depositBook?.StatusValue != FinanceConstants.DepositBook.DepositBookStatus.Open)
            {
                var errorMsg = await _FinanceUow.MessageRepo.GetMessageByNo(3577); // No Deposit book has been found in Opened Status.
                throw new BusinessException(errorMsg.Msg, HttpStatusCode.BadRequest);
            }

            await ValidateReceiptCreateStatus(depositBook);

            var assignedCashier = await GetValidAssignedCashier(cashierId);
            if (assignedCashier == null) return new ReceiptDto();

            if (assignedCashier.AssignedTo != _UserProfile.CurrentUser)
            {
                var message = await _FinanceUow.MessageRepo.GetMessageByNo(3581, depositBook.DepositBookNo); // Only Assigned Cashier can allowed to create the receipt for this Deposit Book {0}.
                throw new BusinessException(message.Msg, HttpStatusCode.BadRequest);
            }

            var cashCounter = await GetValidCashCounter(cashCounterId);
            if (cashCounter == null) return new ReceiptDto();

            await ValidateDepositBookHistory(depositBook.Id);

            var assignedToUser = await _FinanceUow.ReceiptRepo.GetUserByUserLoginId(assignedCashier.AssignedTo);

            long companyId = ApplicationWrapper.GetCompanyInfoFromToken(_UserProfile.Token).CompanyId;
            var company = await _accBaseCompanyService.GetAccCompanyDetailsByCompanyId(companyId);

            return new ReceiptDto
            {
                CashierLoginId = assignedCashier.AssignedTo,
                CashCounterRefNo = cashCounter.CashCounterRefNo,
                CashCounterId = cashCounter.Id,
                CashCounterDepositBookId = depositBook.Id,
                CashierId = depositBook.CashCounterAssignedCashierId,
                ReceiptDate = DateOnly.FromDateTime(DateTime.UtcNow),
                ReceiptStatusDescription = await _FinanceUow.ConfigValueRepo.LoadConfigDescription(FinanceConstants.Receipt.Status.Id, FinanceConstants.Receipt.Status.Created) ?? string.Empty,
                DepositBookNo = depositBook?.DepositBookNo ?? string.Empty,
                CashierFullName = assignedCashier.AssignedToFullName ?? string.Empty,
                ReceivedBranchDescription = depositBook?.BranchName,
                ReceiptCurrencyValue = company.CurrencyValue,
                ReceiptCurrencyDescription = company.CurrencyValueName,
                ScreenAccess = await ValidateScreenAccess(new Receipt())
            };
        }

        public virtual async Task<ReceiptScreenAccess> ValidateScreenAccess(Receipt receipt)
        {
            if (receipt == null || receipt.Id == 0) return new ReceiptScreenAccess { CanEdit = true };

            var response = new ReceiptScreenAccess();
            var isSameUser = await _FinanceUow.ReceiptRepo.ValidateLoginUser(receipt) == _UserProfile.CurrentUser;

            if (isSameUser)
            {
                switch (receipt.ReceiptStatusValue)
                {
                    case FinanceConstants.Receipt.Status.Completed:
                        response = new ReceiptScreenAccess { CanCancel = true, CanCreate = true }; break;
                    case FinanceConstants.Receipt.Status.Cancelled:
                        response.CanCreate = true; break;
                    case FinanceConstants.Receipt.Status.Created:
                        response = new ReceiptScreenAccess { CanComplete = true, CanCancel = true, CanEdit = true }; break;
                }
            }
            else
            {
                if (receipt.ReceiptStatusValue == FinanceConstants.Receipt.Status.Cancelled) return response;

                if (receipt.ReceiptStatusValue == FinanceConstants.Receipt.Status.Completed)
                {
                    bool isHigherOfficer = await _FinanceUow.RemittanceRepo
                        .ValidateHigherOfficer(FinanceConstants.Receipt.HasAccess.HasReceiptCancelAccess);

                    if (isHigherOfficer)
                    {
                        response.CanCancel = true;
                        return response;
                    }
                }
            }
            return response ?? new ReceiptScreenAccess();
        }

        public virtual async Task<ReceiptDto> SaveReceiptAsync(ReceiptDto request)
        {
            try
            {
                ArgumentNullException.ThrowIfNull(request);

                await ValidateCurrencyChanged(request);
                await ValidateReceiptReceivedDate(request);

                var receipt = _mapper.Map<Receipt>(request);
                if (receipt == null) return request;

                await GetValidDepositBook();

                await ValidateReceiptMandatoryFields(request);
                await ValidateCompleteStatus(receipt);
                await ValidateReceiptInformations(request);

                receipt = receipt.Id > 0
                    ? await _FinanceUow.ReceiptRepo.UpdateAsync(request)
                    : await _FinanceUow.ReceiptRepo.InsertAsync(receipt);

                if (receipt.Id > 0)
                    receipt.AddUpdateInfo(await _FinanceUow.SaveChangesAsync());
                else
                    receipt.AddInsertInfo(await _FinanceUow.SaveChangesAsync());

                var response = _mapper.Map<ReceiptDto>(receipt);
                response.ScreenAccess = await ValidateScreenAccess(receipt);

                await _receiptHelper.GetAdditionalInformationsAsync(response);

                return response;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex.Message);
                throw;
            }
        }

        #region GetReceiptById
        public virtual async Task<ReceiptDto> GetReceiptByIdAsync(long Id)
        {
            if (Id == 0 || await GetReceiptAsync(Id) is not { Id: > 0 } receipt)
            {
                var message = await _FinanceUow.MessageRepo.GetMessageByNo(70);
                throw new BusinessException(message, HttpStatusCode.BadRequest);
            }

            receipt.infoMessge = await _FinanceUow.MessageRepo.GetMessageByNo(71);

            var response = _mapper.Map<ReceiptDto>(receipt);
            response.ScreenAccess = await ValidateScreenAccess(receipt);

            await _receiptHelper.GetAdditionalInformationsAsync(response);

            return response;
        }
        #endregion


        public async Task<Receipt> GetReceiptAsync(long Id) => await _FinanceUow.ReceiptRepo.GetByIdAsync(Id, true) ?? new Receipt();


        #region GetReceiptDetailInitialDataAsync

        public virtual async Task<DDLData> GetReceiptDetailInitialDataAsync()
        {
            Dictionary<int, string> keyValuePairs = new Dictionary<int, string>
            {
                { FinanceConstants.Receipt.Status.Id, "DDLReceiptStatus" },
                { FinanceConstants.ReceiptDetail.ReceiptMode.Id, "DDLReceiptMode" },
                { FinanceConstants.ReceiptDetail.CardType.Id, "DDLCardType" },
                { CommonConstants.Location.Id, "DDLLocation" },
            };

            var configvaluesDDL = await _FinanceUow.ConfigValueRepo.LoadConfigDDLs(keyValuePairs);
            return new DDLData { data = configvaluesDDL };
        }

        #endregion

        #region GetReceiptDetailsById
        public virtual async Task<ReceiptDetails> GetReceiptDetailsByReceiptIdAsync(long Id)
        {
            var details = await _FinanceUow.ReceiptDetailRepo.GetReceiptDetailsByReceiptIdAsync(Id);
            bool hasData = details.Items?.Any() ?? false;

            var message = await _FinanceUow.MessageRepo.GetMessageByNo((hasData ? 3565 : 3627), "Receipt Details");
            details.Msg.InfoMessage = _mapper.Map<uMessageDto>(message);

            return details;
        }
        #endregion

        #endregion


        #region LoadLoanApplicationByCustomerId
        public async Task<LoanApplicationSectionDto> LoadLoanApplicationByCustomerId(long CustomerId)
        {
            if (CustomerId <= 0) throw new BusinessException("ID should not be empty");
            var Customer = await _masterUow.CustomerRepo.GetCustomerById(CustomerId);
            if (Customer == null) throw new BusinessException("No customer found for the given ID");

            var loanApplicant = await _loanApplicationUow.LoanApplicantRepo.Query(x => x.CustomerRefNo == Customer.CustomerRefNo).ToListAsync();
            if (loanApplicant == null) throw new BusinessException("No loan application found for the given customer");

            var loanApplicationIds = loanApplicant.Select(x => x.LoanApplicationId).Distinct().ToList();

            var loanApplication = await _loanApplicationUow.LoanApplicationRepo.GetAllLoanApplicationByApplicationId(loanApplicationIds);

            return loanApplication;
        }
        #endregion

        public async Task<ByteResponse> ViewReceiptAsync(long receiptId, string clientTimeZone)
        {
            ArgumentNullException.ThrowIfNull(nameof(receiptId));

            var request = new ViewReceiptDto();

            var response = new ByteResponse();

            request.Receipt = await GetReceiptByIdAsync(receiptId);
            if (request.Receipt == null) return response;

            request.Receipt.ClientTimeZone = clientTimeZone;

            await GetAddressInformation(request);

            request.Remittances = await GetRemittancesByIdAsync(receiptId);
            if (request.Remittances == null || request.Remittances.Items == null || request.Remittances.Items.Count == 0) return response;

            request.ReceiptDetails = await GetReceiptDetailsByIdAsync(receiptId);
            if (request.ReceiptDetails == null || request.ReceiptDetails.Items == null || request.ReceiptDetails.Items.Count == 0) return response;

            response.ByteData = await _financeTemplateService.GetViewReceiptByteDataAsync(request);

            return response;
        }

        private async Task GetAddressInformation(ViewReceiptDto request)
        {
            if (request.Receipt == null || request.Receipt.Id <= 0) return;


            else if (request.Receipt.CustomerId > 0)
            {
                var customer = await customerService.GetCustomerByIdAsync(request.Receipt.CustomerId);

                if (customer is not null && customer.PermanentAddressId != null && customer.PermanentAddressId > 0)
                {
                    var address = await _addressService.GetAddress(customer.PermanentAddressId.Value);

                    request.Address = _mapper.Map<AddressDto>(address);
                }
            }
        }

        public virtual async Task<ReceiptDetails> GetReceiptDetailsByIdAsync(long Id)
        {
            var details = await _FinanceUow.ReceiptDetailRepo.GetReceiptDetailsByReceiptIdAsync(Id);
            bool hasData = details.Items?.Any() ?? false;

            var message = await _FinanceUow.MessageRepo.GetMessageByNo((hasData ? 1030 : 1031), "Receipt Details");
            details.Msg.InfoMessage = _mapper.Map<uMessageDto>(message);

            return details;
        }

        #region Remittance
        public virtual async Task<DDLData> GetRemittanceInitialDataAsync()
        {
            Dictionary<int, string> keyValuePairs = new Dictionary<int, string>
            {
                { FinanceConstants.Remittance.RemittanceStatus.Id, "DDLRemittanceStatus" },
                { FinanceConstants.Remittance.RemittanceCode.Id, "DDLRemittanceCode" },
                { FinanceConstants.Remittance.RemittanceAllocation.Id, "DDLRemittanceAllocation" },

            };
            var configvaluesDDL = await _FinanceUow.ConfigValueRepo.LoadConfigDDLs(keyValuePairs);

            return new DDLData { data = configvaluesDDL };
        }

        public async Task<RemittanceAllocations> GetRemittanceAllocationsAsync(long receiptId) => await _FinanceUow.RemittanceRepo.GetRemittanceAllocationsAsync(receiptId);

        public virtual async Task<RemittanceDto> CreateRemittanceAsync(long receiptId)
        {
            var response = new RemittanceDto();
            var receipt = await GetReceiptAsync(receiptId);
            response.CanEditRemittance = true;
            response.CustomerId = receipt.CustomerId;
            response.CustomerNo = receipt.CustomerNo;
            response.CustomerName = receipt.CustomerName;
            response.RemittanceCurrencyValue = receipt.ReceiptCurrencyValue;
            response.RemittanceCurrencyDescription = receipt.ReceiptCurrency != null ? receipt.ReceiptCurrency.Description : string.Empty;

            response.AllocationStatusValue = FinanceConstants.Remittance.RemittanceAllocation.UnAllocated;
            response.Msg = new AppMessage
            {
                InfoMessage = new uMessageDto
                {
                    Msg = string.Empty,
                }
            };
            return response;
        }

        public virtual async Task<RemittanceDto> SaveRemittanceAsync(RemittanceDto request)
        {
            ArgumentNullException.ThrowIfNull(request);

            try
            {
                var remittance = _mapper.Map<Remittance>(request);
                if (remittance == null) return request;

                await ValidateRemittanceMandatoryFields(request);
                //await ValidateReUsageOfInvoice(remittance);

                var receipt = await _FinanceUow.ReceiptRepo.GetByIdAsync(remittance.ReceiptId);
                await ValidateReceiptAndRemittanceCurrency(remittance, receipt);
                remittance.RemittanceCurrencyValue = receipt.ReceiptCurrencyValue;

                // 🔹 Generate RemittanceRefNo ONLY for NEW record
                if (remittance.Id == 0)
                {
                    var maxSeq = await _FinanceUow.RemittanceRepo.GetMaxRemittanceSequenceAsync(remittance.ReceiptId);

                    var nextSeq = maxSeq + 1;

                    remittance.RemittanceRefNo =
                        $"{receipt.ReceiptRefNo}-RM{nextSeq}";
                }

                // 🔹 Save
                remittance = remittance.Id > 0
                    ? await _FinanceUow.RemittanceRepo.UpdateAsync(request)
                    : await _FinanceUow.RemittanceRepo.InsertAsync(remittance);

                // 🔹 Defaults
                remittance.AllocationStatusValue ??= FinanceConstants.Remittance.RemittanceAllocation.UnAllocated;
                remittance.RemittanceStatusValue ??= FinanceConstants.Remittance.RemittanceStatus.Created;

                // 🔹 Audit info
                if (remittance.Id > 0)
                    remittance.AddUpdateInfo(await _FinanceUow.SaveChangesAsync());
                else
                    remittance.AddInsertInfo(await _FinanceUow.SaveChangesAsync());

                var response = _mapper.Map<RemittanceDto>(remittance);

                response.CanEditRemittance = request.CanEditRemittance;
                response.ReceiptCurrenyValue ??= request.ReceiptCurrenyValue;
                response.ReceiptCurrenyDescription ??= await _FinanceUow.ConfigValueRepo.LoadConfigDescription(LmsCommonConstants.Currency.Id, response.ReceiptCurrenyValue);

                return await _receiptHelper.PopulateSourceInformationAsync(response);
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex.Message);
                throw;
            }
        }

        public virtual async Task<Remittances> GetRemittancesByIdAsync(long Id)
        {
            try
            {
                var remittances = await _FinanceUow.RemittanceRepo.GetRemittancesByReceiptIdAsync(Id);
                bool hasData = remittances.Items?.Any() ?? false;

                var message = await _FinanceUow.MessageRepo.GetMessageByNo((hasData ? 3565 : 3627), "Remittances");
                remittances.Msg.InfoMessage = _mapper.Map<uMessageDto>(message);

                return remittances;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        #endregion

        public virtual async Task<List<(long, decimal)>> GetRemittancesAvailableAmountsAsync(List<long> remittanceIds)
        {
            var availableAmounts = new List<(long, decimal)>();

            foreach (var remittanceId in remittanceIds)
            {
                var remittance = await _FinanceUow.RemittanceRepo
                    .Query(x => x.Id == remittanceId)
                    .AsNoTracking()
                    .FirstOrDefaultAsync();

                if (remittance == null || remittance.RemittanceAmount == 0) continue;

                var allocationAmount = await _allocationJobService.GetTotalAllocatedAmountForRemittanceAsync(remittanceId);
                var balanceAmount = remittance.RemittanceAmount - allocationAmount;
                if (balanceAmount == 0) continue;

                availableAmounts.Add((remittanceId, balanceAmount ?? 0));
            }

            return availableAmounts;
        }
    }
}
