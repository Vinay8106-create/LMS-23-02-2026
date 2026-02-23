using AutoMapper;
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
using LoanMasterModule.Domain;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Net;
using System.Threading.Tasks;

namespace LoanMasterModule.Application
{
    public class LoanMasterDraftService : ILoanMasterDraftService
    {
        #region Private Members and Constructor
        private readonly IMapper _mapper;
        private readonly ILoanMasterDraftUow _iLoanMasterDraftUow;
        private readonly BaseRequestProfile _userProfile;
        private readonly IWorkFlowWrapper _workflowWrapper;
        private readonly IS2SLogic _s2SLogic;

        public LoanMasterDraftService(IMapper mapper, ILoanMasterDraftUow iLoanMasterDraftUow, BaseRequestProfile userProfile, IWorkFlowWrapper workflowWrapper, IS2SLogic S2SLogic)
        {
            _mapper = mapper;
            _iLoanMasterDraftUow = iLoanMasterDraftUow;
            _userProfile = userProfile;
            _workflowWrapper = workflowWrapper;
            _s2SLogic = S2SLogic;
        }
        #endregion

        #region Loan Master Draft Initial Data and Search
        public virtual async Task<DDLData> GetLoanMasterDraftInitialData()
        {
            Dictionary<int, string> _keyValueMapping = new Dictionary<int, string>
            {
                    { LoanMasterConstants.LoanMasterDraft.DraftStatusId,"DDLDraftStatus" },
                    { LoanMasterConstants.LoanMasterDraft.LoanMasterStatusId, "DDLLoanMasterStatus" },
                    { LoanMasterConstants.LoanMasterDraft.LoanTypeId, "DDLLoanType" },
                    { LoanMasterConstants.LoanMasterDraft.ApplicationTypeId, "DDLApplicationType" },
                    { LoanMasterConstants.LoanMasterDraft.InterestCalculationTypeId, "DDLInterestCalculationType" },
                    { LoanMasterConstants.LoanMasterDraft.ApplicationSubTypeId, "DDLApplicationSubType" },
                    { LoanMasterConstants.LoanMasterDraft.FeeCategoryId, "DDLFeeCategory" },
                    { LoanMasterConstants.LoanMasterDraft.FrequencyTypeId, "DDLFrequencyType" },
                    { LoanMasterConstants.LoanMasterDraft.DocumentTypeId, "DDLDocumentType" },
                    { LoanMasterConstants.LoanMasterDraft.CheckListId, "DDLCheckList" },
                    { LoanMasterConstants.LoanMasterDraft.BranchId, "DDLBranch" },
                    { LoanMasterConstants.LoanMasterDraft.MemberTypeId, "DDLMemberType" },
                    { LoanMasterConstants.LoanMasterDraft.AmountTypeId, "DDLAmountType" },

            };
            return new DDLData { data = await _iLoanMasterDraftUow.ConfigValueRepo.LoadConfigDDLs(_keyValueMapping) };
        }

        public virtual async Task<LoanMasterDraftSearch> GetLoanMasterDraftSearch()
        {
            return new LoanMasterDraftSearch();
        }

        public virtual async Task<SearchResult<LoanMasterDraftSearchResults>> SearchLoanMasterDraft(LoanMasterDraftSearch request)
        {
            ArgumentNullException.ThrowIfNull(request, nameof(request));

            if (string.IsNullOrEmpty(request.OrderByColumnName))
            {
                request.OrderByColumnName = nameof(LoanMasterDraftSearchResults.Id);
            }
            var result = await _iLoanMasterDraftUow.LoanMasterDraftSearchRepo.SearchAsync(request);
            if (result != null)
            {
                result.Msg ??= new AppMessage();

                result.Msg.InfoMessage = result.TotalCount > 0
                    ? _mapper.Map(await _iLoanMasterDraftUow.MessageRepo.GetMessageByNo(4, result.TotalCount), result.Msg.InfoMessage)
                    : _mapper.Map(await _iLoanMasterDraftUow.MessageRepo.GetMessageByNo(3), result.Msg.InfoMessage);
                return result;
            }
            return new SearchResult<LoanMasterDraftSearchResults>();
        }
        #endregion

        #region Loan Master Draft

        public virtual async Task<LoanMasterDraftDto> CreateLoanMasterDraft()
        {
            return _mapper.Map<LoanMasterDraftDto>(new LoanMasterDraft());
        }

        public virtual async Task<stringDto> GetLoanCodeByLoanType(string loanType)
        {
            stringDto stringData = new stringDto();
            List<ConfigMetaData> listConfigMetaData = await _iLoanMasterDraftUow.ConfigMetaDataRepo.GetConfigMetadatasByIdAndConstant(LoanMasterConstants.LoanMasterDraft.LoanTypeId, loanType);
            if (listConfigMetaData != null && listConfigMetaData.Count > 0)
            {
                ConfigMetaData loanCodeMetaData = listConfigMetaData.Where(x => x.MetaDataName == LoanMasterConstants.LoanMasterDraft.LoanCode).FirstOrDefault();
                stringData.Data = loanCodeMetaData.MetaDataValue;
                return stringData;
            }
            else
                return stringData;
        }

        public virtual async Task<LoanMasterDraftDto> SaveLoanMasterDraft(LoanMasterDraftDto request)
        {
            var id = request.Id;
            if (request == null) throw new ArgumentNullException(nameof(request));
            var loanMasterDraft = _mapper.Map<LoanMasterDraft>(request);
            await ValidateMandatoryFields(loanMasterDraft);
            await IsUserValidToCreate(loanMasterDraft);
            loanMasterDraft = loanMasterDraft.Id > 0 ? await UpdateLoanMasterDraftAsync(loanMasterDraft) : await InsertLoanMasterDraft(loanMasterDraft);
            await _iLoanMasterDraftUow.SaveChangesAsync();
            if (id == 0)
            {
                await InitiateLoanMasterDraftWorkflow(loanMasterDraft);
            }
            return _mapper.Map<LoanMasterDraftDto>(loanMasterDraft);
        }

        private async Task ValidateMandatoryFields(LoanMasterDraft request)
        {
            await AddErrorIf(() => string.IsNullOrWhiteSpace(request.LoanCode), "Loan Code");
            await AddErrorIf(() => string.IsNullOrWhiteSpace(request.LoanTypeValue), "Loan Type");
            await AddErrorIf(() => string.IsNullOrWhiteSpace(Convert.ToString(request.EffectiveDate)), "Effective Date");

            async Task AddErrorIf(Func<bool> condition, string fieldName)
            {
                if (condition())
                    request.errorMsgList.Add(await _iLoanMasterDraftUow.MessageRepo.GetMessageByNo(2, fieldName));
            }

            if (request.HasError)
                throw new BusinessException(request.errorMsgList.Select(x => x.Msg).ToList(), HttpStatusCode.BadRequest);
        }

        private async Task IsUserValidToCreate(LoanMasterDraft request)
        {
            var user = await _iLoanMasterDraftUow.LoanMasterDraftRepo.GetLoggedInUserInformation(_userProfile.CurrentUser);
            if (!await _s2SLogic.Admin.ValidateUserInConfiguredGroup(LoanMasterConstants.LoanMasterDraft.DraftStatusId, request.DraftStatusValue, LoanMasterConstants.LoanMasterDraft.AssignedTo, user.Id))
                throw new BusinessException(await _iLoanMasterDraftUow.MessageRepo.GetMessageByNo(1001), HttpStatusCode.BadRequest);
        }

        public async Task InitiateLoanMasterDraftWorkflow(LoanMasterDraft request)
        {
            var workflowParams = new WorkflowParams
            {
                ProcessTypeId = WorkflowConstants.ProcessType.Id,
                ProcessTypeValue = LoanMasterConstants.LoanMasterDraft.LoanMasterDraftWorkFlow,
                ProcessRefId = request.Id,
                SourceRefNo = request.LoanCode,
                AssignToInitiator = CommonConstants.True,
                AssignByWorkLoad = CommonConstants.True
            };
            var workflow = await _workflowWrapper.InitiateWorkflow(workflowParams);
            if (workflow == null) return;
            await SetLoanMasterDraftChilds(workflow, request.Id);
        }

        private async Task SetLoanMasterDraftChilds(Workflows workflow, long Id)
        {
            var loanMasterDraft = await _iLoanMasterDraftUow.LoanMasterDraftRepo.GetByIdAsync(Id, true);
            if (loanMasterDraft == null) return;
            await InsertLoanMasterDraftAssignOfficerHistory(loanMasterDraft, GetLatestAssignedOfficerHistory(workflow));
            InsertLoanMasterDraftEmailHistory(loanMasterDraft, GetLatestEmailHistory(workflow));
            await InsertLoanMasterDraftStatusHistory(loanMasterDraft);
            await _iLoanMasterDraftUow.SaveChangesAsync();
        }

