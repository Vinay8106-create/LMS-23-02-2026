using AutoMapper;
using Finance.Interfaces;
using Galaxy.Domain.Models;
using Galaxy.Dto;
using LMS.Constants;
using LMS.Dto;
using LMS.S2SLogic;
using Microsoft.EntityFrameworkCore;

namespace Finance.Application
{
    public class RefundRequestService : IRefundRequestService
    {
        protected readonly IFinanceUow _FinanceUow;
        protected readonly BaseRequestProfile _UserProfile;
        protected readonly IMapper _mapper;
        protected readonly IS2SLogic _S2SLogic;
        protected readonly IServiceProvider _ServiceProvider;

        public RefundRequestService(IFinanceUow financeUow, BaseRequestProfile UserProfile, IMapper mapper, IS2SLogic S2SLogic, IServiceProvider serviceProvider)
        {
            _FinanceUow = financeUow;
            _UserProfile = UserProfile;
            _mapper = mapper;
            _S2SLogic = S2SLogic;
            _ServiceProvider = serviceProvider;
        }

        #region Initial Data
        public async Task<DDLData> GetRefundRequestInitialData()
        {
            Dictionary<int, string> keyValueMappings = new Dictionary<int, string>
            {
                { FinanceConstants.RefundRequest.RefundRequestStatus.Refund_Request_Status_Id, "DDLRefundRequestStatus" },
                { FinanceConstants.RefundRequest.RefundRequestType.Id, "DDLRefundRequestType" },
                { LmsCommonConstants.Currency.Id, "DDLRefundCurrency" }
            };
            DDLData dDLData = new DDLData();
            List<DDL> task = await _FinanceUow.ConfigValueRepo.LoadConfigDDLs(keyValueMappings);
            dDLData.data.AddRange(task);
            return dDLData;
        }
        #endregion

        #region Create Refund Request
        public async Task<RefundRequestDto> CreateRefundRequest()
        {
            return new RefundRequestDto
            {
                RequestedBy = _UserProfile.CurrentUser,
                RequestedUser = await GetUserFullNameByUserLoginId(_UserProfile.CurrentUser),
                RefundCurrencyValue = LmsCommonConstants.Currency.CurrencyValue,
                RefundCurrencyId = LmsCommonConstants.Currency.Id,
                //RequestedDate = DateTime.UtcNow,
                RefundRequestStatusValue = FinanceConstants.RefundRequest.RefundRequestStatus.Pending_Submission,
                RefundRequestStatusDescription = await _FinanceUow.ConfigValueRepo.Query(x => x.ConfigId == FinanceConstants.RefundRequest.RefundRequestStatus.Refund_Request_Status_Id && x.ConfigConstant == FinanceConstants.RefundRequest.RefundRequestStatus.Pending_Submission).Select(x => x.Description).FirstOrDefaultAsync()
            };
        }

        private async Task<string> GetUserFullNameByUserLoginId(string userLoginId)
        {
            var entityUser = await _FinanceUow.RefundRequestRepo.GetLoggedInUserInformation(userLoginId);
            string firstName = entityUser?.FirstName?.Trim();
            string middleName = entityUser?.MiddleName?.Trim();
            string lastName = entityUser?.LastName?.Trim();

            return string.Join(" ", new[] { firstName, middleName, lastName }
                .Where(name => !string.IsNullOrWhiteSpace(name)));
        }
        #endregion

        //#region Save Refund Request
        //public async Task<RefundRequestDto> SaveRefundRequest(RefundRequestDto refundRequestDto)
        //{
        //    try
        //    {
        //        if (refundRequestDto == null) return new RefundRequestDto();

        //        var refundRequest = _mapper.Map<RefundRequest>(refundRequestDto);

        //        // Apply Inwards/Outwards Member-Organization rules
        //        ApplyInwardsOutwardsMemberOrgRules(refundRequest);

        //        await CheckIfValidUserChangeTheStatus(refundRequest.RefundRequestStatusValue, refundRequest.Id);
        //        await RefundRequestMandatoryFieldValidation(refundRequest);

        //        DateTime preRequestDate = DateTime.MinValue;
        //        string preRequestCurrency = string.Empty;

