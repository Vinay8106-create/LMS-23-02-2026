using AutoMapper;
using Finance.Domain;
using Finance.Interfaces;
using Galaxy.Domain.Exceptions;
using Galaxy.Domain.Models;
using Galaxy.Dto;
using Galaxy.Workflow.Constants;
using Galaxy.Workflow.Runtime.Domain.Models;
using LMS.Constants;
using LMS.Dto;
using LMS.S2SLogic;
using LMS.Utility;
using Microsoft.Extensions.DependencyInjection;
using System.Collections.ObjectModel;
using System.Net;

namespace Finance.Application
{
    public class CreditMemoWorkFlowService : ICreditMemoWorkFlowService
    {
        protected readonly IServiceProvider _serviceProvider;
        protected readonly IFinanceUow _financeUow;
        protected readonly BaseRequestProfile _userProfile;
        protected readonly IMapper _mapper;
        protected readonly IS2SLogic _s2SLogic;

        public CreditMemoWorkFlowService(IServiceProvider serviceProvider, IFinanceUow financeUow,
            BaseRequestProfile userProfile, IMapper mapper, IS2SLogic s2SLogic)
        {
            _serviceProvider = serviceProvider;
            _financeUow = financeUow;
            _userProfile = userProfile;
            _mapper = mapper;
            _s2SLogic = s2SLogic;
        }