        private async Task InsertLoanMasterDraftAssignOfficerHistory(LoanMasterDraft loanMasterDraft, WorkflowElementStepAssignedHistory? workflowElementStepAssignedHistory)
        {
            var user = await _iLoanMasterDraftUow.LoanMasterDraftRepo.GetLoggedInUserInformation(_userProfile.CurrentUser);

            if (workflowElementStepAssignedHistory is not null)
            {
                var loanMasterDraftAssignedOfficer = new LoanMasterDraftAssignedOfficer
                {
                    AssignedToTheOfficer = workflowElementStepAssignedHistory.AssignedTo,
                    StatusId = loanMasterDraft.DraftStatusId,
                    StatusValue = loanMasterDraft.DraftStatusValue ?? string.Empty,
                    AssignedByTheOfficer = _userProfile.CurrentUser,
                    AssignedDate = workflowElementStepAssignedHistory.AssignedDatetime,
                    BranchId = user.BranchId,
                    BranchValue = user.BranchValue
                };

                loanMasterDraft.LoanMasterDraftAssignedOfficers ??= [];
                loanMasterDraft.LoanMasterDraftAssignedOfficers.Add(loanMasterDraftAssignedOfficer);
            }
        }

        private WorkflowElementStepAssignedHistory? GetLatestAssignedOfficerHistory(Workflows entity)
        {
            var lastWorkflowElementStep = entity.WorkflowElementSteps.OrderByDescending(x => x.Id).FirstOrDefault();
            if (lastWorkflowElementStep?.WorkflowElementStepAssignedHistories?.Count > 0)
            {
                return GetLatestAssignedOfficerHistory(lastWorkflowElementStep);
            }
            return default;
        }

        private void InsertLoanMasterDraftEmailHistory(LoanMasterDraft loanMasterDraft, WorkflowElementStepEmailHistory? workflowElementStepEmailHistory)
        {
            if (workflowElementStepEmailHistory is not null)
            {
                LoanMasterDraftEmailHistory loanMasterDraftEmailHistory = new LoanMasterDraftEmailHistory();
                loanMasterDraftEmailHistory.CommunicationTrackingId = workflowElementStepEmailHistory.CommunicationTrackingId;
                loanMasterDraftEmailHistory.SentBy = _userProfile.CurrentUser;
                loanMasterDraftEmailHistory.SentDate = workflowElementStepEmailHistory.SentDate ?? DateTime.UtcNow;
                loanMasterDraft.LoanMasterDraftEmailHistories ??= [];
                loanMasterDraft.LoanMasterDraftEmailHistories.Add(loanMasterDraftEmailHistory);
            }
        }

        private WorkflowElementStepEmailHistory? GetLatestEmailHistory(Workflows entity)
        {
            var lastWorkflowElementStep = entity.WorkflowElementSteps.OrderByDescending(x => x.Id).FirstOrDefault();
            if (lastWorkflowElementStep == null || lastWorkflowElementStep.WorkflowElementStepEmailHistories == null) return null;
            return lastWorkflowElementStep.WorkflowElementStepEmailHistories.OrderByDescending(x => x.Id).FirstOrDefault();
        }

        private async Task<LoanMasterDraft> UpdateLoanMasterDraftAsync(LoanMasterDraft loanMasterDraft)
        {
            var LoanMasterDraftDto = _mapper.Map<LoanMasterDraftDto>(loanMasterDraft);
            LoanMasterDraft loanMaster = await _iLoanMasterDraftUow.LoanMasterDraftRepo.GetLoanMasterDraftById(loanMasterDraft.Id, true);
            if (loanMasterDraft != null)
            {
                _mapper.Map(LoanMasterDraftDto, loanMaster);
                await _iLoanMasterDraftUow.LoanMasterDraftRepo.UpdateLoanMasterDraft(loanMaster);
            }
            return loanMaster;
        }

        public async Task<LoanMasterDraft> InsertLoanMasterDraft(LoanMasterDraft loanMasterDraft)
        {
            await _iLoanMasterDraftUow.LoanMasterDraftRepo.InsertLoanMasterDraft(loanMasterDraft);
            return loanMasterDraft;
        }

        public async Task InsertLoanMasterDraftStatusHistory(LoanMasterDraft loanMasterDraft)
        {
            bool statusHistory = false;
            if (loanMasterDraft.Id > 0)
            {
                var existingRecord = await _iLoanMasterDraftUow.LoanMasterDraftRepo.GetLoanMasterDraftById(loanMasterDraft.Id, true);
                if (existingRecord != null || !string.Equals(existingRecord.DraftStatusValue, loanMasterDraft.DraftStatusValue))
                    statusHistory = true;
            }
            else
                statusHistory = true;
            if (statusHistory)
            {
                LoanMasterDraftStatusHistory loanMasterDraftStatusHistory = new LoanMasterDraftStatusHistory();
                loanMasterDraftStatusHistory.ChangedDate = DateTime.UtcNow;
                loanMasterDraftStatusHistory.StatusValue = loanMasterDraft.DraftStatusValue ?? string.Empty;
                loanMasterDraftStatusHistory.ChangedBy = _userProfile.CurrentUser;
                loanMasterDraft.LoanMasterDraftStatusHistories ??= new Collection<LoanMasterDraftStatusHistory>();
                loanMasterDraft.LoanMasterDraftStatusHistories.Add(loanMasterDraftStatusHistory);
            }
        }

        public async Task<LoanMasterDraftDto> OpenLoanMasterDraft(long loanMasterDraftId)
        {
            if (loanMasterDraftId <= 0)
                throw new BusinessException("Id is Invalid");
            return _mapper.Map<LoanMasterDraftDto>(await _iLoanMasterDraftUow.LoanMasterDraftRepo.GetLoanMasterDraftById(loanMasterDraftId, false));
        }
        #endregion

        #region Loan Master Draft Detail

        public virtual async Task<LoanMasterDraftDetailDto> CreateLoanMasterDraftDetail()
        {
            return _mapper.Map<LoanMasterDraftDetailDto>(new LoanMasterDraftDetail());
        }

        public virtual async Task<LoanMasterDraftDetailDto> SaveLoanMasterDraftDetail(LoanMasterDraftDetailDto request)
        {
            if (request == null) throw new ArgumentNullException(nameof(request));
            var loanMasterDraftDetail = _mapper.Map<LoanMasterDraftDetail>(request);
            await ValidateMandatoryFieldsForDetail(loanMasterDraftDetail);
            loanMasterDraftDetail = loanMasterDraftDetail.Id > 0 ? await UpdateLoanMasterDraftDetail(loanMasterDraftDetail) : await InsertLoanMasterDraftDetail(loanMasterDraftDetail);
            await _iLoanMasterDraftUow.SaveChangesAsync();
            return _mapper.Map<LoanMasterDraftDetailDto>(loanMasterDraftDetail);
        }

