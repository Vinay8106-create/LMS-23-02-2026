using AutoMapper;
using Finance.Domain;
using Finance.Interfaces;
using Galaxy.Domain.Exceptions;
using Galaxy.Domain.Models;
using Galaxy.Dto;
using Galaxy.Workflow.Constants;
using Galaxy.Workflow.Runtime.Domain.Models;
using ITGAdmin.Constant.Constants;
using LMS.Constants;
using LMS.Dto;
using LMS.S2SLogic;
using LMS.Utility;
using Master.Application;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System.Collections.ObjectModel;
using System.Net;

namespace Finance.Application
{
    public class CreditMemoService : ICreditMemoService
    {
        private readonly IFinanceUow _FinanceUow;
        protected readonly IS2SLogic _S2SLogic;
        protected readonly IMapper _mapper;
        protected readonly IServiceProvider _serviceProvider;
        protected readonly BaseRequestProfile _UserProfile;
        protected readonly ILedgerWrapper _ledgerWrapper;
        protected readonly IAllocationService _allocationJobService;
        protected readonly IReceiptService _ReceiptService;

        public CreditMemoService(IFinanceUow FinanceUow, IS2SLogic s2SLogic, IMapper mapper, IServiceProvider serviceProvider, BaseRequestProfile userProfile, ILedgerWrapper ledgerWrapper, IAllocationService allocationJobService, IReceiptService receiptService)
        {
            _FinanceUow = FinanceUow;
            _S2SLogic = s2SLogic;
            _mapper = mapper;
            _serviceProvider = serviceProvider;
            _UserProfile = userProfile;
            _ledgerWrapper = ledgerWrapper;
            _allocationJobService = allocationJobService;
            _ReceiptService = receiptService;
        }

        private ICustomerService customerService => _serviceProvider.GetRequiredService<ICustomerService>();

        #region DownloadCreditMemoResultsAsExcel
        public virtual async Task<ByteResponse> DownloadCreditMemoResultsAsExcel(CreditMemoSearchDto creditMemoSearch)
        {
            var result = await _FinanceUow.CreditMemoSearchRepo.SearchAsync(creditMemoSearch);

            if (result?.Items == null || result.Items.Count == 0)
            {
                return await CreateErrorResponse(0);
            }

            var columnMappings = new Dictionary<string, string>();

            columnMappings = new Dictionary<string, string>
                    {
                        {"CREDITMEMOREFNO","Credit Memo Ref No"},
                        {"MEMBERNAME","Member Name" },
                        {"REMITTANCEID","Remittance No" },
                        {"CREDITMEMODATE","Credit Memo Date" },
                        {"CURRENCYDESCRIPTION","Currency"},
                        {"CREDITMEMOAMOUNT","Credit Memo Amount" },
                        {"AVAILABLEAMOUNT","Available Amount"},
                        {"STATUSDESCRIPTION","Status" },

                    };

            var dataTable = FileWrapper.ConvertListObjectToDataTable(result.Items);
            var basePath = await _FinanceUow.ConfigMetaDataRepo.GetConfigMetadataValueByIdAndConstantAndMetadataName(1, string.Empty, string.Empty) ?? string.Empty;

            var excelRequest = new ExcelExportRequest
            {
                ScreenName = "Credit Memo",
                FolderPath = "Credit Memo",
                BasePath = basePath,
                ColumnMappings = columnMappings,
                Data = dataTable
            };

            var response = FileWrapper.GenerateExcelFile(excelRequest);

            return response.GeneratedFile?.Length > 0
                ? new ByteResponse
                {
                    ByteData = response.GeneratedFile,
                    ContentType = FileWrapper.file_type_excel,
                    FileName = response.FileName
                }
                : await CreateErrorResponse(0);
        }

        private async Task<ByteResponse> CreateErrorResponse(int messageNo)
        {
            var errorMessage = _mapper.Map<uMessageDto>(await _FinanceUow.MessageRepo.GetMessageByNo(messageNo));
            return new ByteResponse { Msg = new AppMessage { ErrorMessage = new List<uMessageDto> { errorMessage } } };
        }

        #endregion


        #region GetCreditMemoSearchInitialData
        public async Task<DDLData> GetCreditMemoSearchInitialData()
        {
            DDLData ddlData = new DDLData();
            Dictionary<int, string> _keyValueMappings = new Dictionary<int, string>
                        {
                            { FinanceConstants.CreditMemoConstant.Status.Id,"StatusDDL"}
                        };
            try
            {
                ddlData.data.AddRange(await _FinanceUow.ConfigValueRepo.LoadConfigDDLs(_keyValueMappings));
            }
            catch (Exception ex)
            {
                throw ex;
            }

            DDL dDL = new DDL
            {
                Key = "CurrencyDDL",
                Value = await _S2SLogic.Admin.GetCurrencyDDL() ?? new List<DDLClass>()
            };

            ddlData.data.Add(dDL);

            return ddlData;
        }
        #endregion

        #region CreateCreditMemoSearch
        public virtual async Task<CreditMemoSearchDto> CreateCreditMemoSearch()
        {
            return new CreditMemoSearchDto();
        }
        #endregion

        #region SearchCreditMemo
        public virtual async Task<SearchResult<CreditMemoSearchResultsDto>> SearchCreditMemosAsync(CreditMemoSearchDto request)
        {
            ArgumentNullException.ThrowIfNull(request);

            request.OrderByColumnName ??= nameof(CreditMemoSearchResultsDto.Id);

            var result = await _FinanceUow.CreditMemoSearchRepo.SearchAsync(request)
                            ?? new SearchResult<CreditMemoSearchResultsDto>();

            result.Msg ??= new AppMessage();
            var message = await _FinanceUow.MessageRepo.GetMessageByNo(result.TotalCount > 0 ? 4 : 3, result.TotalCount);

            result.Msg.InfoMessage = _mapper.Map(message, result.Msg.InfoMessage);

            return result;
        }
        #endregion

        #region Credit Memo
        public virtual async Task<CreditMemoHeaderInformationDto> CreateNewCreditMemo()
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