        //        await _FinanceUow.BeginTransactionAsync();

        //        if (refundRequest.Id > 0)
        //        {
        //            var existingRequest = await _FinanceUow.RefundRequestRepo.Query(x => x.Id == refundRequest.Id)
        //                .FirstOrDefaultAsync();

        //            if (existingRequest != null)
        //            {
        //                preRequestDate = existingRequest.RequestedDate;
        //                preRequestCurrency = existingRequest.RefundCurrencyValue;
        //            }

        //            if (!string.IsNullOrEmpty(preRequestCurrency) &&
        //                (preRequestCurrency != refundRequest.RefundCurrencyValue ||
        //                 preRequestDate.Date != refundRequest.RequestedDate.Date))
        //            {
        //                await UpdateRefundRequestDetail(refundRequestDto);
        //            }

        //            refundRequest = await _FinanceUow.RefundRequestRepo.UpdateRefundRequest(refundRequestDto);
        //        }
        //        else
        //        {
        //            refundRequest = await _FinanceUow.RefundRequestRepo.InsertRefundRequest(refundRequest);

        //            await SaveRefundRequestDetails(refundRequest);
        //        }

        //        await _FinanceUow.SaveChangesAsync();
        //        await _FinanceUow.CommitTransactionAsync();

        //        if (refundRequestDto.Id == 0)
        //            await InitiateWorkflow(refundRequest);

        //        refundRequestDto = _mapper.Map<RefundRequestDto>(refundRequest);

        //        // Set Member or Organization Info
        //        //await PopulateMemberOrOrganization(refundRequestDto);

        //        refundRequestDto.RequestedUser = await GetUserFullNameByUserLoginId(refundRequestDto.RequestedBy ?? string.Empty);
        //        refundRequestDto.AssignedUser = _UserProfile.CurrentUser;

        //        return refundRequestDto;
        //    }
        //    catch (Exception ex)
        //    {
        //        await _FinanceUow.RollbackAsync();
        //        throw;
        //    }
        //}

        //private void ApplyInwardsOutwardsMemberOrgRules(RefundRequest refundRequest)
        //{
        //    // OUTWARDS = Member only
        //    if (refundRequest.RefundRequestTypeValue == FinanceConstants.RefundRequest.RefundRequestType.OutWards)
        //    {
        //        refundRequest.OrganizationId = 0;
        //        return;
        //    }

        //    // INWARDS = Either Member OR Organization (not both)
        //    if (refundRequest.CustomerId > 0)
        //    {
        //        refundRequest.OrganizationId = 0;  // Member selected
        //    }
        //    else if (refundRequest.OrganizationId > 0)
        //    {
        //        refundRequest.CustomerId = 0; // Organization selected
        //    }
        //    else
        //    {
        //        throw new BusinessException("Please select either Customer or Organization for Inwards Refund.");
        //    }
        //}

        //public async Task CheckIfValidUserChangeTheStatus(string StatusValue, long refundRequestId)
        //{
        //    if (StatusValue == FinanceConstants.RefundRequest.RefundRequestStatus.Pending_Submission)
        //    {
        //        var entityUser = await _FinanceUow.RefundRequestRepo.GetLoggedInUserInformation(_UserProfile.CurrentUser);
        //        if (!await _S2SLogic.Admin.ValidateUserInConfiguredGroup(FinanceConstants.RefundRequest.RefundRequestStatus.Refund_Request_Status_Id, StatusValue, FinanceConstants.Group, entityUser.Id))
        //            throw new BusinessException("Only finance officers are allowed to create or edit refund requests.", HttpStatusCode.BadRequest);
        //    }
        //    else if (StatusValue == FinanceConstants.RefundRequest.RefundRequestStatus.Pending_Verification)
        //    {
        //        var entityUser = await _FinanceUow.RefundRequestRepo.GetLoggedInUserInformation(_UserProfile.CurrentUser);
        //        if (!await _S2SLogic.Admin.ValidateUserInConfiguredGroup(FinanceConstants.RefundRequest.RefundRequestStatus.Refund_Request_Status_Id, StatusValue, FinanceConstants.Group, entityUser.Id))
        //            throw new BusinessException("Only finance team leads are allowed to edit or modify refund requests.", HttpStatusCode.BadRequest);
        //    }
        //    else if (StatusValue == FinanceConstants.RefundRequest.RefundRequestStatus.Pending_Approval)
        //    {
        //        var entityUser = await _FinanceUow.RefundRequestRepo.GetLoggedInUserInformation(_UserProfile.CurrentUser);
        //        if (!await _S2SLogic.Admin.ValidateUserInConfiguredGroup(FinanceConstants.RefundRequest.RefundRequestStatus.Refund_Request_Status_Id, StatusValue, FinanceConstants.Group, entityUser.Id))
        //            throw new BusinessException("Only finance managers are allowed to edit or modify refund requests.", HttpStatusCode.BadRequest);
        //    }
        //}