        private async Task ValidateMandatoryFieldsForDetail(LoanMasterDraftDetail request)
        {
            var loanMasterDraft = await _iLoanMasterDraftUow.LoanMasterDraftRepo.GetLoanMasterDraftById(request.LoanMasterDraftId, false) ?? throw new BusinessException("Id not found");
            await AddErrorIf(() => request.FixedLoanAmount > 0 && loanMasterDraft.LoanTypeValue == LoanMasterConstants.LoanMasterDraft.QuickLoan, "Quick Loan type entered only Min or Max loan amount");
            await AddErrorIf(() => request.MinLoanAmount > 0 && request.MaxLoanAmount == 0, "Maximum Loan Amount should be provided since minimum loan amount is entered");
            await AddErrorIf(() => request.MaxLoanAmount > 0 && request.MinLoanAmount == 0, "Minimum loan amount should be provided since to entered Maximum loan amount");
            await AddErrorIf(() => request.MinLoanAmount > request.MaxLoanAmount, "Minimum Loan Amount should not be greater than Maximum Loan Amount");
            await AddErrorIf(() => request.MinLoanAmount > 0 && request.MaxLoanAmount > 0 && request.FixedLoanAmount > 0, "Either entered only fixed or min and max loan amount");
            await AddErrorIf(() => request.MinLoanAmount == 0 && request.MaxLoanAmount == 0 && request.FixedLoanAmount == 0, "Either entered only fixed or min and max loan amount");
            await AddErrorIf(() => request.MinInterestRate > 0 && request.MaxInterestRate == 0, "Maximum interest rate should be provided since to entered minimum interest rate");
            await AddErrorIf(() => request.MaxInterestRate > 0 && request.MinInterestRate == 0, "Minimum interest rate should be provided since to entered Maximum interest rate");
            await AddErrorIf(() => request.MaxInterestRate > 100, "Maximum Interest rate should not be greater than 100 %");
            await AddErrorIf(() => request.MinInterestRate > 100, "Minimum Interest rate should not be greater than 100 %");
            await AddErrorIf(() => request.MinInterestRate > request.MaxInterestRate, "Minimum Interest rate should not be greater than Maximum Interest rate");
            await AddErrorIf(() => request.MinInterestRate > 0 && request.MaxInterestRate > 0 && request.FixedInterestRate > 0, "Either entered only fixed or min and max interest rate");
            await AddErrorIf(() => loanMasterDraft.LoanTypeValue != LoanMasterConstants.LoanMasterDraft.SESSLoan && request.MinInterestRate == 0 && request.MaxInterestRate == 0 && request.FixedInterestRate == 0, "Either entered only fixed or min and max interest rate");
            bool hasMoratorium = request.MoratoriaumPeriodInDays > 0 || request.MoratoriaumPeriodInMonth > 0 || request.MoratoriaumPeriodInYear > 0;
            await AddErrorIf(() => loanMasterDraft.LoanTypeValue == LoanMasterConstants.LoanMasterDraft.EducationLoan && !hasMoratorium, "Moratorium Period should be mandatory for education type");
            await AddErrorIf(() => loanMasterDraft.LoanTypeValue == LoanMasterConstants.LoanMasterDraft.SESSLoan && !hasMoratorium, "Moratorium Period should be mandatory for Sess type");
            await AddErrorIf(() => loanMasterDraft.LoanTypeValue != LoanMasterConstants.LoanMasterDraft.EducationLoan && loanMasterDraft.LoanTypeValue != LoanMasterConstants.LoanMasterDraft.SESSLoan && hasMoratorium, "Moratorium Period is only applicable for Sess Loan or Education Loan");
            await AddErrorIf(() => loanMasterDraft.LoanTypeValue == LoanMasterConstants.LoanMasterDraft.Covid_19HardshipLoan && request.FixedInterestRate != 6, "Interest Rate for Covid-19 Hardship Loan Type should be exactly 6% only");
            await AddErrorIf(() => loanMasterDraft.LoanTypeValue == LoanMasterConstants.LoanMasterDraft.Covid_19HardshipLoan && (request.MinLoanAmount < 1 || request.MaxLoanAmount > 50000), "Loan Amount for Covid-19 Hardship Loan Type should be from 1 to 50,000 only");
            await AddErrorIf(() => loanMasterDraft.LoanTypeValue == LoanMasterConstants.LoanMasterDraft.DisasterRecoveryLoan && request.FixedInterestRate != 6, "Interest Rate for Disaster Recovery Loan Type should be exactly 6% only");
            await AddErrorIf(() => loanMasterDraft.LoanTypeValue == LoanMasterConstants.LoanMasterDraft.DisasterRecoveryLoan && (request.MinLoanAmount < 1 || request.MaxLoanAmount > 50000), "Loan Amount for Disaster Recovery Loan Type should be from 1 to 50,000 only");
            async Task AddErrorIf(Func<bool> condition, string fieldName)
            {
                if (condition())
                {
                    request.errorMsgList.Add(await _iLoanMasterDraftUow.MessageRepo.GetMessageByNo(2, fieldName));
                }
            }
            if (request.HasError)
                throw new BusinessException(request.errorMsgList.Select(x => x.Msg).ToList(), HttpStatusCode.BadRequest);
        }

        public async Task<LoanMasterDraftDetail> InsertLoanMasterDraftDetail(LoanMasterDraftDetail loanMasterDraftDetail)
        {
            await _iLoanMasterDraftUow.LoanMasterDraftDetailRepo.AddAsync(loanMasterDraftDetail);
            return loanMasterDraftDetail;
        }

        public async Task<LoanMasterDraftDetail> UpdateLoanMasterDraftDetail(LoanMasterDraftDetail loanMasterDraftDetail)
        {
            return _mapper.Map(loanMasterDraftDetail, await _iLoanMasterDraftUow.LoanMasterDraftDetailRepo.GetLoanMasterDraftDetailById(loanMasterDraftDetail.Id, true));
        }

        public async Task<LoanMasterDraftDetailDto> OpenLoanMasterDraftDetail(long loanMasterDraftDetailId)
        {
            if (loanMasterDraftDetailId <= 0)
                throw new BusinessException("Id is Invalid");
            return _mapper.Map<LoanMasterDraftDetailDto>(await _iLoanMasterDraftUow.LoanMasterDraftDetailRepo.GetLoanMasterDraftDetailById(loanMasterDraftDetailId));
        }

        public async Task<SuccessResponse> DeleteLoanMasterDraftDetail(long loanMasterDraftDetailId)
        {
            SuccessResponse successResponse = new SuccessResponse();
            if (loanMasterDraftDetailId <= 0)
            {
                successResponse.IsDeleted = false;
            }
            var loanMasterDraftDetail = await _iLoanMasterDraftUow.LoanMasterDraftDetailRepo.GetLoanMasterDraftDetailById(loanMasterDraftDetailId, true);
            if (loanMasterDraftDetail != null && loanMasterDraftDetail.Id > 0)
            {
                await _iLoanMasterDraftUow.BeginTransactionAsync();
                _iLoanMasterDraftUow.LoanMasterDraftDetailRepo.Delete(loanMasterDraftDetail);
                await _iLoanMasterDraftUow.SaveChangesAsync();
                successResponse.IsDeleted = true;
                successResponse.Msg.InfoMessage = _mapper.Map<uMessageDto>(await _iLoanMasterDraftUow.MessageRepo.GetMessageByNo(1002));
                successResponse.Msg.InfoMessage.Msg = string.Format(successResponse.Msg.InfoMessage.Msg, "Deleted Sucessfully");
                await _iLoanMasterDraftUow.CommitTransactionAsync();
                return successResponse;
            }
            else
            {
                successResponse.IsDeleted = false;
                successResponse.Msg.ErrorMessage ??= new List<uMessageDto>();
                var message = (await _iLoanMasterDraftUow.MessageRepo.GetMessageByNo(2038));
                throw new BusinessException(message.Msg, HttpStatusCode.BadRequest);
            }
        }

        public async Task<LoanMasterDraftDetailSectionDto> LoadLoanMasterDraftDetail(long loanMasterDraftDetailId)
        {
            return await _iLoanMasterDraftUow.LoanMasterDraftDetailRepo.GetAllLoanMasterDraftDetailById(loanMasterDraftDetailId);
        }

        #endregion

        #region Loan Master Fee Draft

        public virtual async Task<LoanMasterFeeDraftDto> CreateLoanMasterFeeDraft()
        {
            return _mapper.Map<LoanMasterFeeDraftDto>(new LoanMasterFeeDraft());
        }

        public virtual async Task<LoanMasterFeeDraftDto> SaveLoanMasterFeeDraft(LoanMasterFeeDraftDto request)
        {
            if (request == null) throw new ArgumentNullException(nameof(request));
            var loanMasterFeeDraft = _mapper.Map<LoanMasterFeeDraft>(request);
            await ValidateDuplicateFeeName(loanMasterFeeDraft);
            var loanMasterFeeDraftResult = loanMasterFeeDraft.Id > 0 ? await UpdateLoanMasterFeeDraft(loanMasterFeeDraft) : await InsertLoanMasterFeeDraft(loanMasterFeeDraft);
            await _iLoanMasterDraftUow.SaveChangesAsync();
            return _mapper.Map<LoanMasterFeeDraftDto>(loanMasterFeeDraftResult);
        }

        private async Task ValidateDuplicateFeeName(LoanMasterFeeDraft request)
        {
            async Task AddErrorIf(Func<bool> condition, int messageNo)
            {
                if (condition())
                {
                    request.errorMsgList.Add(await _iLoanMasterDraftUow.MessageRepo.GetMessageByNo(messageNo));
                }
            }

            await AddErrorIf(() => request.FeeAmount <= 0 && request.FeePercentage <= 0, 1005);

            if (string.IsNullOrWhiteSpace(request.FeeCategoryValue)
                                    && string.IsNullOrWhiteSpace(request.LoanApplicationSubTypeValue)
                                    && string.IsNullOrWhiteSpace(request.LoanApplicationTypeValue)
                                    && request.LoanMasterDraftId > 0)
            {
                return;
            }

            var query = _iLoanMasterDraftUow.LoanMasterFeeDraftRepo.Query(x => x.Id != request.Id
                                    && x.LoanMasterDraftId == request.LoanMasterDraftId
                                    && x.LoanApplicationTypeValue == request.LoanApplicationTypeValue
                                    && x.FeeCategoryValue == request.FeeCategoryValue
                                    && x.LoanApplicationSubTypeValue == request.LoanApplicationSubTypeValue);

            if (!string.IsNullOrWhiteSpace(request.MemberTypeValue))
            {
                query = query.Where(x => x.MemberTypeValue == request.MemberTypeValue);
            }

            bool isDuplicate = await query.AnyAsync();

            await AddErrorIf(() => isDuplicate, 1004);
            if (request.HasError)
            {
                throw new BusinessException(request.errorMsgList.Select(x => x.Msg).ToList(), HttpStatusCode.BadRequest);
            }
        }

        public async Task<LoanMasterFeeDraft> InsertLoanMasterFeeDraft(LoanMasterFeeDraft request)
        {
            await _iLoanMasterDraftUow.LoanMasterFeeDraftRepo.AddAsync(request);
            return request;
        }