        #region Initiate WorkFlow
        public async Task<Workflows> InitiateWorkflow(CreditMemo entity)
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
                var CreditMem = await _financeUow.CreditMemoRepo.GetByIdAsync(entity.Id, true);
                if (CreditMem != null && workflow?.WorkflowElementSteps?.Count > 0)
                {
                    var newStep = workflow.WorkflowElementSteps.OrderByDescending(x => x.Id).FirstOrDefault();
                    InsertCreditMemoAssignOfficerHistory(CreditMem, GetLatestAssignedOfficerHistory(newStep));
                    InsertCreditMemoEmailHistory(CreditMem, GetLatestEmailHistory(newStep));
                    InsertCreditMemoStatusHistory(CreditMem);
                    await _financeUow.SaveChangesAsync();
                }
            }
            return workflow;
        }
        #endregion

        #region Common Work Flow Methods
        public virtual void InsertCreditMemoAssignOfficerHistory(CreditMemo CreditMemo, WorkflowElementStepAssignedHistory? workflowElementStepAssignedHistory)
        {
            if (workflowElementStepAssignedHistory != null)
            {
                CreditMemoAssignedOfficerHistory CreditMemoAssignedOfficerHistory = new CreditMemoAssignedOfficerHistory();
                CreditMemoAssignedOfficerHistory.AssignedTo = workflowElementStepAssignedHistory.AssignedTo;
                CreditMemoAssignedOfficerHistory.CreditMemoStatusValue = CreditMemo.CreditMemoStatusValue;
                CreditMemoAssignedOfficerHistory.AssignedBy = _userProfile.CurrentUser;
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
                CreditMemoEmailHistory.SentBy = _userProfile.CurrentUser;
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

        public virtual Task InsertCreditMemoStatusHistory(CreditMemo CreditMemo)
        {
            CreditMemo.CreditMemoStatusHistories ??= new Collection<CreditMemoStatusHistory>();
            var creditMemoStatusHistory = new CreditMemoStatusHistory();
            creditMemoStatusHistory.ChangedDate = DateTime.UtcNow;
            creditMemoStatusHistory.CreditMemoStatusValue = CreditMemo.CreditMemoStatusValue;
            creditMemoStatusHistory.ChangedBy = _userProfile.CurrentUser;

            CreditMemo.CreditMemoStatusHistories.Add(creditMemoStatusHistory);

            return Task.CompletedTask;
        }
        #endregion

        #region Complete WorkFlow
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
                var CreditMem = await _financeUow.CreditMemoRepo.GetByIdAsync(CreditMemo.Id, true);
                if (CreditMem == null) throw new BusinessException(nameof(CreditMem));
                CreditMem.CreditMemoStatusValue = CreditMemoNotes.CreditMemoStatusValue;
                InsertCreditMemoAssignOfficerHistory(CreditMem, GetLatestAssignedOfficerHistory(newStep));
                InsertCreditMemoEmailHistory(CreditMem, GetLatestEmailHistory(newStep));
                InsertCreditMemoStatusHistory(CreditMem);
                await _financeUow.SaveChangesAsync();
            }
        }
        #endregion

        #region Assign WorkFlow
        public async Task<WorkflowElementStep> AssignWorkflow(CreditMemo CreditMemo, string assignedTo, bool isSelfAssign)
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
        #endregion

        #region self assign and Re assign 
        public async Task<AssignedOfficerDetails> ReAssignCreditMemo(AssignedOfficerDetails assignedOfficerDetails)
        {
            _ = assignedOfficerDetails ?? throw new ArgumentNullException(nameof(assignedOfficerDetails));

            var CreditMemo = await _financeUow.CreditMemoRepo.GetCreditMemoById(assignedOfficerDetails.ApplicationId);

            if (CreditMemo == null)
                throw new BusinessException("Credit Memo Not Found", HttpStatusCode.BadRequest);

            if (IsCurrentUserSameAsLastAssignedUser(CreditMemo, assignedOfficerDetails.AssignedTo))
                throw new BusinessException(
                    (await _financeUow.MessageRepo.GetMessageByNo(3608)).Msg,
                    HttpStatusCode.BadRequest
                );

            var workflow = await AssignWorkflow(CreditMemo, assignedOfficerDetails.AssignedTo, isSelfAssign: false);   // Changed Here 
            if (workflow == null)
                throw new BusinessException("Credit Memo could not be Self assigned. Please Contact Admin", HttpStatusCode.BadRequest);

            var result = await SaveAssignmentHistory(CreditMemo, workflow);
            result.Msg.InfoMessage = _mapper.Map<uMessageDto>(await _financeUow.MessageRepo.GetMessageByNo(3609));
            return result;
        }

        public async Task<AssignedOfficerDetails> SelfAssignCreditMemo(AssignedOfficerDetails assignedOfficerDetails)
        {
            _ = assignedOfficerDetails ?? throw new ArgumentNullException(nameof(assignedOfficerDetails));

            var CreditMemo = await _financeUow.CreditMemoRepo.GetCreditMemoById(assignedOfficerDetails.ApplicationId);

            if (CreditMemo == null)
                throw new BusinessException("Credit Memo Not Found", HttpStatusCode.BadRequest);

            if (IsCurrentUserSameAsLastAssignedUser(CreditMemo, _userProfile.CurrentUser))
                throw new BusinessException(
                    (await _financeUow.MessageRepo.GetMessageByNo(3608)).Msg,
                    HttpStatusCode.BadRequest
                );

            var workflow = await AssignWorkflow(CreditMemo, _userProfile.CurrentUser, isSelfAssign: true);
            if (workflow == null)
                throw new BusinessException("Credit Memo could not be Self assigned. Please Contact Admin", HttpStatusCode.BadRequest);

            var result = await SaveAssignmentHistory(CreditMemo, workflow);
            result.Msg.InfoMessage = _mapper.Map<uMessageDto>(await _financeUow.MessageRepo.GetMessageByNo(3609));
            return result;
        }

        private async Task<AssignedOfficerDetails> SaveAssignmentHistory(CreditMemo creditMemo, WorkflowElementStep latestStep)
        {
            bool isSaved = false;
            var assignedOfficer = latestStep.WorkflowElementStepAssignedHistories?.OrderByDescending(x => x.Id).FirstOrDefault();

            CreditMemoAssignedOfficerHistory CreditMemoAssignedOfficerHistory = null;
            if (assignedOfficer != null)
            {
                CreditMemoAssignedOfficerHistory = new CreditMemoAssignedOfficerHistory(assignedOfficer, _userProfile.CurrentUser, creditMemo.Id, creditMemo.CreditMemoStatusValue);
                await _financeUow.CreditMemoAssignedOfficerHistoryRepo
                    .AddAsync(CreditMemoAssignedOfficerHistory);

                isSaved = true;
            }

            var latestEmailHistory = latestStep.WorkflowElementStepEmailHistories?.OrderByDescending(x => x.Id).FirstOrDefault();

            if (latestEmailHistory != null)
            {
                await _financeUow.CreditMemoEmailHistoryRepo
                    .AddAsync(new CreditMemoEmailHistory(latestEmailHistory, _userProfile.CurrentUser, creditMemo.Id, creditMemo.CreditMemoStatusValue));
                isSaved = true;
            }

            if (isSaved)
            {
                await _financeUow.SaveChangesAsync();
            }
            await _financeUow.CreditMemoAssignedOfficerHistoryRepo.LoadAsync(CreditMemoAssignedOfficerHistory, x => x.CreditMemoStatus);
            var response = _mapper.Map<AssignedOfficerDetails>(CreditMemoAssignedOfficerHistory);
            response.IsReloadParentDiv = true;
            response.IsReloadEmailTab = true;

            var user = await _s2SLogic.Admin.LoadUserInformationByUserLoginId(_userProfile.CurrentUser);
            long userSerialId = user?.Id ?? 0;
            response.showSelfAssignButton = await CanSelfAssign(creditMemo, userSerialId);
            response.showReAssignButton = await CanReAssign(creditMemo, userSerialId);

            return response;
        }
        #endregion

        private async Task<bool> CanSelfAssign(CreditMemo creditMemo, long userSerialId)
        {
            return !IsCurrentUserSameAsLastAssignedUser(creditMemo, _userProfile.CurrentUser) &&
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
               await _s2SLogic.Admin.ValidateUserInConfiguredGroup(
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
            return IsCurrentUserSameAsLastAssignedUser(creditMemo, _userProfile.CurrentUser) ||
                                     await CheckReAssignAccess(creditMemo, userSerialId, true);
        }

        public virtual async Task<bool> CheckReAssignAccess(CreditMemo request, long userSerialId, bool isReAssign)
        {
            if (request == null || request.Id == 0)
                return false;

            switch (request.CreditMemoStatusValue)
            {
                case FinanceConstants.CreditMemoConstant.Status.PendingVerification:

                    if (await _s2SLogic.Admin.ValidateUserInConfiguredGroup(
                        FinanceConstants.CreditMemoConstant.Status.Id, FinanceConstants.CreditMemoConstant.Status.PendingApproval,
                        FinanceConstants.CreditMemoConstant.Status.AssignedToMetadata, userSerialId))
                    {
                        return true;
                    }
                    else if (await _s2SLogic.Admin.ValidateUserInConfiguredGroup(
                        FinanceConstants.CreditMemoConstant.Status.Id, FinanceConstants.CreditMemoConstant.Status.Approved,
                         FinanceConstants.CreditMemoConstant.Status.AssignedToMetadata, userSerialId))
                    {
                        return true;
                    }
                    break;
                case FinanceConstants.CreditMemoConstant.Status.PendingApproval:
                    if (await _s2SLogic.Admin.ValidateUserInConfiguredGroup(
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

        #region Get All CreditMemo Assigned Officer
        public async Task<AssignedOfficerSection> GetAllCreditMemoAssignedOfficerHistoryById(long creditMemoId)
        {
            var response = await _financeUow.CreditMemoAssignedOfficerHistoryRepo.GetAllCreditMemoAssignedOfficerHistoryById(creditMemoId);
            response.Msg = new AppMessage();
            response.Msg.InfoMessage = _mapper.Map<uMessageDto>(await _financeUow.MessageRepo.GetMessageByNo(3565, "Assigned Officer History"));
            if (response.Items != null && response.Items.Count > 0)
            {
                var user = await _s2SLogic.Admin.LoadUserInformationByUserLoginId(_userProfile.CurrentUser);
                long userSerialId = user?.Id ?? 0;
                var creditmemo = await _financeUow.CreditMemoRepo.GetCreditMemoById(creditMemoId);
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
        #endregion

    }
}