        #region Save Credit Memo
        public virtual async Task<CreditMemoHeaderInformationDto> SaveCreditMemo(CreditMemoHeaderInformationDto creditMemoHeaderInformationDto)
        {
            try
            {
                if (creditMemoHeaderInformationDto == null) return new CreditMemoHeaderInformationDto();

                var creditMemo = _mapper.Map<CreditMemo>(creditMemoHeaderInformationDto);

                await ValidateCreditMemo(creditMemo, creditMemoHeaderInformationDto);
                int affectedRows = 0;
                if (creditMemo.Id > 0)
                {
                    creditMemo = await _FinanceUow.CreditMemoRepo.UpdateCreditMemo(creditMemoHeaderInformationDto);
                    affectedRows = await _FinanceUow.SaveChangesAsync();
                }
                else
                {
                    if (string.IsNullOrEmpty(creditMemo.CreditMemoRefNo))
                        creditMemo.CreditMemoRefNo = await _serviceProvider.GetRequiredService<IRefNoWrapper>().GenerateRefNo(LmsCommonConstants.ApplicationRefNo.CreditMemo);

                    await _FinanceUow.CreditMemoRepo.InsertCreditMemo(creditMemo);
                    affectedRows = await _FinanceUow.SaveChangesAsync();

                    await InitiateWorkflow(creditMemo);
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
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public virtual async Task<Workflows> InitiateWorkflow(CreditMemo entity)
        {
            if (entity == null)
                throw new ArgumentNullException(nameof(entity));

            var workflowParams = new WorkflowParams()
            {
                ProcessTypeId = WorkflowConstants.ProcessType.Id,
                ProcessTypeValue = LmsCommonConstants.WorkFlow.CreditMemo,
                ProcessRefId = entity.Id,
                SourceRefNo = entity.CreditMemoRefNo,
                AssignToInitiator = true,
                AssignByWorkLoad = true,
            };

            var workflow = await _serviceProvider.GetRequiredService<IWorkFlowWrapper>().InitiateWorkflow(workflowParams);

            if (workflow != null)
            {
                var CreditMem = await _FinanceUow.CreditMemoRepo.GetByIdAsync(entity.Id, true);
                if (CreditMem != null && workflow?.WorkflowElementSteps?.Count > 0)
                {
                    var newStep = workflow.WorkflowElementSteps.OrderByDescending(x => x.Id).FirstOrDefault();
                    InsertCreditMemoAssignOfficerHistory(CreditMem, GetLatestAssignedOfficerHistory(newStep));
                    InsertCreditMemoEmailHistory(CreditMem, GetLatestEmailHistory(newStep));
                    InsertCreditMemoStatusHistory(CreditMem);
                    await _FinanceUow.SaveChangesAsync();
                }
            }
            return workflow;
        }

        public virtual async Task ValidateCreditMemo(CreditMemo creditMemo, CreditMemoHeaderInformationDto creditMemoHeaderInformationDto)
        {
            creditMemo.errorMsgList = new List<uMessage>();
            await ValidateRemittanceAmount(creditMemoHeaderInformationDto.AvailableAmount);
            await ValidateCreditMemoMandatoryField(creditMemo);
            await ValidateCreditMemoAlreadyInProgress(creditMemo);
            await ValidateCreditMemoAmount(creditMemo);

            if (creditMemo.errorMsgList.Count > 0)
            {
                throw new BusinessException(creditMemo.errorMsgList.Select(x => x.Msg), HttpStatusCode.BadRequest);
            }
        }

        public virtual async Task ValidateRemittanceAmount(decimal? remittanceAmount)
        {
            if (remittanceAmount != null && remittanceAmount <= 0)
            {
                throw new BusinessException(await _FinanceUow.MessageRepo.GetMessageByNo(1032), HttpStatusCode.BadRequest);
            }

        }
        public virtual async Task ValidateCreditMemoAmount(CreditMemo creditMemo)
        {
            if (creditMemo.CreditMemoAmount > creditMemo.AvailableAmount)
            {
                creditMemo.errorMsgList.Add(await _FinanceUow.MessageRepo.GetMessageByNo(1035));
            }
        }
        public virtual async Task ValidateCreditMemoAlreadyInProgress(CreditMemo creditMemo)
        {
            var ExsistingCreditMemo = await _FinanceUow.CreditMemoRepo.GetCreditMemoIsAlreadyInProgress(creditMemo);
            if (ExsistingCreditMemo != null && creditMemo.Id == 0)
            {
                creditMemo.errorMsgList.Add(await _FinanceUow.MessageRepo.GetMessageByNo(1034));
            }
        }

        public virtual async Task ValidateCreditMemoMandatoryField(CreditMemo creditMemo)
        {
            if (creditMemo.RemittanceAmount <= 0 || creditMemo.RemittanceAmount == null)
            {
                creditMemo.errorMsgList.Add(await _FinanceUow.MessageRepo.GetMessageByNo(1033, "Remittance Amount"));
            }
            if (creditMemo.CustomerId <= 0 || creditMemo.CustomerId == null)
            {
                creditMemo.errorMsgList.Add(await _FinanceUow.MessageRepo.GetMessageByNo(1033, "CustomerId Id"));
            }
            if (creditMemo.AvailableAmount <= 0 || creditMemo.AvailableAmount == null)
            {
                creditMemo.errorMsgList.Add(await _FinanceUow.MessageRepo.GetMessageByNo(1033, "Available Amount"));
            }
            if (creditMemo.RemittanceDate == null || creditMemo.RemittanceDate == DateOnly.MinValue)
            {
                creditMemo.errorMsgList.Add(await _FinanceUow.MessageRepo.GetMessageByNo(1033, "Remittance Date"));
            }

            if (creditMemo.CreditMemoDate == null || creditMemo.CreditMemoDate == DateOnly.MinValue)
            {
                creditMemo.errorMsgList.Add(await _FinanceUow.MessageRepo.GetMessageByNo(1033, "Credit Memo Date"));
            }
            if (creditMemo.CreditMemoAmount <= 0 || creditMemo.CreditMemoAmount == null)
            {
                creditMemo.errorMsgList.Add(await _FinanceUow.MessageRepo.GetMessageByNo(1033, "Credit Memo Amount"));
            }
            if (string.IsNullOrEmpty(creditMemo.CurrencyValue))
            {
                creditMemo.errorMsgList.Add(await _FinanceUow.MessageRepo.GetMessageByNo(1033, "Currency Value"));
            }
        }
        #endregion

        #region Get Credit Memo By Id
        public virtual async Task<CreditMemoHeaderInformationDto> GetCreditMemoById(long creditMemoId)
        {
            if (creditMemoId == 0) throw new BusinessException(await _FinanceUow.MessageRepo.GetMessageByNo(1, "Credit Memo Id"), HttpStatusCode.BadRequest);

            var creditMemo = await _FinanceUow.CreditMemoRepo.GetCreditMemoById(creditMemoId);

            if (creditMemo == null)
                throw new BusinessException(await _FinanceUow.MessageRepo.GetMessageByNo(70), HttpStatusCode.BadRequest);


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
            response.Msg.InfoMessage = _mapper.Map<uMessageDto>(await _FinanceUow.MessageRepo.GetMessageByNo(71));
            return response;
        }

        private async Task GetCustomerDetailForCreditMemo(CreditMemoHeaderInformationDto response)
        {
            var Customer = await customerService.GetCustomerByIdAsync(response.CustomerId);
            if (Customer != null)
            {
                response.CustomerRefNo = Customer.CustomerRefNo;
                response.CustomerName = Customer.FirstName;
            }
        }
        #endregion

        #region GetCustomerInformationForCreditMemoByCustomerRefNo
        public virtual async Task<CreditMemoHeaderInformationDto> GetCustomerInformationForCreditMemoByCustomerRefNo(string CustomerNo)
        {
            if (string.IsNullOrEmpty(CustomerNo))
                throw new BusinessException(await _FinanceUow.MessageRepo.GetMessageByNo(2, "Member No"), HttpStatusCode.BadRequest);

            var response = await _S2SLogic.Customer.GetCustomerInfoByCustomerNo(CustomerNo);

            if (response == null)
            {
                throw new BusinessException(await _FinanceUow.MessageRepo.GetMessageByNo(3606), HttpStatusCode.BadRequest);
            }
            var creditMemo = new CreditMemoHeaderInformationDto
            {
                CustomerRefNo = response?.CustomerNo,
                CustomerName = response?.CustomerName,
                CustomerId = (long)(response?.CustomerId)
            };

            return creditMemo;
        }
        #endregion

        #region Delete Credit Memo By Id
        public virtual async Task DeleteCreditMemoById(long CreditMemoId)
        {
            if (CreditMemoId <= 0) throw new BusinessException(await _FinanceUow.MessageRepo.GetMessageByNo(1033, "Credit Memo Id"), HttpStatusCode.BadRequest);
            var CreditMemo = await _FinanceUow.CreditMemoRepo.GetCreditMemoById(CreditMemoId);

            if (CreditMemo.CreditMemoStatusValue != FinanceConstants.CreditMemoConstant.Status.PendingVerification)
            {
                // Deletion not possible
                throw new BusinessException(await _FinanceUow.MessageRepo.GetMessageByNo(1036), HttpStatusCode.BadRequest);
            }
            CreditMemo.IsDeleted = true;
            await _FinanceUow.SaveChangesAsync();
        }
        #endregion

        public async Task<DDL> GetCreditMemoStatusDDL(long creditMemoId)
        {
            var Status = (await _FinanceUow.CreditMemoRepo.GetCreditMemoById(creditMemoId)).CreditMemoStatusValue;

            DDL DDL = new DDL();
            DDL.Key = "notesDDL";
            DDL.Value.AddRange(await _S2SLogic.Admin.GetConfigValueDDLByConfigID(FinanceConstants.CreditMemoConstant.Status.Id));

            switch (Status)
            {
                case FinanceConstants.CreditMemoConstant.Status.PendingVerification:
                    DDL.Value.RemoveAll(x => x.Constant != FinanceConstants.CreditMemoConstant.Status.PendingApproval &&
                     x.Constant != FinanceConstants.CreditMemoConstant.Status.PendingVerification &&
                    x.Constant != FinanceConstants.CreditMemoConstant.Status.Cancelled);
                    break;

                case FinanceConstants.CreditMemoConstant.Status.PendingApproval:

                    DDL.Value.RemoveAll(x => x.Constant != FinanceConstants.CreditMemoConstant.Status.Approved &&
                    x.Constant != FinanceConstants.CreditMemoConstant.Status.PendingApproval &&
                    x.Constant != FinanceConstants.CreditMemoConstant.Status.Cancelled);
                    break;

                case FinanceConstants.CreditMemoConstant.Status.Approved:

                    DDL.Value.RemoveAll(x => x.Constant != FinanceConstants.CreditMemoConstant.Status.Cancelled);
                    break;

                default:
                    break;
            }

            return DDL;
        }
        #endregion

        public virtual void InsertCreditMemoAssignOfficerHistory(CreditMemo CreditMemo, WorkflowElementStepAssignedHistory? workflowElementStepAssignedHistory)
        {
            if (workflowElementStepAssignedHistory != null)
            {
                CreditMemoAssignedOfficerHistory CreditMemoAssignedOfficerHistory = new CreditMemoAssignedOfficerHistory();
                CreditMemoAssignedOfficerHistory.AssignedTo = workflowElementStepAssignedHistory.AssignedTo;
                CreditMemoAssignedOfficerHistory.CreditMemoStatusValue = CreditMemo.CreditMemoStatusValue;
                CreditMemoAssignedOfficerHistory.AssignedBy = _UserProfile.CurrentUser;
                CreditMemoAssignedOfficerHistory.AssignedDate = workflowElementStepAssignedHistory.AssignedDatetime;

                CreditMemo.CreditMemoAssignedOfficerHistories ??= new Collection<CreditMemoAssignedOfficerHistory>();

                CreditMemo.CreditMemoAssignedOfficerHistories.Add(CreditMemoAssignedOfficerHistory);
            }
        }

        public virtual WorkflowElementStepAssignedHistory? GetLatestAssignedOfficerHistory(WorkflowElementStep workflowElementStep)
        {
            if (workflowElementStep == null)
                return null;
            if (workflowElementStep.WorkflowElementStepAssignedHistories == null)
                return null;

            return workflowElementStep.WorkflowElementStepAssignedHistories
                 .OrderByDescending(x => x.Id)
                 .FirstOrDefault();
        }

        public virtual void InsertCreditMemoEmailHistory(CreditMemo CreditMemo, WorkflowElementStepEmailHistory? WorkflowElementStepEmailHistory)
        {
            if (WorkflowElementStepEmailHistory != null)
            {
                CreditMemoEmailHistory CreditMemoEmailHistory = new CreditMemoEmailHistory();
                CreditMemoEmailHistory.CommunicationTrackingId = WorkflowElementStepEmailHistory.CommunicationTrackingId;
                CreditMemoEmailHistory.SentBy = _UserProfile.CurrentUser;
                CreditMemoEmailHistory.SentDate = WorkflowElementStepEmailHistory.SentDate!.Value;
                CreditMemo.CreditMemoEmailHistories ??= new Collection<CreditMemoEmailHistory>();
                CreditMemo.CreditMemoEmailHistories.Add(CreditMemoEmailHistory);
            }
        }

        public virtual WorkflowElementStepEmailHistory? GetLatestEmailHistory(WorkflowElementStep workflowElementStep)
        {
            if (workflowElementStep == null)
                return null;
            if (workflowElementStep.WorkflowElementStepEmailHistories == null)
                return null;

            return workflowElementStep.WorkflowElementStepEmailHistories
                 .OrderByDescending(x => x.Id)
                 .FirstOrDefault();
        }

        public virtual void InsertCreditMemoStatusHistory(CreditMemo CreditMemo)
        {
            CreditMemo.CreditMemoStatusHistories ??= new Collection<CreditMemoStatusHistory>();
            var creditMemoStatusHistory = new CreditMemoStatusHistory();
            creditMemoStatusHistory.ChangedDate = DateTime.UtcNow;
            creditMemoStatusHistory.CreditMemoStatusValue = CreditMemo.CreditMemoStatusValue;
            creditMemoStatusHistory.ChangedBy = _UserProfile.CurrentUser;

            CreditMemo.CreditMemoStatusHistories.Add(creditMemoStatusHistory);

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

        public virtual async Task<DDL> GetCreditMemosByCustomerId(long CustomerId)
        {
            return await _FinanceUow.CreditMemoRepo.GetCreditMemosByCustomerId(CustomerId);
        }

        public virtual async Task<decimal> GetRefundRequestUsageAmount(long creditMemoId)
        {
            return await _FinanceUow.CreditMemoRepo.GetAllRefundRequestTotalAmountByCreditMemoId(creditMemoId);
        }
        public virtual async Task<decimal> GetReceiptUsageAmount(long creditMemoId)
        {
            return await _FinanceUow.CreditMemoRepo.GetAllReceiptTotalAmountByCreditMemoId(creditMemoId);
        }

        public virtual async Task<CreditMemoReceiptsDto> GetAllReciptByCreditMemoId(long creditMemoId)
        {
            var response = await _FinanceUow.CreditMemoRepo.GetAllReciptByCreditMemoId(creditMemoId);
            response.Msg = new AppMessage();
            response.Msg.InfoMessage = _mapper.Map<uMessageDto>(await _FinanceUow.MessageRepo.GetMessageByNo(1030, "Receipt Detail"));

            return response;
        }

        public async Task<CreditMemoRefundRequestsDto> GetAllRefundRequestByCreditMemoId(long creditMemoId)
        {
            var response = await _FinanceUow.CreditMemoRepo.GetAllRefundRequestByCreditMemoId(creditMemoId);
            response.Msg = new AppMessage();
            response.Msg.InfoMessage = _mapper.Map<uMessageDto>(await _FinanceUow.MessageRepo.GetMessageByNo(1030, "Refund Request"));
            return response;
        }

        #region self assign and Re assign 
        public async Task<AssignedOfficerDetails> ReAssignCreditMemo(AssignedOfficerDetails assignedOfficerDetails)
        {
            _ = assignedOfficerDetails ?? throw new ArgumentNullException(nameof(assignedOfficerDetails));

            var CreditMemo = await _FinanceUow.CreditMemoRepo.GetCreditMemoById(assignedOfficerDetails.ApplicationId);

            if (CreditMemo == null)
                throw new BusinessException("Credit Memo Not Found", HttpStatusCode.BadRequest);

            if (IsCurrentUserSameAsLastAssignedUser(CreditMemo, assignedOfficerDetails.AssignedTo))
                throw new BusinessException(
                    (await _FinanceUow.MessageRepo.GetMessageByNo(3608)).Msg,
                    HttpStatusCode.BadRequest
                );

            var workflow = await AssignWorkflow(CreditMemo, assignedOfficerDetails.AssignedTo, isSelfAssign: false);
            if (workflow == null)
                throw new BusinessException("Credit Memo could not be Self assigned. Please Contact Admin", HttpStatusCode.BadRequest);

            var result = await SaveAssignmentHistory(CreditMemo, workflow);
            result.Msg.InfoMessage = _mapper.Map<uMessageDto>(await _FinanceUow.MessageRepo.GetMessageByNo(3609));
            return result;
        }
        public async Task<AssignedOfficerDetails> SelfAssignCreditMemo(AssignedOfficerDetails assignedOfficerDetails)
        {
            _ = assignedOfficerDetails ?? throw new ArgumentNullException(nameof(assignedOfficerDetails));

            var CreditMemo = await _FinanceUow.CreditMemoRepo.GetCreditMemoById(assignedOfficerDetails.ApplicationId);

            if (CreditMemo == null)
                throw new BusinessException("Credit Memo Not Found", HttpStatusCode.BadRequest);

            if (IsCurrentUserSameAsLastAssignedUser(CreditMemo, _UserProfile.CurrentUser))
                throw new BusinessException(
                    (await _FinanceUow.MessageRepo.GetMessageByNo(3608)).Msg,
                    HttpStatusCode.BadRequest
                );

            var workflow = await AssignWorkflow(CreditMemo, _UserProfile.CurrentUser, isSelfAssign: true);
            if (workflow == null)
                throw new BusinessException("Credit Memo could not be Self assigned. Please Contact Admin", HttpStatusCode.BadRequest);

            var result = await SaveAssignmentHistory(CreditMemo, workflow);
            result.Msg.InfoMessage = _mapper.Map<uMessageDto>(await _FinanceUow.MessageRepo.GetMessageByNo(3609));
            return result;
        }

        private async Task<AssignedOfficerDetails> SaveAssignmentHistory(CreditMemo creditMemo, WorkflowElementStep latestStep)
        {
            bool isSaved = false;

            var assignedOfficer = latestStep.WorkflowElementStepAssignedHistories?.OrderByDescending(x => x.Id).FirstOrDefault();

            CreditMemoAssignedOfficerHistory CreditMemoAssignedOfficerHistory = null;
            if (assignedOfficer != null)
            {
                CreditMemoAssignedOfficerHistory = new CreditMemoAssignedOfficerHistory(assignedOfficer, _UserProfile.CurrentUser, creditMemo.Id, creditMemo.CreditMemoStatusValue);
                await _FinanceUow.CreditMemoAssignedOfficerHistoryRepo
                    .AddAsync(CreditMemoAssignedOfficerHistory);

                isSaved = true;
            }

            var latestEmailHistory = latestStep.WorkflowElementStepEmailHistories?.OrderByDescending(x => x.Id).FirstOrDefault();

            if (latestEmailHistory != null)
            {
                await _FinanceUow.CreditMemoEmailHistoryRepo
                    .AddAsync(new CreditMemoEmailHistory(latestEmailHistory, _UserProfile.CurrentUser, creditMemo.Id, creditMemo.CreditMemoStatusValue));
                isSaved = true;
            }

            if (isSaved)
            {
                await _FinanceUow.SaveChangesAsync();
            }
            await _FinanceUow.CreditMemoAssignedOfficerHistoryRepo.LoadAsync(CreditMemoAssignedOfficerHistory, x => x.CreditMemoStatus);
            var response = _mapper.Map<AssignedOfficerDetails>(CreditMemoAssignedOfficerHistory);
            response.IsReloadParentDiv = true;
            response.IsReloadEmailTab = true;

            var user = await _S2SLogic.Admin.LoadUserInformationByUserLoginId(_UserProfile.CurrentUser);
            long userSerialId = user?.Id ?? 0;
            response.showSelfAssignButton = await CanSelfAssign(creditMemo, userSerialId);
            response.showReAssignButton = await CanReAssign(creditMemo, userSerialId);
            return response;


        }

        private async Task<WorkflowElementStep> AssignWorkflow(CreditMemo CreditMemo, string assignedTo, bool isSelfAssign)
        {
            var workflowParams = new WorkflowParams
            {
                ProcessTypeId = WorkflowConstants.ProcessType.Id,
                ProcessTypeValue = LmsCommonConstants.WorkFlow.CreditMemo,
                ProcessRefId = CreditMemo.Id,
                SourceRefNo = CreditMemo.CreditMemoRefNo,
                AssignToUserLoginId = assignedTo
            };

            var workflowService = _serviceProvider.GetRequiredService<IWorkFlowWrapper>();
            return isSelfAssign
                ? await workflowService.SelfAssignWorkflowStep(workflowParams)
                : await workflowService.AssignWorkflowStepToUser(workflowParams); // Adjust if different method needed
        }

        #region CreditMemo Assigned Officer
        public async Task<AssignedOfficerSection> GetAllCreditMemoAssignedOfficerHistoryById(long creditMemoId)
        {
            var response = await _FinanceUow.CreditMemoAssignedOfficerHistoryRepo.GetAllCreditMemoAssignedOfficerHistoryById(creditMemoId);
            response.Msg = new AppMessage();
            response.Msg.InfoMessage = _mapper.Map<uMessageDto>(await _FinanceUow.MessageRepo.GetMessageByNo(3565, "Assigned Officer History"));
            if (response.Items != null && response.Items.Count > 0)
            {
                var user = await _S2SLogic.Admin.LoadUserInformationByUserLoginId(_UserProfile.CurrentUser);
                long userSerialId = user?.Id ?? 0;
                var creditmemo = await _FinanceUow.CreditMemoRepo.GetCreditMemoById(creditMemoId);
                if (creditmemo != null)
                {
                    if (creditmemo.CreditMemoStatusValue == FinanceConstants.CreditMemoConstant.Status.Approved)
                    {
                        response.showSelfAssignButton = false;
                        response.showReAssignButton = false;
                        return response;

                    }
                    response.showSelfAssignButton = await CanSelfAssign(creditmemo, userSerialId);
                    response.showReAssignButton = await CanReAssign(creditmemo, userSerialId);
                }
            }
            return response;
        }

        private async Task<bool> CanSelfAssign(CreditMemo creditMemo, long userSerialId)
        {
            return !IsCurrentUserSameAsLastAssignedUser(creditMemo, _UserProfile.CurrentUser) &&
                                     await CheckAssignAccess(creditMemo, userSerialId, false);
        }

        public virtual async Task<bool> CheckAssignAccess(CreditMemo request, long userSerialId, bool isReAssign)
        {
            if (request == null || request.Id == 0)
                return false;

            return request.CreditMemoStatusValue switch
            {
                FinanceConstants.CreditMemoConstant.Status.PendingVerification or
                FinanceConstants.CreditMemoConstant.Status.PendingApproval =>
               await _S2SLogic.Admin.ValidateUserInConfiguredGroup(
                   FinanceConstants.CreditMemoConstant.Status.Id, request.CreditMemoStatusValue,
                   FinanceConstants.CreditMemoConstant.Status.AssignedToMetadata, userSerialId),
                _ => false,
            };
        }

        public virtual bool IsCurrentUserSameAsLastAssignedUser(CreditMemo CreditMemo, string userLoginId)
        {
            var lastAssignedOfficer = CreditMemo.CreditMemoAssignedOfficerHistories?
                    .OrderByDescending(x => x.AssignedDate)
                    .FirstOrDefault();

            return lastAssignedOfficer != null &&
                   string.Equals(userLoginId, lastAssignedOfficer.AssignedTo);
        }

        private async Task<bool> CanReAssign(CreditMemo creditMemo, long userSerialId)
        {
            return IsCurrentUserSameAsLastAssignedUser(creditMemo, _UserProfile.CurrentUser) ||
                                     await CheckReAssignAccess(creditMemo, userSerialId, true);
        }

        public virtual async Task<bool> CheckReAssignAccess(CreditMemo request, long userSerialId, bool isReAssign)
        {
            if (request == null || request.Id == 0)
                return false;

            switch (request.CreditMemoStatusValue)
            {
                case FinanceConstants.CreditMemoConstant.Status.PendingVerification:

                    if (await _S2SLogic.Admin.ValidateUserInConfiguredGroup(
                        FinanceConstants.CreditMemoConstant.Status.Id, FinanceConstants.CreditMemoConstant.Status.PendingApproval,
                        FinanceConstants.CreditMemoConstant.Status.AssignedToMetadata, userSerialId))
                    {
                        return true;
                    }
                    else if (await _S2SLogic.Admin.ValidateUserInConfiguredGroup(
                        FinanceConstants.CreditMemoConstant.Status.Id, FinanceConstants.CreditMemoConstant.Status.Approved,
                         FinanceConstants.CreditMemoConstant.Status.AssignedToMetadata, userSerialId))
                    {
                        return true;
                    }
                    break;
                case FinanceConstants.CreditMemoConstant.Status.PendingApproval:
                    if (await _S2SLogic.Admin.ValidateUserInConfiguredGroup(
                        FinanceConstants.CreditMemoConstant.Status.Id, FinanceConstants.CreditMemoConstant.Status.Approved,
                         FinanceConstants.CreditMemoConstant.Status.AssignedToMetadata, userSerialId))
                    {
                        return true;
                    }
                    break;
                default:
                    return false;
            }
            return false;
        }

        public async Task<AssignedOfficerDetails> CreateCreditMemoAssignedOfficer(long creditMemoId)
        {
            var CreditMemo = await _FinanceUow.CreditMemoRepo.GetCreditMemoById(creditMemoId);
            if (CreditMemo == null || CreditMemo.Id == 0) return new AssignedOfficerDetails();

            return new AssignedOfficerDetails()
            {
                StatusCode = CreditMemo.CreditMemoStatusValue,
                StatusDescription = CreditMemo.Status != null ? CreditMemo.Status.Description : string.Empty,
            };
        }

        public async Task<DDL> GetCreditMemoAssignedOfficerBranchInitialData()
        {
            return new DDL
            {
                Key = "AssignedOfficerReceivedBranch",
                Value = await _FinanceUow.ConfigValueRepo.ConvertConfigValuesToDDLClass(CommonConstants.Branch.Id) ?? new List<DDLClass>()
            };
        }

        public async Task<DDL> GetCreditMemoAssignedOfficerInitialData(string Branch, string statusValue)
        {
            DDL DDL = new DDL();
            var val = await _S2SLogic.Admin.LoadAllUserByBranchAndConfigValues(statusValue, FinanceConstants.CreditMemoConstant.Status.Id, "assignedTo", _UserProfile.CurrentUser, Branch);

            if (val != null && val.Count > 0)
            {
                DDL.Value = new List<DDLClass>();
                DDL.Value.AddRange(val);
            }
            return DDL;
        }
        #endregion

        #endregion

        #region Credit Memo Notes
        public async Task<NoteDetails> CreateCreditMemoNotes(long creditMemoId)
        {
            NoteDetails NoteDetails = new NoteDetails();
            var CreditMemo = await _FinanceUow.CreditMemoRepo.GetCreditMemoById(creditMemoId);

            if (CreditMemo == null) return new NoteDetails();

            NoteDetails.ForeignKey = creditMemoId;
            NoteDetails.EnteredByUserLoginId = _UserProfile.CurrentUser;
            NoteDetails.EntryDate = DateTime.UtcNow;
            NoteDetails.Msg = new AppMessage
            {
                InfoMessage = new uMessageDto
                {
                    Msg = string.Empty,
                }
            };
            if (CreditMemo.CreditMemoStatusValue == FinanceConstants.CreditMemoConstant.Status.Approved)
            {
                NoteDetails.StatusCode = FinanceConstants.CreditMemoConstant.Status.Cancelled;
            }
            else
            {
                NoteDetails.StatusCode = CreditMemo.CreditMemoStatusValue;
            }
            NoteDetails.EnteredBy = await _FinanceUow.CreditMemoRepo.GetUserNameByLoginId(_UserProfile.CurrentUser);

            return NoteDetails;
        }

        #region Save Credit Memo Notes
        public async Task<NoteDetails> SaveCreditMemoNotes(NoteDetails noteDetails)
        {
            try
            {
                if (noteDetails == null) throw new ArgumentNullException(nameof(noteDetails));

                await _FinanceUow.BeginTransactionAsync();

                var creditMemoNotes = _mapper.Map<CreditMemoNotes>(noteDetails);
                await ValidateCreditMemoNotes(creditMemoNotes);

                if (noteDetails.ForeignKey > 0)
                {
                    var creditMemo = await _FinanceUow.CreditMemoRepo.GetCreditMemoById(noteDetails.ForeignKey);
                    if (creditMemo == null)
                        throw new BusinessException(await _FinanceUow.MessageRepo.GetMessageByNo(70), HttpStatusCode.BadRequest);

                    await ValidateCreditMemostatus(creditMemo, creditMemoNotes);

                    if (creditMemoNotes.CreditMemoStatusValue != creditMemo.CreditMemoStatusValue)
                    {
                        var oldStatusValue = creditMemo.CreditMemoStatusValue;

                        if (oldStatusValue != FinanceConstants.CreditMemoConstant.Status.Approved)
                        {
                            creditMemo.CreditMemoStatusValue = creditMemoNotes.CreditMemoStatusValue;
                            await CompleteWorkFlow(creditMemo, creditMemoNotes);


                            if (creditMemo.CreditMemoStatusValue == FinanceConstants.CreditMemoConstant.Status.Approved)
                            {
                                await EntryBasedOnCreditMemoInRemittanceAllocation(creditMemo);
                                await PostCreditMemoLedgerAsync(creditMemo);
                            }
                        }
                        if (creditMemoNotes.CreditMemoStatusValue == FinanceConstants.CreditMemoConstant.Status.Cancelled && oldStatusValue == FinanceConstants.CreditMemoConstant.Status.Approved)
                        {
                            await ValidateIfCreditMemoStatusIsCancelled(creditMemo.Id);

                            var CreditMem = await _FinanceUow.CreditMemoRepo.GetByIdAsync(creditMemo.Id, true);
                            CreditMem.CreditMemoStatusValue = creditMemoNotes.CreditMemoStatusValue;
                            InsertCreditMemoStatusHistory(creditMemo);
                            await _FinanceUow.SaveChangesAsync();
                            await ReversePostedLedgerTransaction(creditMemo);

                        }
                    }
                    creditMemoNotes = await InsertCreditMemoNotes(creditMemo, creditMemoNotes);
                }
                await _FinanceUow.CommitTransactionAsync();
                var response = _mapper.Map<NoteDetails>(creditMemoNotes);
                response.IsReloadParent = true;
                response.IsReloadStatus = true;
                response.IsReloadAssignOfficer = true;
                response.IsReloadEmail = true;
                return response;
            }
            catch (Exception ex)
            {
                await _FinanceUow.RollbackAsync();
                throw;
            }
        }

        public virtual async Task ValidateCreditMemoNotes(CreditMemoNotes creditMemoNotes)
        {
            creditMemoNotes.errorMsgList = new List<uMessage>();

            if (string.IsNullOrEmpty(creditMemoNotes.CreditMemoStatusValue))
            {
                creditMemoNotes.errorMsgList.Add(await _FinanceUow.MessageRepo.GetMessageByNo(2, "Credit Memo Status Value"));
            }
            if (string.IsNullOrEmpty(creditMemoNotes.Notes))
            {
                creditMemoNotes.errorMsgList.Add(await _FinanceUow.MessageRepo.GetMessageByNo(2, "Notes"));
            }

            if (creditMemoNotes.errorMsgList.Count > 0)
            {
                throw new BusinessException(creditMemoNotes.errorMsgList.Select(x => x.Msg), HttpStatusCode.BadRequest);
            }
        }

        private async Task ValidateCreditMemostatus(CreditMemo creditMemo, CreditMemoNotes creditMemoNotes)
        {
            creditMemo.errorMsgList ??= new List<uMessage>();

            await ValidateLoggedInUserAccessForStatusUpdate(creditMemo, creditMemoNotes);

            switch (creditMemo.CreditMemoStatusValue)
            {
                case FinanceConstants.CreditMemoConstant.Status.PendingVerification:
                case FinanceConstants.CreditMemoConstant.Status.PendingApproval:
                case FinanceConstants.CreditMemoConstant.Status.Approved:
                    await ValidateCreditMemoMandatoryField(creditMemo);
                    await ValidateCreditMemoAlreadyInProgress(creditMemo);
                    await ValidateCreditMemoAmount(creditMemo);
                    break;
                default:
                    break;
            }

            if (creditMemo?.errorMsgList?.Count > 0)
            {
                throw new BusinessException(creditMemo.errorMsgList.Select(x => x.Msg), HttpStatusCode.BadRequest);
            }
        }

        public virtual async Task ValidateLoggedInUserAccessForStatusUpdate(CreditMemo creditMemo, CreditMemoNotes creditMemoNotes)
        {
            if (!string.Equals(creditMemo.CreditMemoStatusValue, creditMemoNotes.CreditMemoStatusValue, StringComparison.OrdinalIgnoreCase))
            {
                var entityUser = await _S2SLogic.Admin.LoadUserInformationByUserLoginId(_UserProfile.CurrentUser);
                if (entityUser == null) return;

                if (!await _S2SLogic.Admin.ValidateUserInConfiguredGroup(FinanceConstants.CreditMemoConstant.Status.Id, creditMemoNotes.CreditMemoStatusValue,
                     FinanceConstants.CreditMemoConstant.Status.StatusFlow, entityUser.Id))
                {
                    throw new BusinessException(await _FinanceUow.MessageRepo.GetMessageByNo(3610), HttpStatusCode.BadRequest);

                }
            }
        }

        public virtual async Task CompleteWorkFlow(CreditMemo CreditMemo, CreditMemoNotes CreditMemoNotes)
        {
            WorkflowParams workflowParams4 = new WorkflowParams();
            workflowParams4.ProcessTypeId = WorkflowConstants.ProcessType.Id;
            workflowParams4.ProcessTypeValue = LmsCommonConstants.WorkFlow.CreditMemo;
            workflowParams4.ProcessRefId = CreditMemoNotes.CreditMemoId;
            workflowParams4.SourceRefNo = CreditMemo.CreditMemoRefNo;
            workflowParams4.BaseEntity = CreditMemo;

            var (currentStep, newStep) = await _serviceProvider.GetRequiredService<IWorkFlowWrapper>().CompleteWorkflowStep(workflowParams4);
            if (newStep != null)
            {
                var CreditMem = await _FinanceUow.CreditMemoRepo.GetByIdAsync(CreditMemo.Id, true);
                CreditMem.CreditMemoStatusValue = CreditMemoNotes.CreditMemoStatusValue;
                InsertCreditMemoAssignOfficerHistory(CreditMem, GetLatestAssignedOfficerHistory(newStep));
                InsertCreditMemoEmailHistory(CreditMem, GetLatestEmailHistory(newStep));
                InsertCreditMemoStatusHistory(CreditMem);
                await _FinanceUow.SaveChangesAsync();
            }
        }

        private async Task EntryBasedOnCreditMemoInRemittanceAllocation(CreditMemo creditMemo)
        {
            await _allocationJobService.AllocateSourceToRemittanceAsync(creditMemo.RemittanceId ?? 0, LmsCommonConstants.SourceType.CreditMemo, creditMemo.Id);
        }

        public async Task PostCreditMemoLedgerAsync(CreditMemo creditMemo)
        {
            try
            {
                if (creditMemo.CreditMemoAmount <= 0) return;

                var memberInfo = await _S2SLogic.Customer.GetCustomerInfoByCustomerId(creditMemo.CustomerId);
                var memberNo = memberInfo.CustomerNo;

                var metaDataList = await _FinanceUow.ConfigMetaDataRepo.GetConfigMetadatasByIdAndConstant(
                    ITGAccounts.Constants.FinanceConstants.LedgerTransaction.LedgerTransactionDetail.TransactionTypeId,
                    LmsCommonConstants.TransactionType.CreditMemo);

                if (metaDataList == null || !metaDataList.Any())
                    throw new BusinessException("Ledger metadata configuration missing.");

                string GetMeta(string key) =>
                    metaDataList.FirstOrDefault(x => x.MetaDataName == key)?.MetaDataValue
                    ?? throw new BusinessException($"Metadata '{key}' is missing.");

                var transactionNarrationTemplate = GetMeta(LmsCommonConstants.TransactionType.MetaDatas.TransactionNarration);
                var debitNarrationTemplate = GetMeta(LmsCommonConstants.TransactionType.MetaDatas.DebitTransactionNarration);
                var creditNarrationTemplate = GetMeta(LmsCommonConstants.TransactionType.MetaDatas.CreditTransactionNarration);
                var debitLedgerCode = GetMeta(LmsCommonConstants.TransactionType.MetaDatas.DebitLedgerCode);
                var creditLedgerCode = GetMeta(LmsCommonConstants.TransactionType.MetaDatas.CreditLedgerCode);

                var configValues = await _FinanceUow.ConfigValueRepo.GetAllConfigValuesByConfigIdAndMetadataNameAndValue(
                    LmsCommonConstants.Attribute.Id,
                    LmsCommonConstants.Attribute.TransactionType,
                    LmsCommonConstants.TransactionType.CreditMemo);

                if (configValues == null || !configValues.Any())
                    throw new BusinessException("Attribute configuration missing.");

                string GetAttr(string key) =>
                    configValues.FirstOrDefault(x => x.ConfigConstant == key)?.Description
                    ?? throw new BusinessException($"Attribute '{key}' is missing.");

                var attrCreditMemoNo = GetAttr(LmsCommonConstants.Attribute.CreditMemoNo);
                var attrCustomerNo = GetAttr(LmsCommonConstants.Attribute.CustomerNo);

                var debitLedgerId = await _FinanceUow.AccLedgerRepo.Query(x => x.CodeName == debitLedgerCode).Select(x => x.Id).FirstOrDefaultAsync();
                var creditLedgerId = await _FinanceUow.AccLedgerRepo.Query(x => x.CodeName == creditLedgerCode).Select(x => x.Id).FirstOrDefaultAsync();

                if (debitLedgerId <= 0 || creditLedgerId <= 0)
                    throw new BusinessException("Ledger configuration is invalid.");

                var ledgerEntry = new LedgerEntry
                {
                    SourceTypeValue = LmsCommonConstants.SourceType.CreditMemo,
                    SourceId = creditMemo.Id,
                    SourceRefNo = creditMemo.CreditMemoRefNo,
                    EffectiveDate = creditMemo.CreditMemoDate,
                    CurrencyValue = creditMemo.CurrencyValue,
                    TransactionTypeValue = LmsCommonConstants.TransactionType.CreditMemo,
                    TransactionNarration = string.Format(transactionNarrationTemplate, creditMemo.CreditMemoRefNo),
                    postingAmount = creditMemo.CreditMemoAmount,

                    // 🔴 Debit – Customer A/c
                    DebitLedgerId = debitLedgerId,
                    DebitTransactionNarration = string.Format(debitNarrationTemplate, creditMemo.CreditMemoRefNo, memberNo),
                    DebitTransactionAttribute = new Dictionary<string, string>
                    {
                        { attrCustomerNo, memberNo.ToString() },
                        { attrCreditMemoNo, creditMemo.CreditMemoRefNo.ToString() }
                    },

                    // 🟢 Credit – Credit Memo A/c
                    CreditLedgerId = creditLedgerId,
                    CreditTransactionNarration = string.Format(creditNarrationTemplate, creditMemo.CreditMemoRefNo, memberNo),
                    CreditTransactionAttribute = new Dictionary<string, string>
                    {
                        { attrCustomerNo, memberNo.ToString() },
                        { attrCreditMemoNo, creditMemo.CreditMemoRefNo.ToString() }
                    }
                };

                await _ledgerWrapper.PostLedgerTransaction(ledgerEntry);
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }

        private async Task ValidateIfCreditMemoStatusIsCancelled(long creditMemoId)
        {
            var RefundRequest = await GetAllRefundRequestByCreditMemoId(creditMemoId);
            if (RefundRequest?.RefundRequests?.Count > 0)
            {
                throw new BusinessException(await _FinanceUow.MessageRepo.GetMessageByNo(3516, "Refund request"), HttpStatusCode.BadRequest);

            }
            var Recipt = await GetAllReciptByCreditMemoId(creditMemoId);
            if (Recipt?.Recipts?.Count > 0)
            {
                throw new BusinessException(await _FinanceUow.MessageRepo.GetMessageByNo(3516, "Receipt"), HttpStatusCode.BadRequest);

            }
        }

        private async Task ReversePostedLedgerTransaction(CreditMemo creditMemo)
        {
            await PostCancelledCreditMemoLedgersAsync(creditMemo);
            await _allocationJobService.UnAllocateSourceToRemittanceAsync(creditMemo.RemittanceId ?? 0, LmsCommonConstants.SourceType.CreditMemo, creditMemo.Id);
        }

        public virtual async Task<CreditMemoNotes> InsertCreditMemoNotes(CreditMemo CreditMemo, CreditMemoNotes CreditMemoNotes)
        {
            await _FinanceUow.CreditMemoNotesRepo.AddAsync(CreditMemoNotes);
            await _FinanceUow.SaveChangesAsync();
            return CreditMemoNotes;
        }

        private async Task PostCancelledCreditMemoLedgersAsync(CreditMemo creditMemo)
        {
            if (creditMemo == null) return;

            var CustomerInfo = await _S2SLogic.Customer.GetCustomerInfoByCustomerId(creditMemo.CustomerId);
            if (CustomerInfo == null) return;
            // 🔹 Metadata
            var metaDataList = await GetConfigMetaDataAsync(LmsCommonConstants.TransactionType.CreditMemo);

            string GetMeta(string key) => GetRequiredMeta(metaDataList, key);

            var narrationTemplate = GetMeta(LmsCommonConstants.TransactionType.MetaDatas.CreditMemoCancelledTransactionNarration);
            var customerLedgerCode = GetMeta(LmsCommonConstants.TransactionType.MetaDatas.CreditMemoCustomerLedgerCode);
            var creditMemoLedgerCode = GetMeta(LmsCommonConstants.TransactionType.MetaDatas.CreditMemoLedgerCode);
            var debitNarrationTemplate = GetMeta(LmsCommonConstants.TransactionType.MetaDatas.CreditMemoCancelledDebitTransactionNarration);
            var creditNarrationTemplate = GetMeta(LmsCommonConstants.TransactionType.MetaDatas.CreditMemoCancelledCreditTransactionNarration);

            // 🔹 Ledger Ids
            var customerLedgerId = await GetLedgerIdByCodeAsync(customerLedgerCode);
            var creditMemoLedgerId = await GetLedgerIdByCodeAsync(creditMemoLedgerCode);

            // 🔹 Attributes
            var configValues = await GetConfigValuesAsync(LmsCommonConstants.TransactionType.CreditMemo);

            string GetConfig(string key) => GetRequiredConfigDescription(configValues, key);

            var attrCreditMemoNo = GetConfig(LmsCommonConstants.Attribute.CreditMemoNo);
            var attrCustomerNo = GetConfig(LmsCommonConstants.Attribute.CustomerNo);

            var attributes = new Dictionary<string, string>
            {
                { attrCreditMemoNo, creditMemo.CreditMemoRefNo },
                { attrCustomerNo, CustomerInfo.CustomerNo }
            };

            var amount = creditMemo.CreditMemoAmount;
            if (amount <= 0) return;

            var details = new List<LedgerEntryLineItem>
            {
                // 🔴 Debit – Credit Memo A/C
                new LedgerEntryLineItem
                {
                    LedgerId = creditMemoLedgerId,
                    DebitAmount = amount,
                    CreditAmount = 0,
                    TransactionTypeValue = LmsCommonConstants.TransactionType.CreditMemo,
                    Narration = string.Format(debitNarrationTemplate, creditMemo.CreditMemoRefNo , CustomerInfo.CustomerNo),
                    Attributes = attributes
                },

                // 🔴 Credit – Customer A/C
                new LedgerEntryLineItem
                {
                    LedgerId = customerLedgerId,
                    DebitAmount = 0,
                    CreditAmount = amount,
                    TransactionTypeValue = LmsCommonConstants.TransactionType.CreditMemo,
                    Narration = string.Format(creditNarrationTemplate, CustomerInfo.CustomerNo,creditMemo.CreditMemoRefNo),
                    Attributes = attributes
                }
            };

            var request = new LedgerEntryRequest
            {
                SourceTypeValue = LmsCommonConstants.SourceType.CreditMemoCancelled,
                SourceId = creditMemo.Id,
                SourceRefNo = creditMemo.CreditMemoRefNo,
                EffectiveDate = DateOnly.FromDateTime(DateTime.UtcNow),
                CurrencyValue = creditMemo.CurrencyValue,
                TransactionNarration = string.Format(narrationTemplate, creditMemo.CreditMemoRefNo),
                Details = details
            };

            await _ledgerWrapper.PostLedgerTransactionMulti(request);
        }

        private async Task<List<ConfigMetaData>> GetConfigMetaDataAsync(string transactionType)
        {
            var metaData = await _FinanceUow.ConfigMetaDataRepo
                .GetConfigMetadatasByIdAndConstant(LmsCommonConstants.TransactionType.AccountsTransactionId, transactionType);

            if (metaData == null || metaData.Count == 0)
                throw new BusinessException("Post Transaction base configurations are missing. Please contact the administrator.");

            return metaData;
        }

        private string GetRequiredMeta(List<ConfigMetaData> metaDataList, string key) =>
           metaDataList.FirstOrDefault(x => x.MetaDataName == key)?.MetaDataValue ??
           throw new BusinessException($"Configuration for '{key}' is missing. Please contact the administrator.");

        private async Task<long> GetLedgerIdByCodeAsync(string code)
        {
            var ledgerId = await _FinanceUow.AccLedgerRepo.Query(x => x.CodeName == code).Select(x => x.Id).FirstOrDefaultAsync();
            if (ledgerId <= 0)
                throw new BusinessException($"Ledger for code '{code}' is missing. Please contact the administrator.");
            return ledgerId;
        }

        private async Task<List<ConfigValue>> GetConfigValuesAsync(string transactionType)
        {
            var configValues = await _FinanceUow.ConfigValueRepo
                .GetAllConfigValuesByConfigIdAndMetadataNameAndValue(
                    LmsCommonConstants.Attribute.Id,
                    LmsCommonConstants.Attribute.TransactionType,
                    transactionType);

            if (configValues == null || configValues.Count == 0)
                throw new BusinessException("Post Transaction base Attribute configurations are missing. Please contact the administrator.");

            return configValues;
        }

        private string GetRequiredConfigDescription(List<ConfigValue> configValues, string key)
            => configValues.FirstOrDefault(x => x.ConfigConstant == key)?.Description ??
            throw new BusinessException($"Configuration for '{key}' is missing. Please contact the administrator.");

        #endregion

        public async Task<NotesSection> GetAllCreditMemoNotesById(long creditMemoId)
        {
            var response = await _FinanceUow.CreditMemoNotesRepo.GetAllCreditMemoNotesById(creditMemoId);
            response.Msg = new AppMessage();
            response.Msg.InfoMessage = _mapper.Map<uMessageDto>(await _FinanceUow.MessageRepo.GetMessageByNo(3565, "Notes History"));
            return response;
        }

        #endregion

        #region Credit Memo Status History
        public async Task<StatusHistorySection> GetAllCreditMemoStatusHistoryById(long creditMemoId)
        {
            var response = await _FinanceUow.CreditMemoStatusHistoryRepo.GetAllCreditMemoStatusHistoryById(creditMemoId);
            response.Msg = new AppMessage();
            response.Msg.InfoMessage = _mapper.Map<uMessageDto>(await _FinanceUow.MessageRepo.GetMessageByNo(902, "Status History"));
            return response;
        }
        #endregion

        #region Credit Memo Email History
        public async Task<EmailHistorySection> GetAllCreditMemoEmailHistoryById(long creditMemoId)
        {
            var response = await _FinanceUow.CreditMemoEmailHistoryRepo.GetAllCreditMemoEmailHistoryById(creditMemoId);
            response.Msg = new AppMessage();
            response.Msg.InfoMessage = _mapper.Map<uMessageDto>(await _FinanceUow.MessageRepo.GetMessageByNo(902, "Email History"));
            return response;
        }
        #endregion


        #region GetAllRemittanceByCustomerRefNo
        public virtual async Task<List<RemittanceCreditMemo>> GetAllRemittanceByCustomerRefNo(string CustomerRefNo, long CustomerId)
        {
            if (string.IsNullOrEmpty(CustomerRefNo))
                throw new BusinessException(await _FinanceUow.MessageRepo.GetMessageByNo(2, "Customer No"), HttpStatusCode.BadRequest);

            if (CustomerId == 0)
                throw new BusinessException(await _FinanceUow.MessageRepo.GetMessageByNo(2, "Customer Id"), HttpStatusCode.BadRequest);

            var response = (await _FinanceUow.CreditMemoRepo.GetRemittanceDetailBasedOnCustomer(CustomerId, CustomerRefNo));
            if (response == null || response.Count == 0)
            {
                return new List<RemittanceCreditMemo>();
            }

            List<long> remittanceIds = response?.Select(x => x.RemittanceId ?? 0).ToList();

            var items = await _ReceiptService.GetRemittancesAvailableAmountsAsync(remittanceIds);

            foreach (var item in response)
            {
                var remittance = items.FirstOrDefault(x => x.Item1 == item.RemittanceId);
                item.RemittanceAvailableAmount = remittance.Item2;
            }
            return response.Where(x => x.RemittanceAvailableAmount > 0).ToList();
        }
        #endregion

    }
}