        public async Task<LoanMasterFeeDraft> UpdateLoanMasterFeeDraft(LoanMasterFeeDraft request)
        {
            return _mapper.Map(request, await _iLoanMasterDraftUow.LoanMasterFeeDraftRepo.GetLoanMasterFeeDraftById(request.Id, true));
        }

        public async Task<SuccessResponse> DeleteLoanMasterFeeDraft(long loanMasterFeeDraftId)
        {
            SuccessResponse successResponse = new SuccessResponse();
            if (loanMasterFeeDraftId <= 0)
            {
                successResponse.IsDeleted = false;
            }
            var loanMasterFeeDraft = await _iLoanMasterDraftUow.LoanMasterFeeDraftRepo.GetLoanMasterFeeDraftById(loanMasterFeeDraftId, true);
            if (loanMasterFeeDraft != null && loanMasterFeeDraft.Id > 0)
            {
                await _iLoanMasterDraftUow.BeginTransactionAsync();
                _iLoanMasterDraftUow.LoanMasterFeeDraftRepo.Delete(loanMasterFeeDraft);
                await _iLoanMasterDraftUow.SaveChangesAsync();
                successResponse.IsDeleted = true;
                successResponse.Msg.InfoMessage = _mapper.Map<uMessageDto>(await _iLoanMasterDraftUow.MessageRepo.GetMessageByNo(1003));
                successResponse.Msg.InfoMessage.Msg = string.Format(successResponse.Msg.InfoMessage.Msg, "Deleted Successfully");
                await _iLoanMasterDraftUow.CommitTransactionAsync();
                return successResponse;
            }
            else
            {
                successResponse.IsDeleted = false;
                successResponse.Msg.ErrorMessage ??= new List<uMessageDto>();
                var message = (await _iLoanMasterDraftUow.MessageRepo.GetMessageByNo(2038));
                throw new BusinessException(message.Msg, HttpStatusCode.BadRequest);
            }
        }

        public async Task<LoanMasterFeeDraftSectionDto> LoadLoanMasterFeeDraft(long loanMasterDraftId)
        {
            return await _iLoanMasterDraftUow.LoanMasterFeeDraftRepo.GetAllLoanMasterFeeDraftById(loanMasterDraftId);
        }

        public async Task<LoanMasterFeeDraftDto> OpenLoanMasterFeeDraft(long loanMasterFeeDraftId)
        {
            if (loanMasterFeeDraftId <= 0)
                throw new BusinessException("Id is Invalid");
            return _mapper.Map<LoanMasterFeeDraftDto>(await _iLoanMasterDraftUow.LoanMasterFeeDraftRepo.GetLoanMasterFeeDraftById(loanMasterFeeDraftId));
        }
        #endregion

        #region Loan Master Document Draft
        public async Task<LoanMasterDocumentDraftDto> CreateLoanMasterDocumentDraft(string request)
        {
            DDL ddL = new DDL();
            ddL.Key = LoanMasterConstants.LoanMasterDraft.DocumentDDL;
            List<ConfigValue> ListConfigValue = await _iLoanMasterDraftUow.ConfigValueRepo.GetAllConfigValuesByConfigIdAndMetadataNameAndValue(LoanMasterConstants.LoanMasterDraft.DocumentTypeId, LoanMasterConstants.LoanMasterDraft.DocumentForType, request);
            if (ListConfigValue != null && ListConfigValue.Count > 0)
            {
                foreach (var configValue in ListConfigValue)
                {
                    DDLClass ddlClass = new DDLClass();
                    if (configValue != null)
                    {
                        ddlClass.Id = configValue.Id;
                        ddlClass.Constant = configValue.ConfigConstant;
                        ddlClass.Description = configValue.Description;
                    }
                    ddL.Value.Add(ddlClass);
                }
            }
            LoanMasterDocumentDraftDto loanMasterDocumentDraftDto = new LoanMasterDocumentDraftDto
            {
                EffectiveDate = DateTime.UtcNow,
                StatusValue = LoanMasterConstants.LoanMasterDraft.LoanMasterActive,
                DocumentDDL = ddL,
                LoanApplicationSubTypeId = LoanMasterConstants.LoanMasterDraft.ApplicationSubTypeId,
                LoanApplicationTypeId = LoanMasterConstants.LoanMasterDraft.ApplicationTypeId,
                MemberTypeId = LoanMasterConstants.LoanMasterDraft.MemberTypeId,
                DocumentTypeId = LoanMasterConstants.LoanMasterDraft.DocumentTypeId,
            };
            return loanMasterDocumentDraftDto;
        }

        public virtual async Task<LoanMasterDocumentDraftDto> SaveLoanMasterDocumentDraft(LoanMasterDocumentDraftDto request)
        {
            if (request == null) throw new ArgumentNullException(nameof(request));
            var loanMasterDocumentDraft = _mapper.Map<LoanMasterDocumentDraft>(request);
            await ValidateDuplicateDocumentName(loanMasterDocumentDraft);
            var loanMasterDocumentDraftResult = loanMasterDocumentDraft.Id > 0 ? await UpdateLoanMasterDocumentDraft(loanMasterDocumentDraft) : await InsertLoanMasterDocumentDraft(loanMasterDocumentDraft);
            await _iLoanMasterDraftUow.SaveChangesAsync();
            return _mapper.Map<LoanMasterDocumentDraftDto>(loanMasterDocumentDraftResult);
        }

        private async Task ValidateDuplicateDocumentName(LoanMasterDocumentDraft request)
        {
            async Task AddErrorIf(Func<bool> condition)
            {
                if (condition())
                {
                    request.errorMsgList.Add(await _iLoanMasterDraftUow.MessageRepo.GetMessageByNo(1006));
                }
            }

            var query = _iLoanMasterDraftUow.LoanMasterDocumentDraftRepo.Query(x => x.Id != request.Id
                        && x.LoanMasterDraftId == request.LoanMasterDraftId
                        && x.LoanApplicationTypeValue == request.LoanApplicationTypeValue
                        && x.DocumentTypeValue == request.DocumentTypeValue
                        && x.LoanApplicationSubTypeValue == request.LoanApplicationSubTypeValue);

            if (!string.IsNullOrWhiteSpace(request.MemberTypeValue))
            {
                query = query.Where(x => x.MemberTypeValue == request.MemberTypeValue);
            }

            bool isDuplicate = await query.AnyAsync();

            await AddErrorIf(() => isDuplicate);
            if (request.HasError)
            {
                throw new BusinessException(request.errorMsgList.Select(x => x.Msg).ToList(), HttpStatusCode.BadRequest);
            }
        }

        public async Task<LoanMasterDocumentDraft> InsertLoanMasterDocumentDraft(LoanMasterDocumentDraft request)
        {
            await _iLoanMasterDraftUow.LoanMasterDocumentDraftRepo.AddAsync(request);
            return request;
        }

        public async Task<LoanMasterDocumentDraft> UpdateLoanMasterDocumentDraft(LoanMasterDocumentDraft request)
        {
            return _mapper.Map(request, await _iLoanMasterDraftUow.LoanMasterDocumentDraftRepo.GetLoanMasterDocumentDraftById(request.Id, true));
        }

        public async Task<LoanMasterDocumentDraftDto> OpenLoanMasterDocumentDraft(long loanMasterDocumentDraftId)
        {
            if (loanMasterDocumentDraftId <= 0)
                throw new BusinessException("Id is Invalid");
            return _mapper.Map<LoanMasterDocumentDraftDto>(await _iLoanMasterDraftUow.LoanMasterDocumentDraftRepo.GetLoanMasterDocumentDraftById(loanMasterDocumentDraftId));
        }

        public async Task<SuccessResponse> DeleteLoanMasterDocumentDraft(long loanMasterDocumentDraftId)
        {
            SuccessResponse successResponse = new SuccessResponse();
            if (loanMasterDocumentDraftId <= 0)
            {
                successResponse.IsDeleted = false;
            }
            var loanMasterDocumentDraft = await _iLoanMasterDraftUow.LoanMasterDocumentDraftRepo.GetLoanMasterDocumentDraftById(loanMasterDocumentDraftId, true);
            if (loanMasterDocumentDraft != null && loanMasterDocumentDraft.Id > 0)
            {
                await _iLoanMasterDraftUow.BeginTransactionAsync();
                _iLoanMasterDraftUow.LoanMasterDocumentDraftRepo.Delete(loanMasterDocumentDraft);
                await _iLoanMasterDraftUow.SaveChangesAsync();
                successResponse.IsDeleted = true;
                successResponse.Msg.InfoMessage = _mapper.Map<uMessageDto>(await _iLoanMasterDraftUow.MessageRepo.GetMessageByNo(1007));
                successResponse.Msg.InfoMessage.Msg = string.Format(successResponse.Msg.InfoMessage.Msg, "Deleted Successfully");
                await _iLoanMasterDraftUow.CommitTransactionAsync();
                return successResponse;
            }
            else
            {
                successResponse.IsDeleted = false;
                successResponse.Msg.ErrorMessage ??= new List<uMessageDto>();
                var message = (await _iLoanMasterDraftUow.MessageRepo.GetMessageByNo(2038));
                throw new BusinessException(message.Msg, HttpStatusCode.BadRequest);
            }
        }