        //private async Task RefundRequestMandatoryFieldValidation(RefundRequest refundRequest)
        //{
        //    // Currency mandatory
        //    if (string.IsNullOrEmpty(refundRequest.RefundCurrencyValue))
        //        throw new BusinessException(await _FinanceUow.MessageRepo.GetMessageByNo(2, "Currency"), HttpStatusCode.BadRequest);

        //    // If INWARDS → No validation of invoices, no credit memo check
        //    if (refundRequest.RefundRequestTypeValue == FinanceConstants.RefundRequest.RefundRequestType.InWards)
        //    {
        //        if (refundRequest.TotalRefundAmount <= 0)
        //            throw new BusinessException("Total Refund Amount is required for inwards refund request.", HttpStatusCode.BadRequest);
        //        // Member mandatory
        //        if (!(refundRequest.CustomerId == 0 || refundRequest.OrganizationId == 0))
        //            throw new BusinessException(await _FinanceUow.MessageRepo.GetMessageByNo(2, "Please add Customer or organizatio."), HttpStatusCode.BadRequest);

        //        return; // ⛔ Skip further validations (invoice check, credit memo check, duplicate check)
        //    }

        //    // ===== OUTWARDS CASE ONLY =====

        //    // blocked statuses  
        //    var invalidStatuses = new[] {
        //        FinanceConstants.RefundRequest.RefundRequestStatus.Approved,
        //        FinanceConstants.RefundRequest.RefundRequestStatus.Payment_In_Progress,
        //        FinanceConstants.RefundRequest.RefundRequestStatus.Payment_Completed
        //    };

        //    if (invalidStatuses.Contains(refundRequest.RefundRequestStatusValue))
        //        throw new BusinessException(
        //            $"You can't edit the refund request in {_FinanceUow.ConfigValueRepo.Query(x =>
        //                x.ConfigId == refundRequest.RefundRequestStatusId &&
        //                x.ConfigConstant == refundRequest.RefundRequestStatusValue)
        //            .Select(c => c.Description).FirstOrDefault()} status.",
        //            HttpStatusCode.BadRequest);

        //    invalidStatuses = new[]
        //    {
        //        FinanceConstants.RefundRequest.RefundRequestStatus.Cancelled,
        //        FinanceConstants.RefundRequest.RefundRequestStatus.Payment_Completed,
        //        FinanceConstants.RefundRequest.RefundRequestStatus.Approved
        //    };

        //    // Check if member already has an open request
        //    var existsCustomerRefundRequest = await _FinanceUow.RefundRequestRepo
        //        .Query(x => x.CustomerId == refundRequest.CustomerId &&
        //               !invalidStatuses.Contains(x.RefundRequestStatusValue) &&
        //               x.Id != refundRequest.Id)
        //        .Include(x => x.refundRequestStatus)
        //        .FirstOrDefaultAsync();

        //    if (existsCustomerRefundRequest != null)
        //        throw new BusinessException(
        //            $"A refund request has already been raised against the Customer in {existsCustomerRefundRequest.refundRequestStatus.Description}",
        //            HttpStatusCode.BadRequest);
        //}