        public async Task<LoanMasterDocumentDraftSectionDto> LoadLoanMasterDocumentDraft(long loanMasterDraftId)
        {
            return await _iLoanMasterDraftUow.LoanMasterDocumentDraftRepo.GetAllLoanMasterDocumentDraftById(loanMasterDraftId);
        }

        #endregion

        #region Loan Master checklist Draft

        public async Task<LoanMasterCheckListDraftDto> CreateLoanMasterCheckListDraft(string request)
        {
            DDL ddl = new DDL();
            ddl.Key = LoanMasterConstants.LoanMasterDraft.DocumentDDL;
            List<ConfigValue> ListConfigValue = await _iLoanMasterDraftUow.ConfigValueRepo.GetAllConfigValuesByConfigIdAndMetadataNameAndValue(LoanMasterConstants.LoanMasterDraft.CheckListId, LoanMasterConstants.LoanMasterDraft.CheckListForType, request);
            if (ListConfigValue != null && ListConfigValue.Count > 0)
            {
                foreach (var configValue in ListConfigValue)
                {
                    DDLClass ddlClass = new DDLClass();
                    if (configValue != null)
                    {
                        ddlClass.Id = configValue.Id;
                        ddlClass.Constant = configValue.ConfigConstant;
                        ddlClass.Description = configValue.Description;
                    }
                    ddl.Value.Add(ddlClass);
                }
            }
            LoanMasterCheckListDraftDto loanMasterCheckListDraftDto = new LoanMasterCheckListDraftDto
            {
                EffectiveDate = DateTime.UtcNow,
                StatusId = LoanMasterConstants.LoanMasterDraft.LoanMasterStatusId,
                StatusValue = LoanMasterConstants.LoanMasterDraft.LoanMasterActive,
                DocumentDDL = ddl,
                LoanApplicationSubTypeId = LoanMasterConstants.LoanMasterDraft.ApplicationSubTypeId,
                LoanApplicationTypeId = LoanMasterConstants.LoanMasterDraft.ApplicationTypeId,
                MemberTypeId = LoanMasterConstants.LoanMasterDraft.MemberTypeId,
                CheckListId = LoanMasterConstants.LoanMasterDraft.CheckListId,
            };
            return loanMasterCheckListDraftDto;
        }

        public virtual async Task<LoanMasterCheckListDraftDto> SaveLoanMasterCheckListDraft(LoanMasterCheckListDraftDto request)
        {
            if (request == null) throw new ArgumentNullException(nameof(request));
            var loanMasterCheckListDraft = _mapper.Map<LoanMasterCheckListDraft>(request);
            await ValidateLoanCheckListDraft(loanMasterCheckListDraft);
            var loanMasterCheckListDraftResult = loanMasterCheckListDraft.Id > 0 ? await UpdateLoanMasterCheckListDraft(loanMasterCheckListDraft) : await InsertLoanMasterCheckListDraft(loanMasterCheckListDraft);
            await _iLoanMasterDraftUow.SaveChangesAsync();
            return _mapper.Map<LoanMasterCheckListDraftDto>(loanMasterCheckListDraftResult);
        }

        private async Task ValidateLoanCheckListDraft(LoanMasterCheckListDraft request)
        {
            async Task AddErrorIf(Func<bool> condition)
            {
                if (condition())
                {
                    request.errorMsgList.Add(await _iLoanMasterDraftUow.MessageRepo.GetMessageByNo(1006));
                }
            }

            var query = _iLoanMasterDraftUow.LoanMasterCheckListDraftRepo.Query(x =>
                            x.Id != request.Id
                            && x.LoanMasterDraftId == request.LoanMasterDraftId
                            && x.LoanApplicationTypeValue == request.LoanApplicationTypeValue
                            && x.CheckListValue == request.CheckListValue
                            && x.LoanApplicationSubTypeValue == request.LoanApplicationSubTypeValue);

            if (!string.IsNullOrWhiteSpace(request.MemberTypeValue))
            {
                query = query.Where(x => x.MemberTypeValue == request.MemberTypeValue);
            }

            bool isDuplicate = await query.AnyAsync();

            await AddErrorIf(() => isDuplicate);
            if (request.HasError)
            {
                throw new BusinessException(request.errorMsgList.Select(x => x.Msg).ToList(), HttpStatusCode.BadRequest);
            }
        }

        public async Task<LoanMasterCheckListDraft> InsertLoanMasterCheckListDraft(LoanMasterCheckListDraft request)
        {
            await _iLoanMasterDraftUow.LoanMasterCheckListDraftRepo.AddAsync(request);
            return request;
        }

        public async Task<LoanMasterCheckListDraft> UpdateLoanMasterCheckListDraft(LoanMasterCheckListDraft request)
        {
            return _mapper.Map(request, await _iLoanMasterDraftUow.LoanMasterCheckListDraftRepo.GetLoanMasterCheckListDraftById(request.Id, true));
        }

        public async Task<LoanMasterCheckListDraftDto> OpenLoanMasterCheckListDraft(long loanMasterCheckListDraftId)
        {
            if (loanMasterCheckListDraftId <= 0)
                throw new BusinessException("Id is Invalid");
            return _mapper.Map<LoanMasterCheckListDraftDto>(await _iLoanMasterDraftUow.LoanMasterCheckListDraftRepo.GetLoanMasterCheckListDraftById(loanMasterCheckListDraftId));
        }

        public async Task<SuccessResponse> DeleteLoanMasterCheckListDraft(long loanMasterCheckListDraftId)
        {
            SuccessResponse successResponse = new SuccessResponse();
            if (loanMasterCheckListDraftId <= 0)
            {
                successResponse.IsDeleted = false;
            }
            var loanMasterCheckListDraft = await _iLoanMasterDraftUow.LoanMasterCheckListDraftRepo.GetLoanMasterCheckListDraftById(loanMasterCheckListDraftId, true);
            if (loanMasterCheckListDraft != null && loanMasterCheckListDraft.Id > 0)
            {
                await _iLoanMasterDraftUow.BeginTransactionAsync();
                _iLoanMasterDraftUow.LoanMasterCheckListDraftRepo.Delete(loanMasterCheckListDraft);
                await _iLoanMasterDraftUow.SaveChangesAsync();
                successResponse.IsDeleted = true;
                successResponse.Msg.InfoMessage = _mapper.Map<uMessageDto>(await _iLoanMasterDraftUow.MessageRepo.GetMessageByNo(1008));
                successResponse.Msg.InfoMessage.Msg = string.Format(successResponse.Msg.InfoMessage.Msg, "Deleted Successfully");
                await _iLoanMasterDraftUow.CommitTransactionAsync();
                return successResponse;
            }
            else
            {
                successResponse.IsDeleted = false;
                successResponse.Msg.ErrorMessage ??= new List<uMessageDto>();
                var message = (await _iLoanMasterDraftUow.MessageRepo.GetMessageByNo(2038));
                throw new BusinessException(message.Msg, HttpStatusCode.BadRequest);
            }
        }

        public async Task<LoanMasterCheckListDraftSectionDto> LoadLoanMasterCheckListDraft(long loanMasterDraftId)
        {
            return await _iLoanMasterDraftUow.LoanMasterCheckListDraftRepo.GetAllLoanMasterCheckListDraftById(loanMasterDraftId);
        }

        #endregion

        #region Loan Master Draft Notes

        public async Task<NotesDetail> CreateLoanMasterDraftNotes(long loanMasterDraftId)
        {
            var loanMasterDraft = await _iLoanMasterDraftUow.LoanMasterDraftRepo.GetLoanMasterDraftById(loanMasterDraftId, false);
            if (loanMasterDraft == null) return new NotesDetail();
            DDL ddl = await GetLoanMasterDraftNotesDDL(loanMasterDraft);
            return new NotesDetail()
            {
                StatusId = loanMasterDraft.DraftStatusId,
                StatusValue = loanMasterDraft.DraftStatusValue ?? string.Empty,
                ForeignKey = loanMasterDraft.Id,
                EnteredBy = _userProfile.CurrentUser,
                EnteredDate = DateTime.UtcNow,
                NotesDDL = ddl,
                Message = new AppMessage
                {
                    InfoMessage = new uMessageDto
                    {
                        Msg = string.Empty,
                    }
                }
            };
        }

        public async Task<DDL> GetLoanMasterDraftNotesDDL(LoanMasterDraft loanMasterDraft)
        {
            List<DDLClass> ddlClasses = await _iLoanMasterDraftUow.ConfigValueRepo.ConvertConfigValuesToDDLClass(LoanMasterConstants.LoanMasterDraft.DraftStatusId) ?? new List<DDLClass>();
            if (ddlClasses == null || ddlClasses.Count == 0) return new DDL();
            var newStatus = loanMasterDraft.DraftStatusValue switch
            {
                LoanMasterConstants.LoanMasterDraft.PendingSubmission => new HashSet<string>
                {
                    LoanMasterConstants.LoanMasterDraft.PendingApproval,
                    LoanMasterConstants.LoanMasterDraft.Cancelled
                },
                LoanMasterConstants.LoanMasterDraft.PendingApproval => new HashSet<string>
                {
                    LoanMasterConstants.LoanMasterDraft.Approved,
                    LoanMasterConstants.LoanMasterDraft.Rejected
                },
                LoanMasterConstants.LoanMasterDraft.Rejected => new HashSet<string>
                {
                    LoanMasterConstants.LoanMasterDraft.PendingApproval,
                    LoanMasterConstants.LoanMasterDraft.Cancelled
                },
                LoanMasterConstants.LoanMasterDraft.Cancelled => new HashSet<string>
                {
                    null
                },
                LoanMasterConstants.LoanMasterDraft.Approved => new HashSet<string>
                {
                    null
                },
                _ => null
            };
            if (newStatus is null && newStatus.Count == 0)
            {
                ddlClasses.Clear();
            }
            else if (newStatus is not null)
            {
                ddlClasses.RemoveAll(x => !newStatus.Contains(x.Constant));
            }
            return new DDL
            {
                Key = LoanMasterConstants.LoanMasterDraft.NotesDDL,
                Value = ddlClasses
            };
        }

        public virtual async Task<NotesDetail> SaveLoanMasterDraftNotes(NotesDetail request)
        {

            if (request == null) throw new ArgumentNullException(nameof(request));
            var loanMasterDraft = await _iLoanMasterDraftUow.LoanMasterDraftRepo.GetLoanMasterDraftById(request.ForeignKey, true);
            if (request.ForeignKey == 0 || loanMasterDraft == null)
            {
                var message = await _iLoanMasterDraftUow.MessageRepo.GetMessageByNo(2984);
                throw new BusinessException(message, HttpStatusCode.BadRequest);
            }
            try
            {
                await IsUserValidToChangeStatus(request);
                var notes = _mapper.Map<LoanMasterDraftNotes>(request);
                if (notes == null) return request;
                await _iLoanMasterDraftUow.BeginTransactionAsync();
                var previousStatus = loanMasterDraft.DraftStatusValue;
                notes.LoanMasterDraftId = request.ForeignKey;
                notes.EnteredBy = _userProfile.CurrentUser;
                notes.EnteredDate = DateTime.UtcNow;
                if (loanMasterDraft.DraftStatusValue != notes.StatusValue)
                {
                    loanMasterDraft.DraftStatusValue = notes.StatusValue;
                    await CompleteLoanMasterDraftWorkFlow(loanMasterDraft, notes);
                    if (notes.HasError)
                        throw new BusinessException(notes.errorMsgList.Select(x => x.Msg), HttpStatusCode.BadRequest);
                }
                await SaveLoanMaster(loanMasterDraft);
                await _iLoanMasterDraftUow.LoanMasterDraftNotesRepo.AddAsync(notes);
                await _iLoanMasterDraftUow.SaveChangesAsync();
                await _iLoanMasterDraftUow.CommitTransactionAsync();
                var response = _mapper.Map<NotesDetail>(notes);
                return response;
            }
            catch (Exception ex)
            {
                throw new BusinessException(ex.Message, HttpStatusCode.BadRequest);
            }
        }

        private async Task IsUserValidToChangeStatus(NotesDetail request)
        {
            var user = await _iLoanMasterDraftUow.LoanMasterDraftRepo.GetLoggedInUserInformation(_userProfile.CurrentUser);
            if (!await _s2SLogic.Admin.ValidateUserInConfiguredGroup(LoanMasterConstants.LoanMasterDraft.DraftStatusId, request.StatusValue, LoanMasterConstants.LoanMasterDraft.Group, user.Id))
                throw new BusinessException(await _iLoanMasterDraftUow.MessageRepo.GetMessageByNo(1001), HttpStatusCode.BadRequest);
        }
        public async Task CompleteLoanMasterDraftWorkFlow(LoanMasterDraft loanMasterDraft, LoanMasterDraftNotes notes)
        {
            var workflowParams = new WorkflowParams
            {
                ProcessTypeId = WorkflowConstants.ProcessType.Id,
                ProcessTypeValue = LoanMasterConstants.LoanMasterDraft.LoanMasterDraftWorkFlow,
                ProcessRefId = notes.LoanMasterDraftId,
                SourceRefNo = loanMasterDraft.LoanCode,
                BaseEntity = loanMasterDraft,
            };
            var (currentflowStep, newflowStep) = await _workflowWrapper.CompleteWorkflowStep(workflowParams);
            if (newflowStep == null) return;
            await SetLoanMasterDraftChilds(newflowStep, loanMasterDraft.Id, notes);
        }

        private async Task SetLoanMasterDraftChilds(WorkflowElementStep newflowStep, long Id, LoanMasterDraftNotes notes)
        {
            var loanMaster = await _iLoanMasterDraftUow.LoanMasterDraftRepo.GetByIdAsync(Id, true);
            if (loanMaster == null) return;
            loanMaster.DraftStatusValue = notes.StatusValue;
            await InsertLoanMasterDraftAssignOfficerHistory(loanMaster, GetLatestAssignedOfficerHistory(newflowStep));
            InsertLoanMasterDraftEmailHistory(loanMaster, GetLatestEmailHistory(newflowStep));
            await InsertLoanMasterDraftStatusHistory(loanMaster);
        }

        private WorkflowElementStepAssignedHistory? GetLatestAssignedOfficerHistory(WorkflowElementStep workflowElementStep)
        {
            if (workflowElementStep == null || workflowElementStep.WorkflowElementStepAssignedHistories == null) return null;
            return workflowElementStep.WorkflowElementStepAssignedHistories.OrderByDescending(x => x.Id).FirstOrDefault();
        }
        private WorkflowElementStepEmailHistory? GetLatestEmailHistory(WorkflowElementStep workflowElementStep)
        {
            if (workflowElementStep == null || workflowElementStep.WorkflowElementStepEmailHistories == null) return null;
            return workflowElementStep.WorkflowElementStepEmailHistories.OrderByDescending(x => x.Id).FirstOrDefault();
        }

        private async Task SaveLoanMaster(LoanMasterDraft loanMasterDraft)
        {
            if (loanMasterDraft.DraftStatusValue == LoanMasterConstants.LoanMasterDraft.Approved)
            {
                LoanMaster loanMaster = SetLoanMasterChild(loanMasterDraft);
                await _iLoanMasterDraftUow.LoanMasterRepo.SaveLoanMasterWithChilds(loanMaster);
            }
        }

        private LoanMaster SetLoanMasterChild(LoanMasterDraft loanMasterDraft)
        {
            LoanMaster loanMaster = new LoanMaster(loanMasterDraft);
            loanMaster.LoanMasterCheckLists ??= new Collection<LoanMasterCheckList>();
            loanMaster.LoanMasterDocuments ??= new Collection<LoanMasterDocument>();
            loanMaster.LoanMasterDetails ??= new Collection<LoanMasterDetail>();
            loanMaster.LoanMasterFees ??= new Collection<LoanMasterFee>();
            loanMaster.LoanMasterAmountTypes ??= new Collection<LoanMasterAmountType>();

            foreach (var loanMasterCheckListDraft in loanMasterDraft.LoanMasterCheckListDrafts)
            {
                loanMaster.LoanMasterCheckLists.Add(new LoanMasterCheckList(loanMasterCheckListDraft));
            }
            foreach (var loanMasterDocumentDraft in loanMasterDraft.LoanMasterDocumentDrafts)
            {
                loanMaster.LoanMasterDocuments.Add(new LoanMasterDocument(loanMasterDocumentDraft));
            }
            foreach (var loanMasterDraftDetail in loanMasterDraft.LoanMasterDraftDetails)
            {
                loanMaster.LoanMasterDetails.Add(new LoanMasterDetail(loanMasterDraftDetail));
            }
            foreach (var loanMasterFeeDraft in loanMasterDraft.LoanMasterFeeDrafts)
            {
                loanMaster.LoanMasterFees.Add(new LoanMasterFee(loanMasterFeeDraft));
            }
            foreach (var loanMasterAmountTypeDraft in loanMasterDraft.LoanMasterAmountTypeDrafts)
            {
                loanMaster.LoanMasterAmountTypes.Add(new LoanMasterAmountType(loanMasterAmountTypeDraft));
            }
            return loanMaster;
        }

        public async Task<NotesDetailSectionDto> LoadLoanMasterDraftNotes(long loanMasterDraftId)
        {
            return await _iLoanMasterDraftUow.LoanMasterDraftNotesRepo.GetAllLoanMasterDraftNotesById(loanMasterDraftId);
        }

        #endregion

        #region Loan Master Draft Status History

        public async Task<StatusHistorySectionDto> LoadLoanMasterDraftStatusHistory(long loanMasterDraftId)
        {
            return await _iLoanMasterDraftUow.LoanMasterDraftStatusHistoryRepo.GetAllLoanMasterDraftStatusHistoryById(loanMasterDraftId);
        }
        #endregion

        #region Loan Master Draft Assigned officer Status History