        //public async Task UpdateRefundRequestDetail(RefundRequestDto refundRequest)
        //{
        //    var refundRequestDetails = await _FinanceUow.RefundRequestDetailRepo.Query(x => x.RefundRequestId == refundRequest.Id).ToListAsync();
        //    var ConverRate = await _FinanceUow.ConfigMetaDataRepo.GetConfigMetadataValueByIdAndConstantAndMetadataName(FinanceConstants.RefundRequest.ConverionRate.Id,
        //      FinanceConstants.RefundRequest.ConverionRate.Conver_Rate_value,
        //      FinanceConstants.RefundRequest.ConverionRate.Conver_Rate_Meta_data);
        //    foreach (var item in refundRequestDetails)
        //    {
        //        item.AvailableAmount = await _FinanceUow.RefundRequestDetailRepo.GetCrediMemoAvailableAmount(item.CreditMemoId ?? 0);
        //        //item.RefundAmount = item.AvailableAmount;
        //        item.ConversionRate = Convert.ToDecimal(ConverRate);
        //        item.ConversionAmount = item.RefundAmount * item.ConversionRate;
        //        await _FinanceUow.RefundRequestDetailRepo.UpdateRefundRequestDetail(_mapper.Map<RefundRequestDetailDto>(item));
        //        await _FinanceUow.SaveChangesAsync();
        //    }
        //    refundRequest.TotalRefundAmount = await _FinanceUow.RefundRequestDetailRepo.Query(x => x.RefundRequestId == refundRequest.Id).SumAsync(x => x.ConversionAmount);
        //}

        //private async Task SaveRefundRequestDetails(RefundRequest refundRequest)
        //{
        //    // ========= INWARDS =========
        //    if (refundRequest.RefundRequestTypeValue == FinanceConstants.RefundRequest.RefundRequestType.InWards)
        //    {
        //        // Mandatory validation
        //        if (refundRequest.TotalRefundAmount <= 0)
        //            throw new BusinessException("Total Refund Amount is required for inwards refund request.",
        //                HttpStatusCode.BadRequest);

        //        // Ensure collection exists
        //        if (refundRequest.refundRequestDetails == null)
        //            refundRequest.refundRequestDetails = new Collection<RefundRequestDetail>();

        //        // Create simple refund detail entry
        //        var detail = new RefundRequestDetail
        //        {
        //            RefundRequestId = refundRequest.Id,
        //            CreditMemoId = null,  // No credit memo
        //            CreditMemoAmount = null,
        //            CurrencyId = LmsCommonConstants.Currency.Id,
        //            CurrencyValue = refundRequest.RefundCurrencyValue,
        //            AvailableAmount = null,
        //            RefundAmount = refundRequest.TotalRefundAmount,
        //            ConversionRate = 1, // Same currency → no conversion
        //            ConversionAmount = refundRequest.TotalRefundAmount,
        //            IsInwadsOrOutWards = true // TRUE = Inwards
        //        };

        //        refundRequest.refundRequestDetails.Add(detail);

        //        return; // DONE
        //    }

        //    // ========= OUTWARDS BELOW =========
        //    var creditMemoDetails = await _FinanceUow.CreditMemoRepo.Query(x =>
        //        x.CustomerId == refundRequest.CustomerId &&
        //        (x.CreditMemoStatusValue == FinanceConstants.CreditMemoConstant.Status.Approved ||
        //         x.CreditMemoStatusValue == FinanceConstants.CreditMemoConstant.Status.PartiallyPaid)
        //    ).ToListAsync();

        //    if (creditMemoDetails.Count == 0)
        //        throw new BusinessException("No approved credit memos found for the selected Customer.",
        //            HttpStatusCode.BadRequest);

        //    if (refundRequest.refundRequestDetails == null)
        //        refundRequest.refundRequestDetails = new Collection<RefundRequestDetail>();


        //    foreach (var creditMemo in creditMemoDetails)
        //    {
        //        var availableAmount = await _FinanceUow.RefundRequestDetailRepo.GetCrediMemoAvailableAmount(creditMemo.Id);

        //        if (availableAmount <= 0) continue;

        //        var conversionRate = await _FinanceUow.ConfigMetaDataRepo.GetConfigMetadataValueByIdAndConstantAndMetadataName(
        //            FinanceConstants.RefundRequest.ConverionRate.Id,
        //            FinanceConstants.RefundRequest.ConverionRate.Conver_Rate_value,
        //            FinanceConstants.RefundRequest.ConverionRate.Conver_Rate_Meta_data);