        public async Task<AssignedOfficerSectionDto> LoadLoanMasterDraftAssignedOfficer(long loanMasterDraftId)
        {
            return await _iLoanMasterDraftUow.LoanMasterDraftAssignedOfficerRepo.GetAllLoanMasterDraftAssignedOfficerById(loanMasterDraftId);
        }
        #endregion

        #region Loan Master Amount Type Draft

        public virtual async Task<LoanMasterAmountTypeDraftDto> CreateLoanMasterAmountTypeDraft()
        {
            return _mapper.Map<LoanMasterAmountTypeDraftDto>(new LoanMasterAmountTypeDraft());
        }

        public virtual async Task<LoanMasterAmountTypeDraftDto> SaveLoanMasterAmountTypeDraft(LoanMasterAmountTypeDraftDto request)
        {
            if (request == null) throw new ArgumentNullException(nameof(request));
            var loanMasterAmountTypeDraft = _mapper.Map<LoanMasterAmountTypeDraft>(request);
            var loanMasterAmountTypeDraftResult = loanMasterAmountTypeDraft.Id > 0 ? await UpdateLoanMasterAmountTypeDraft(loanMasterAmountTypeDraft) : await InsertLoanMasterAmountTypeDraft(loanMasterAmountTypeDraft);
            await _iLoanMasterDraftUow.SaveChangesAsync();
            return _mapper.Map<LoanMasterAmountTypeDraftDto>(loanMasterAmountTypeDraftResult);
        }

        public async Task<LoanMasterAmountTypeDraft> InsertLoanMasterAmountTypeDraft(LoanMasterAmountTypeDraft request)
        {
            await _iLoanMasterDraftUow.LoanMasterAmountTypeDraftRepo.AddAsync(request);
            return request;
        }

        public async Task<LoanMasterAmountTypeDraft> UpdateLoanMasterAmountTypeDraft(LoanMasterAmountTypeDraft request)
        {
            return _mapper.Map(request, await _iLoanMasterDraftUow.LoanMasterAmountTypeDraftRepo.GetLoanMasterAmountTypeDraftById(request.Id, true));
        }

        public async Task<SuccessResponse> DeleteLoanMasterAmountTypeDraft(long LoanMasterAmountTypeDraftId)
        {
            SuccessResponse successResponse = new SuccessResponse();
            if (LoanMasterAmountTypeDraftId <= 0)
            {
                successResponse.IsDeleted = false;
            }
            var LoanMasterAmountTypeDraft = await _iLoanMasterDraftUow.LoanMasterAmountTypeDraftRepo.GetLoanMasterAmountTypeDraftById(LoanMasterAmountTypeDraftId, true);
            if (LoanMasterAmountTypeDraft != null && LoanMasterAmountTypeDraft.Id > 0)
            {
                await _iLoanMasterDraftUow.BeginTransactionAsync();
                _iLoanMasterDraftUow.LoanMasterAmountTypeDraftRepo.Delete(LoanMasterAmountTypeDraft);
                await _iLoanMasterDraftUow.SaveChangesAsync();
                successResponse.IsDeleted = true;
                successResponse.Msg.InfoMessage = _mapper.Map<uMessageDto>(await _iLoanMasterDraftUow.MessageRepo.GetMessageByNo(1003));
                successResponse.Msg.InfoMessage.Msg = string.Format(successResponse.Msg.InfoMessage.Msg, "Deleted Successfully");
                await _iLoanMasterDraftUow.CommitTransactionAsync();
                return successResponse;
            }
            else
            {
                successResponse.IsDeleted = false;
                successResponse.Msg.ErrorMessage ??= new List<uMessageDto>();
                var message = (await _iLoanMasterDraftUow.MessageRepo.GetMessageByNo(2038));
                throw new BusinessException(message.Msg, HttpStatusCode.BadRequest);
            }
        }

        public async Task<LoanMasterAmountTypeDraftSectionDto> LoadLoanMasterAmountTypeDraft(long loanMasterDraftId)
        {
            return await _iLoanMasterDraftUow.LoanMasterAmountTypeDraftRepo.GetAllLoanMasterAmountTypeDraftById(loanMasterDraftId);
        }

        public async Task<LoanMasterAmountTypeDraftDto> OpenLoanMasterAmountTypeDraft(long LoanMasterAmountTypeDraftId)
        {
            if (LoanMasterAmountTypeDraftId <= 0)
                throw new BusinessException("Id is Invalid");
            return _mapper.Map<LoanMasterAmountTypeDraftDto>(await _iLoanMasterDraftUow.LoanMasterAmountTypeDraftRepo.GetLoanMasterAmountTypeDraftById(LoanMasterAmountTypeDraftId));
        }
        #endregion

        #region Scree Access Self and reassign
        public async Task<ScreenAccess> GetScreenAccess(long LoanMasterDraftId)
        {
            ScreenAccess screenAccess = new ScreenAccess();
            LoanMasterDraft loanMasterDraft = await _iLoanMasterDraftUow.LoanMasterDraftRepo.GetLoanMasterDraftById(LoanMasterDraftId, true);
            if (loanMasterDraft != null)
            {
                var user = await _iLoanMasterDraftUow.LoanMasterDraftRepo.GetLoggedInUserInformation(_userProfile.CurrentUser);
                if (loanMasterDraft.LoanMasterDraftAssignedOfficers != null && loanMasterDraft.LoanMasterDraftAssignedOfficers.Count > 0 && string.Equals(loanMasterDraft.LoanMasterDraftAssignedOfficers.OrderByDescending(x => x.Id).FirstOrDefault().AssignedToTheOfficer, _userProfile.CurrentUser, StringComparison.OrdinalIgnoreCase))
                    screenAccess.IsCurrentUserAccess = true;
                else
                    screenAccess.IsCurrentUserAccess = false;
                if (screenAccess.IsCurrentUserAccess)
                    screenAccess.SelfAssign = false;
                else
                    screenAccess.SelfAssign = await _s2SLogic.Admin.ValidateUserInConfiguredGroup(LoanMasterConstants.LoanMasterDraft.DraftStatusId, loanMasterDraft.DraftStatusValue, LoanMasterConstants.LoanMasterDraft.AssignedTo, user.Id);
                screenAccess.ReAssign = await _s2SLogic.Admin.ValidateUserInConfiguredGroup(LoanMasterConstants.LoanMasterDraft.DraftStatusId, loanMasterDraft.DraftStatusValue,
                        LoanMasterConstants.LoanMasterDraft.ReAssign, user.Id);
            }
            return screenAccess;
        }

        public virtual async Task<AssignedOfficer> SelfAssign(AssignedOfficer request)
        {
            if (request == null) throw new ArgumentNullException(nameof(request));
            if (string.IsNullOrEmpty(_userProfile.CurrentUser)) return request;
            var user = await _s2SLogic.Admin.LoadUserInformationByUserLoginId(_userProfile.CurrentUser);
            if (user == null || user.Id == 0) return request;
            bool isSameUser = await IsCurrentUserSameAsLastAssignedUser(request.ForeignKey, _userProfile.CurrentUser);
            if (isSameUser)
            {
                var message = await _iLoanMasterDraftUow.MessageRepo.GetMessageByNo(2836);
                throw new BusinessException(message, HttpStatusCode.BadRequest);
            }
            var loanMasterDraft = await _iLoanMasterDraftUow.LoanMasterDraftRepo.GetLoanMasterDraftById(request.ForeignKey, false);
            if (loanMasterDraft == null) return new AssignedOfficer();
            await SelfAssignWorkFlowStep(loanMasterDraft, request);
            await _iLoanMasterDraftUow.SaveChangesAsync();
            request.Message.InfoMessage = _mapper.Map<uMessageDto>(await _iLoanMasterDraftUow.MessageRepo.GetMessageByNo(2673));
            return request;
        }

        public async Task SelfAssignWorkFlowStep(LoanMasterDraft loanMasterDraft, AssignedOfficer request)
        {
            WorkflowParams workflowParams = new WorkflowParams
            {
                ProcessTypeId = WorkflowConstants.ProcessType.Id,
                ProcessTypeValue = LoanMasterConstants.LoanMasterDraft.LoanMasterDraftWorkFlow,
                ProcessRefId = loanMasterDraft.Id,
                SourceRefNo = loanMasterDraft.LoanCode,
                AssignToUserLoginId = _userProfile.CurrentUser
            };
            var workFlow = await _workflowWrapper.SelfAssignWorkflowStep(workflowParams);
            if (workFlow == null) return;
            var existingRecord = await _iLoanMasterDraftUow.LoanMasterDraftRepo.GetLoanMasterDraftById(loanMasterDraft.Id, true);
            await InsertLoanMasterDraftAssignOfficerHistory(existingRecord, GetLatestAssignedOfficerHistory(workFlow));
            InsertLoanMasterDraftEmailHistory(existingRecord, GetLatestEmailHistory(workFlow));
        }

        public virtual async Task<bool> IsCurrentUserSameAsLastAssignedUser(long loanMasterDraftId, string userLoginId)
        {
            var lastAssignedOfficer = await _iLoanMasterDraftUow.LoanMasterDraftAssignedOfficerRepo
                                                .Query(x => x.LoanMasterDraftId == loanMasterDraftId)
                                                .OrderByDescending(x => x.AssignedDate)
                                                .FirstOrDefaultAsync();

            return lastAssignedOfficer is not null && string.Equals(userLoginId, lastAssignedOfficer.AssignedToTheOfficer);
        }

        public virtual async Task<AssignedOfficer> ReAssign(AssignedOfficer request)
        {
            if (request == null) throw new ArgumentNullException(nameof(request));
            if (string.IsNullOrEmpty(request.AssignedToTheOfficer)) return request;
            var user = await _s2SLogic.Admin.LoadUserInformationByUserLoginId(request.AssignedToTheOfficer);
            if (user == null || user.Id == 0) return request;
            bool isSameUser = await IsCurrentUserSameAsLastAssignedUser(request.ForeignKey, request.AssignedToTheOfficer);
            if (isSameUser)
            {
                var message = await _iLoanMasterDraftUow.MessageRepo.GetMessageByNo(2836);
                throw new BusinessException(message, HttpStatusCode.BadRequest);
            }
            var loanMasterDraft = await _iLoanMasterDraftUow.LoanMasterDraftRepo.GetLoanMasterDraftById(request.ForeignKey, false);
            if (loanMasterDraft == null) return new AssignedOfficer();
            await ReassignWorkFlowStep(loanMasterDraft, request);
            await _iLoanMasterDraftUow.SaveChangesAsync();
            request.Message.InfoMessage = _mapper.Map<uMessageDto>(await _iLoanMasterDraftUow.MessageRepo.GetMessageByNo(2672, user.FullName));
            return request;
        }

        public async Task ReassignWorkFlowStep(LoanMasterDraft loanMasterDraft, AssignedOfficer request)
        {
            WorkflowParams workflowParams = new WorkflowParams();
            workflowParams.ProcessTypeId = WorkflowConstants.ProcessType.Id;
            workflowParams.ProcessTypeValue = LoanMasterConstants.LoanMasterDraft.LoanMasterDraftWorkFlow;
            workflowParams.ProcessRefId = loanMasterDraft.Id;
            workflowParams.SourceRefNo = loanMasterDraft.LoanCode;
            workflowParams.AssignToUserLoginId = request.AssignedToTheOfficer;
            var WorkFlow = await _workflowWrapper.AssignWorkflowStepToUser(workflowParams);
            if (WorkFlow == null) return;
            var existingRecord = await _iLoanMasterDraftUow.LoanMasterDraftRepo.GetLoanMasterDraftById(loanMasterDraft.Id, true);
            await InsertLoanMasterDraftAssignOfficerHistory(existingRecord, GetLatestAssignedOfficerHistory(WorkFlow));
            InsertLoanMasterDraftEmailHistory(existingRecord, GetLatestEmailHistory(WorkFlow));
        }

        public async Task<AssignedOfficer> GetAllLoanMasterDraftAssignedOfficer(string statusValue, long loanMasterDraftId)
        {
            AssignedOfficer loanMasterDraftAssignedOfficerDto = _mapper.Map<AssignedOfficer>(new LoanMasterDraftAssignedOfficer() { StatusValue = statusValue });
            loanMasterDraftAssignedOfficerDto.UserDDLs = await _s2SLogic.Admin.GetUsersBasedOnConfiguredGroup(LoanMasterConstants.LoanMasterDraft.DraftStatusId, statusValue, LoanMasterConstants.LoanMasterDraft.AssignedTo);
            if (loanMasterDraftAssignedOfficerDto.UserDDLs.Any())
            {
                var loanMasterDraft = await _iLoanMasterDraftUow.LoanMasterDraftRepo.GetLoanMasterDraftById(loanMasterDraftId, true);
                if (loanMasterDraft != null && loanMasterDraft.LoanMasterDraftAssignedOfficers.Any())
                {
                    string LastAssigned_Officer = loanMasterDraft.LoanMasterDraftAssignedOfficers.OrderByDescending(x => x.Id).FirstOrDefault().AssignedToTheOfficer;
                    loanMasterDraftAssignedOfficerDto.UserDDLs.RemoveAll(x => string.Equals(x.Constant, LastAssigned_Officer, StringComparison.OrdinalIgnoreCase));
                }
            }
            return loanMasterDraftAssignedOfficerDto;
        }

        #endregion

        #region Loan Master

        public virtual async Task<LoanMasterSearch> GetLoanMasterSearch()
        {
            return new LoanMasterSearch();
        }

        public virtual async Task<SearchResult<LoanMasterSearchResults>> SearchLoanMaster(LoanMasterSearch request)
        {
            try
            {
                ArgumentNullException.ThrowIfNull(request, nameof(request));
                if (string.IsNullOrEmpty(request.OrderByColumnName))
                {
                    request.OrderByColumnName = nameof(LoanMasterSearchResults.Id);
                }
                var result = await _iLoanMasterDraftUow.LoanMasterSearchRepo.SearchAsync(request);
                if (result != null)
                {
                    result.Msg ??= new AppMessage();
                    result.Msg.InfoMessage = result.TotalCount > 0
                        ? _mapper.Map(await _iLoanMasterDraftUow.MessageRepo.GetMessageByNo(4, result.TotalCount), result.Msg.InfoMessage)
                        : _mapper.Map(await _iLoanMasterDraftUow.MessageRepo.GetMessageByNo(3), result.Msg.InfoMessage);
                    return result;
                }
                return new SearchResult<LoanMasterSearchResults>();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<LoanMasterDto> OpenLoanMaster(long loanMasterId)
        {
            return _mapper.Map<LoanMasterDto>(await _iLoanMasterDraftUow.LoanMasterRepo.GetLoanMasterById(loanMasterId));
        }

        #endregion

        #region Loan Master Detail

        public async Task<LoanMasterDetailDto> OpenLoanMasterDetail(long loanMasterDetailId)
        {
            return _mapper.Map<LoanMasterDetailDto>(await _iLoanMasterDraftUow.LoanMasterDetailRepo.GetLoanMasterDetailById(loanMasterDetailId));
        }

        public async Task<LoanMasterDetailSectionDto> LoadLoanMasterDetail(long loanMasterId)
        {
            return await _iLoanMasterDraftUow.LoanMasterDetailRepo.GetAllLoanMasterDetailById(loanMasterId);
        }

        #endregion

        #region Loan Master Fee

        public async Task<LoanMasterFeeDto> OpenLoanMasterFee(long loanMasterFeeId)
        {
            return _mapper.Map<LoanMasterFeeDto>(await _iLoanMasterDraftUow.LoanMasterFeeRepo.GetLoanMasterFeeById(loanMasterFeeId));
        }

        public async Task<LoanMasterFeeSectionDto> LoadLoanMasterFee(long loanMasterId)
        {
            return await _iLoanMasterDraftUow.LoanMasterFeeRepo.GetAllLoanMasterFeeById(loanMasterId);
        }
        #endregion

        #region Loan Master Document
        public async Task<LoanMasterDocumentDto> OpenLoanMasterDocument(long loanMasterDocumentId)
        {
            return _mapper.Map<LoanMasterDocumentDto>(await _iLoanMasterDraftUow.LoanMasterDocumentRepo.GetLoanMasterDocumentById(loanMasterDocumentId));
        }
        public async Task<LoanMasterDocumentSectionDto> LoadLoanMasterDocument(long loanMasterId)
        {
            return await _iLoanMasterDraftUow.LoanMasterDocumentRepo.GetAllLoanMasterDocumentById(loanMasterId);
        }

        #endregion

        #region Loan Master Amount Type

        public async Task<LoanMasterAmountTypeDto> OpenLoanMasterAmountType(long loanMasterAmountTypeId)
        {
            return _mapper.Map<LoanMasterAmountTypeDto>(await _iLoanMasterDraftUow.LoanMasterAmountTypeRepo.GetLoanMasterAmountTypeById(loanMasterAmountTypeId));
        }

        public async Task<LoanMasterAmountTypeSectionDto> LoadLoanMasterAmountType(long loanMasterId)
        {
            return await _iLoanMasterDraftUow.LoanMasterAmountTypeRepo.GetAllLoanMasterAmountTypeById(loanMasterId);
        }

        #endregion

        #region Loan Master CheckList

        public async Task<LoanMasterCheckListDto> OpenLoanMasterCheckList(long loanMasterCheckListId)
        {
            return _mapper.Map<LoanMasterCheckListDto>(await _iLoanMasterDraftUow.LoanMasterCheckListRepo.GetLoanMasterCheckListById(loanMasterCheckListId));
        }

        public async Task<LoanMasterCheckListSectionDto> LoadLoanMasterCheckList(long loanMasterId)
        {
            return await _iLoanMasterDraftUow.LoanMasterCheckListRepo.GetAllLoanMasterCheckListById(loanMasterId);
        }
        #endregion
    }
}