        //        var detail = new RefundRequestDetail
        //        {
        //            CreditMemoId = creditMemo.Id,
        //            CreditMemoAmount = creditMemo.CreditMemoAmount,
        //            CurrencyId = creditMemo.CurrencyId,
        //            CurrencyValue = creditMemo.CurrencyValue,
        //            AvailableAmount = availableAmount,
        //            RefundAmount = availableAmount,
        //            ConversionRate = Convert.ToDecimal(conversionRate),
        //            ConversionAmount = availableAmount * Convert.ToDecimal(conversionRate),
        //            IsInwadsOrOutWards = false // FALSE = Outwards
        //        };

        //        refundRequest.refundRequestDetails.Add(detail);
        //    }

        //    if (!refundRequest.refundRequestDetails.Any())
        //        throw new BusinessException("No credit memo is available for this Member.",
        //            HttpStatusCode.BadRequest);

        //    refundRequest.TotalRefundAmount = refundRequest.refundRequestDetails.Sum(x => x.ConversionAmount);
        //}

        //private async Task InitiateWorkflow(RefundRequest refundRequest)
        //{
        //    try
        //    {
        //        var workflowParams = new WorkflowParams
        //        {
        //            ProcessTypeId = WorkflowConstants.ProcessType.Id,
        //            ProcessTypeValue = LmsCommonConstants.WorkFlow.RefundRequest,
        //            ProcessRefId = refundRequest.Id,
        //            SourceRefNo = refundRequest.RefundRequestRefNo,
        //            AssignToInitiator = true,
        //            AssignByWorkLoad = true,
        //            //BranchValue = refundRequest.BranchValue
        //        };

        //        Workflows? workflow = await _ServiceProvider.GetRequiredService<IWorkFlowWrapper>().InitiateWorkflow(workflowParams);

        //        if (workflow == null) return;

        //        var latestStep = workflow.WorkflowElementSteps.OrderByDescending(x => x.Id).FirstOrDefault();

        //        if (latestStep == null) return;

        //        bool isSaved = false;

        //        var latestOfficerHistory = latestStep.WorkflowElementStepAssignedHistories?.OrderByDescending(x => x.Id).FirstOrDefault();

        //        if (latestOfficerHistory != null)
        //        {
        //            await _FinanceUow.RefundRequestAssignedOfficerHistoryRepo
        //                .AddAsync(new RefundRequestAssignedOfficerHistory(latestOfficerHistory, _UserProfile.CurrentUser, refundRequest.Id, refundRequest.RefundRequestStatusValue, string.Empty));
        //            isSaved = true;
        //        }

        //        var latestEmailHistory = latestStep.WorkflowElementStepEmailHistories?.OrderByDescending(x => x.Id).FirstOrDefault();

        //        if (latestEmailHistory != null)
        //        {
        //            await _FinanceUow.RefundRequestEmailHistoryRepo
        //                .AddAsync(new RefundRequestEmailHistory(latestEmailHistory, _UserProfile.CurrentUser, refundRequest.Id));
        //            isSaved = true;
        //        }

        //        if (isSaved)
        //            await _FinanceUow.SaveChangesAsync();
        //    }
        //    catch (Exception ex)
        //    {
        //        throw ex;
        //    }
        //}

        ////private async Task PopulateCustomerOrOrganization(RefundRequestDto dto)
        ////{
        ////    if (dto.CustomerId > 0)
        ////    {
        ////        var Customer = await _S2SLogic.Customer.GetCustomerInfoByCustomerId(dto.CustomerId);
        ////        dto.CustomerRefNo = Customer.CustomerNo;
        ////        dto.CustomerName = Customer.CustomerName;
        ////    }
        ////    else if (dto.OrganizationId > 0)
        ////    {
        ////        var org = await _S2SLogic.Organization.GetOrganizationInfoByOrgId(dto.OrganizationId);
        ////        dto.OrganizationName = org.OrgName;
        ////        dto.OrganizationNo = org.OrgRefNo;
        ////    }
        ////}
        //#endregion
    }
}
