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
using Microsoft.EntityFrameworkCore;
using System.Net;

namespace Finance.Application
{
    public class CashCounterService : ICashCounterService
    {
        private readonly IFinanceUow _financeUow;
        private readonly IS2SLogic _s2SLogic;
        private readonly IMapper _mapper;
        private readonly IWorkFlowWrapper _workflowWrapper;
        private readonly BaseRequestProfile _userProfile;

        public CashCounterService(IFinanceUow financeUow, IS2SLogic s2SLogic, IMapper mapper, IWorkFlowWrapper workFlowWrapper, BaseRequestProfile userProfile)
        {
            _financeUow = financeUow;
            _s2SLogic = s2SLogic;
            _mapper = mapper;
            _workflowWrapper = workFlowWrapper;
            _userProfile = userProfile;
        }
        #region Cash Counter

        #region Initial Data and Assigned Cashier Group

        public async Task<DDLData> CashCounterInitialData()
        {
            DDLData ddl = new DDLData();
            Dictionary<int, string> _Key = new Dictionary<int, string>()
            {
                {FinanceConstants.CashCounters.Status.Id,"DDLCashCounterStatus" },
                {CommonConstants.Branch.Id, "DDLBranch" }
            };
            ddl.data.AddRange(await GetAllAssignedCashiersGroup());
            ddl.data.AddRange(await _financeUow.ConfigValueRepo.LoadConfigDDLs(_Key));

            return ddl;
        }

        public async Task<List<DDL>> GetAllAssignedCashiersGroup()
        {
            DDL ddl = new DDL();
            List<DDLClass> ddlClass = new List<DDLClass>();
            ddlClass = await _s2SLogic.Admin.GetUsersBasedOnConfiguredGroup(FinanceConstants.CashierGroup.Id, FinanceConstants.CashierGroup.CashierGrp, FinanceConstants.CashierGroup.CashierGrpMetadata);
            ddl.Key = "DDLCashier";
            ddl.Value.AddRange(ddlClass);

            return new List<DDL> { ddl };
        }

        #endregion

        #region Search Screen

        public async Task<CashCounterSearch> CreateCashCounterSearch()
        {
            return new CashCounterSearch { Ascending = false };
        }

        public async Task<SearchResult<CashCounterSearchResults>> SearchCashCounter(CashCounterSearch request)
        {
            ArgumentNullException.ThrowIfNull(request, nameof(request));
            if (string.IsNullOrEmpty(request.OrderByColumnName))
                request.OrderByColumnName = nameof(CashCounterSearchResults.Id);
            var result = await _financeUow.CashCounterSearchRepo.SearchAsync(request);
            if (result != null)
            {
                result.Msg ??= new AppMessage();

                result.Msg.InfoMessage = result.TotalCount > 0
                    ? _mapper.Map(await _financeUow.MessageRepo.GetMessageByNo(4, result.TotalCount), result.Msg.InfoMessage)
                    : _mapper.Map(await _financeUow.MessageRepo.GetMessageByNo(3), result.Msg.InfoMessage);
                return result;
            }
            return new SearchResult<CashCounterSearchResults>();
        }

        #endregion

        #region Create and Save Cash Counter

        public async Task<CashCounterDto> CreateCashCounter()
        {
            return new CashCounterDto
            {
                EffectiveDate = DateTime.UtcNow,
                StatusId = FinanceConstants.CashCounters.Status.Id,
                StatusValue = FinanceConstants.CashCounters.Status.PendingSubmission
            };
        }

        public async Task<CashCounterDto> SaveCashCounter(CashCounterDto request)
        {
            ArgumentNullException.ThrowIfNull(request, nameof(request));
            var cashCounter = _mapper.Map<CashCounter>(request);
            await ValidateCashCounter(cashCounter);
            await _financeUow.BeginTransactionAsync();
            cashCounter = cashCounter.Id > 0
                ? await _financeUow.CashCounterRepo.UpdateCashCounterAsync(request)
                : await _financeUow.CashCounterRepo.InsertCashCounterAsync(cashCounter);
            await _financeUow.SaveChangesAsync();
            await InitiateCashCounterWorkflow(cashCounter);
            await _financeUow.CommitTransactionAsync();
            return _mapper.Map<CashCounterDto>(cashCounter);
        }

        private async Task ValidateCashCounter(CashCounter cashCounter)
        {
            await ValidateMandatoryFields(cashCounter);
            await ValidateAlreadyExistsFields(cashCounter);
        }

        private async Task ValidateMandatoryFields(CashCounter cashCounter)
        {
            await AddErrorIf(() => string.IsNullOrWhiteSpace(cashCounter.CashCounterName), "Cash Counter Name");
            await AddErrorIf(() => string.IsNullOrWhiteSpace(cashCounter.CashCounterNo), "Cash Counter No");
            await AddErrorIf(() => string.IsNullOrWhiteSpace(cashCounter.CashCounterCode), "Cash Counter Code");
            await AddErrorIf(() => string.IsNullOrWhiteSpace(cashCounter.StatusValue), "Status");
            await AddErrorIf(() => cashCounter.EffectiveDate == DateTime.MinValue || cashCounter.EffectiveDate == DateTime.MaxValue, "Effective Date");

            async Task AddErrorIf(Func<bool> condition, string fieldName)
            {
                if (condition())
                    cashCounter.errorMsgList.Add(await _financeUow.MessageRepo.GetMessageByNo(2, fieldName));
            }
            if (cashCounter.HasError)
                throw new BusinessException(cashCounter.errorMsgList.Select(x => x.Msg).ToList(), HttpStatusCode.BadRequest);
        }

        public async Task ValidateAlreadyExistsFields(CashCounter cashCounter)
        {
            var duplicateCounters = await _financeUow.CashCounterRepo.Query(x => x.Id != cashCounter.Id && x.BranchValue == cashCounter.BranchValue &&
                    (x.CashCounterName == cashCounter.CashCounterName ||
                        x.CashCounterNo == cashCounter.CashCounterNo ||
                        x.CashCounterCode == cashCounter.CashCounterCode
                    )).ToListAsync();

            if (duplicateCounters.Any())
            {
                foreach (var counter in duplicateCounters)
                {
                    await AddErrorIf(() => counter.CashCounterName == cashCounter.CashCounterName, "Cash Counter Name");
                    await AddErrorIf(() => counter.CashCounterNo == cashCounter.CashCounterNo, "Cash Counter No");
                    await AddErrorIf(() => counter.CashCounterCode == cashCounter.CashCounterCode, "Cash Counter Code");
                }

                async Task AddErrorIf(Func<bool> condition, string fieldName)
                {
                    if (condition())
                        cashCounter.errorMsgList.Add(await _financeUow.MessageRepo.GetMessageByNo(3503, fieldName));
                }

                if (cashCounter.HasError)
                    throw new BusinessException(cashCounter.errorMsgList.Select(x => x.Msg).ToList(), HttpStatusCode.BadRequest);
            }
        }
        public async Task InitiateCashCounterWorkflow(CashCounter request)
        {
            var workflowParams = new WorkflowParams
            {
                ProcessTypeId = WorkflowConstants.ProcessType.Id,
                ProcessTypeValue = LmsCommonConstants.WorkFlow.CashCounterWorkFlow,
                ProcessRefId = request.Id,
                SourceRefNo = request.CashCounterRefNo,
                AssignToInitiator = CommonConstants.True,
                AssignByWorkLoad = CommonConstants.True
            };
            var workflow = await _workflowWrapper.InitiateWorkflow(workflowParams);
            if (workflow == null) return;
            await SetCashCounterChilds(workflow, request.Id);
        }

        private async Task SetCashCounterChilds(Workflows workflow, long Id)
        {
            var cashCounter = await _financeUow.CashCounterRepo.GetByIdAsync(Id, true);
            if (cashCounter == null) return;
            await InsertCashCounterAssignedOfficerHistory(cashCounter, GetLatestAssignedOfficerHistory(workflow));
            await InsertCashCounterEmailHistory(cashCounter, GetLatestEmailHistory(workflow));
            await _financeUow.SaveChangesAsync();
        }

        private async Task InsertCashCounterAssignedOfficerHistory(CashCounter cashCounter, WorkflowElementStepAssignedHistory? workflowElementStepAssignedHistory)
        {
            var user = await _financeUow.CashCounterRepo.GetLoggedInUserInformation(_userProfile.CurrentUser);

            if (workflowElementStepAssignedHistory is not null)
            {
                var cashCounterAssignedOfficerHistory = new CashCounterAssignedOfficerHistory
                {
                    AssignedOfficer = workflowElementStepAssignedHistory.AssignedTo,
                    StatusId = cashCounter.StatusId,
                    StatusValue = cashCounter.StatusValue ?? string.Empty,
                    AssignedBy = _userProfile.CurrentUser,
                    AssignedDate = workflowElementStepAssignedHistory.AssignedDatetime,
                    BranchId = user.BranchId.Value,
                    BranchValue = user.BranchValue
                };

                cashCounter.CashCounterAssignedOfficerHistories.Add(cashCounterAssignedOfficerHistory);
            }
        }

        private WorkflowElementStepAssignedHistory? GetLatestAssignedOfficerHistory(Workflows entity)
        {
            var lastWorkflowElementStep = entity.WorkflowElementSteps.OrderByDescending(x => x.Id).FirstOrDefault();
            if (lastWorkflowElementStep?.WorkflowElementStepAssignedHistories?.Count > 0)
            {
                return GetLatestAssignedOfficer(lastWorkflowElementStep);
            }
            return default;
        }

        private WorkflowElementStepAssignedHistory? GetLatestAssignedOfficer(WorkflowElementStep workflowElementStep)
        {
            if (workflowElementStep == null || workflowElementStep.WorkflowElementStepAssignedHistories == null) return null;
            return workflowElementStep.WorkflowElementStepAssignedHistories.OrderByDescending(x => x.Id).FirstOrDefault();
        }

        private async Task InsertCashCounterEmailHistory(CashCounter cashCounter, WorkflowElementStepEmailHistory? workflowElementStepEmailHistory)
        {
            if (workflowElementStepEmailHistory is not null)
            {
                CashCounterEmailHistory cashCounterEmailHistory = new CashCounterEmailHistory();
                cashCounterEmailHistory.CommunicationTrackingId = workflowElementStepEmailHistory.CommunicationTrackingId;
                cashCounterEmailHistory.SentBy = _userProfile.CurrentUser;
                cashCounterEmailHistory.SentDate = workflowElementStepEmailHistory.SentDate ?? DateTime.UtcNow;

                cashCounter.CashCounterEmailHistories.Add(cashCounterEmailHistory);
            }
        }

        private WorkflowElementStepEmailHistory? GetLatestEmailHistory(Workflows entity)
        {
            var lastWorkflowElementStep = entity.WorkflowElementSteps.OrderByDescending(x => x.Id).FirstOrDefault();
            if (lastWorkflowElementStep == null || lastWorkflowElementStep.WorkflowElementStepEmailHistories == null) return null;
            return lastWorkflowElementStep.WorkflowElementStepEmailHistories.OrderByDescending(x => x.Id).FirstOrDefault();
        }

        #endregion

        #region Get Cash Counter

        public virtual async Task<CashCounterDto> GetCashCounterById(long cashCounterId)
        {
            if (cashCounterId == 0)
                throw new BusinessException(await _financeUow.MessageRepo
                    .GetMessageByNo(2, "Cash Counter Id"), HttpStatusCode.BadRequest);

            var cashCounter = await _financeUow.CashCounterRepo.GetCashCounterById(cashCounterId, false);

            if (cashCounter == null)
                throw new BusinessException(await _financeUow.MessageRepo.GetMessageByNo(3), HttpStatusCode.BadRequest);

            cashCounter.infoMessge = await _financeUow.MessageRepo.GetMessageByNo(71);
            var response = _mapper.Map<CashCounterDto>(cashCounter);
            response.CurrentAssignedOfficer = cashCounter?.CashCounterAssignedOfficerHistories?.OrderByDescending(x => x.Id).Select(x => x.AssignedOfficer).FirstOrDefault();

            return response;
        }

        #endregion

        #region Notes Create and Save

        public async Task<NotesDetail> CreateCashCounterNotes(long cashCounterId)
        {
            var cashCounter = await _financeUow.CashCounterRepo.GetCashCounterById(cashCounterId, false);
            if (cashCounter == null)
                throw new BusinessException(await _financeUow.MessageRepo.GetMessageByNo(3), HttpStatusCode.BadRequest);
            DDL ddl = await GetCashCounterNotesDDL(cashCounter);
            var user = await _financeUow.CashCounterRepo.GetLoggedInUserInformation(_userProfile.CurrentUser);
            return new NotesDetail()
            {
                StatusId = cashCounter.StatusId,
                StatusValue = cashCounter.StatusValue,
                ForeignKey = cashCounter.Id,
                EnteredBy = _userProfile.CurrentUser,
                EnteredDate = DateTime.UtcNow,
                Notes = string.Empty,
                EnteredByFullName = ConstantWrapper.GetFullName(user),
                Status = string.Empty,
                NotesDDL = ddl
            };
        }

        public async Task<DDL> GetCashCounterNotesDDL(CashCounter cashCounter)
        {
            List<DDLClass> ddlClasses = await _financeUow.ConfigValueRepo.ConvertConfigValuesToDDLClass(FinanceConstants.CashCounters.Status.Id) ?? new List<DDLClass>();
            if (!ddlClasses.Any())
                return new DDL();
            var newStatus = cashCounter.StatusValue switch
            {
                FinanceConstants.CashCounters.Status.PendingSubmission => new[]
                {
                        FinanceConstants.CashCounters.Status.PendingVerification,
                        FinanceConstants.CashCounters.Status.Cancelled
                },

                FinanceConstants.CashCounters.Status.PendingVerification => new[]
                {
                        FinanceConstants.CashCounters.Status.PendingApproval,
                        FinanceConstants.CashCounters.Status.Rejected
                },

                FinanceConstants.CashCounters.Status.PendingApproval => new[]
                {
                        FinanceConstants.CashCounters.Status.Approved,
                        FinanceConstants.CashCounters.Status.Rejected
                },

                FinanceConstants.CashCounters.Status.Approved => new[]
                {
                        FinanceConstants.CashCounters.Status.Cancelled,
                        FinanceConstants.CashCounters.Status.Closed
                },

                FinanceConstants.CashCounters.Status.Rejected
                or FinanceConstants.CashCounters.Status.Cancelled
                or FinanceConstants.CashCounters.Status.Closed
                       => Array.Empty<string>(),

                _ => Array.Empty<string>()
            };
            return new DDL
            {
                Key = FinanceConstants.CashCounters.CashCounterNote.NotesDDL,
                Value = ddlClasses
                .Where(x => newStatus.Contains(x.Constant))
                .ToList()
            };
        }

        public async Task<NotesDetail> SaveCashCounterNotes(NotesDetail request)
        {
            ArgumentNullException.ThrowIfNull(request, nameof(request));
            await _financeUow.BeginTransactionAsync();
            if (request.ForeignKey == 0 || await _financeUow.CashCounterRepo.GetCashCounterById(request.ForeignKey, true) is not { } cashCounter)
                throw new BusinessException(await _financeUow.MessageRepo.GetMessageByNo(3), HttpStatusCode.BadRequest);
            await IsUserValidToChangeStatus(request);
            var notes = _mapper.Map<CashCounterNotes>(request);
            if (notes == null) return request;
            await ValidateCashCounterNotesMandatoryFields(notes);
            var previousStatus = cashCounter.StatusValue;
            notes.CashCounterId = cashCounter.Id;
            notes.EnteredBy = _userProfile.CurrentUser;
            notes.EnteredDate = DateTime.UtcNow;
            if (cashCounter.StatusValue != notes.StatusValue)
            {
                cashCounter.StatusValue = notes.StatusValue;
                await CompleteCashCounterWorkFlow(cashCounter, notes);
                if (notes.HasError)
                    throw new BusinessException(notes.errorMsgList.Select(x => x.Msg), HttpStatusCode.BadRequest);
            }
            await _financeUow.CashCounterNotesRepo.AddAsync(notes);
            await _financeUow.SaveChangesAsync();
            await _financeUow.CommitTransactionAsync();

            var response = _mapper.Map<NotesDetail>(notes); ;

            response.Status = notes.Status != null ? ConstantWrapper.GetDescription(notes.Status) : string.Empty;
            response.EnteredBy = request.EnteredBy;
            response.EnteredByFullName = request.EnteredByFullName;
            response.IsReloadStatus = true;
            response.IsReloadParent = true;
            response.IsReloadAssignOfficer = true;
            response.IsReloadEmail = true;

            return response;
        }

        private async Task IsUserValidToChangeStatus(NotesDetail request)
        {
            var user = await _financeUow.CashCounterRepo.GetLoggedInUserInformation(_userProfile.CurrentUser);
            if (!await _s2SLogic.Admin.ValidateUserInConfiguredGroup(FinanceConstants.CashCounters.Status.Id, request.StatusValue, FinanceConstants.CashCounters.CashCounterGroups.Group, user.Id))
                throw new BusinessException(await _financeUow.MessageRepo.GetMessageByNo(48), HttpStatusCode.BadRequest);
        }
        private async Task ValidateCashCounterNotesMandatoryFields(CashCounterNotes cashCounterNotes)
        {
            cashCounterNotes.errorMsgList ??= new List<uMessage>();
            if (string.IsNullOrWhiteSpace(cashCounterNotes.Notes))
                cashCounterNotes.errorMsgList.Add(await _financeUow.MessageRepo.GetMessageByNo(2, "Notes"));
            if (string.IsNullOrWhiteSpace(cashCounterNotes.StatusValue))
                cashCounterNotes.errorMsgList.Add(await _financeUow.MessageRepo.GetMessageByNo(2, "Status"));
            if (cashCounterNotes.HasError)
            {
                throw new BusinessException(cashCounterNotes.errorMsgList.Select(x => x.Msg).ToList(), HttpStatusCode.BadRequest);
            }
        }

        public async Task CompleteCashCounterWorkFlow(CashCounter cashCounter, CashCounterNotes notes)
        {
            var workflowParams = new WorkflowParams
            {
                ProcessTypeId = WorkflowConstants.ProcessType.Id,
                ProcessTypeValue = LmsCommonConstants.WorkFlow.CashCounterWorkFlow,
                ProcessRefId = cashCounter.Id,
                SourceRefNo = cashCounter.CashCounterRefNo,
                BaseEntity = cashCounter,
            };
            var (currentflowStep, newflowStep) = await _workflowWrapper.CompleteWorkflowStep(workflowParams);
            if (newflowStep == null) return;
            await SetCashCounterChildForNotes(newflowStep, cashCounter.Id, notes);
        }

        private async Task SetCashCounterChildForNotes(WorkflowElementStep newflowStep, long Id, CashCounterNotes notes)
        {
            var cashcounter = await _financeUow.CashCounterRepo.GetByIdAsync(Id, true);
            if (cashcounter == null) return;
            cashcounter.StatusValue = notes.StatusValue;

            await InsertCashCounterAssignedOfficerHistory(cashcounter, GetLatestAssignedOfficerHistory(newflowStep));
            await InsertCashCounterEmailHistory(cashcounter, GetLatestEmailHistory(newflowStep));
            InsertCashCounterStatusHistory(cashcounter, notes);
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

        public virtual void InsertCashCounterStatusHistory(CashCounter cashCounter, CashCounterNotes cashCounterNotes)
        {
            var status = cashCounter.CashCounterStatusHistories?
                .OrderByDescending(x => x.Id)
                .FirstOrDefault();
            if (status.CashCounterStatusValue != cashCounterNotes.StatusValue)
            {

                var cashCounterStatusHistory = new CashCounterStatusHistory();
                cashCounterStatusHistory.ChangedDate = DateTime.UtcNow;
                cashCounterStatusHistory.CashCounterStatusValue = cashCounter.StatusValue;
                cashCounterStatusHistory.ChangedBy = _userProfile.CurrentUser;

                cashCounter.CashCounterStatusHistories.Add(cashCounterStatusHistory);
            }
        }

        #endregion

        #region Load Cash counter Notes

        public virtual async Task<NotesDetailSectionDto> LoadCashCounterNotes(long cashCounterId)
        {
            if (cashCounterId == 0) throw new ArgumentOutOfRangeException(nameof(cashCounterId));

            var notes = await _financeUow.CashCounterNotesRepo.GetAllCashCounterNotesById(cashCounterId) ?? new NotesDetailSectionDto();
            bool hasData = notes.Items?.Any() ?? false;

            notes.Message.InfoMessage = _mapper.Map<uMessageDto>(await _financeUow.MessageRepo.GetMessageByNo(hasData ? 71 : 3, "CashCounter Notes"));
            return notes;
        }

        #endregion

        #region Screen Access, Self And ReAssign Screen

        public async Task<ScreenAccess> GetScreenAccess(long cashCounterId)
        {
            ScreenAccess screenAccess = new ScreenAccess();
            var cashCounter = await _financeUow.CashCounterRepo.GetCashCounterById(cashCounterId, true) ?? throw new BusinessException("Invalid Cash Counter Id");
            var user = await _financeUow.CashCounterRepo.GetLoggedInUserInformation(_userProfile.CurrentUser);

            screenAccess.IsCurrentUserAccess = (cashCounter.CashCounterAssignedOfficerHistories != null
                && cashCounter.CashCounterAssignedOfficerHistories.Count > 0
                && string.Equals(cashCounter.CashCounterAssignedOfficerHistories.OrderByDescending(x => x.Id).FirstOrDefault().AssignedOfficer, _userProfile.CurrentUser, StringComparison.OrdinalIgnoreCase)) ? true : false;

            screenAccess.SelfAssign = screenAccess.IsCurrentUserAccess == true ? false : await _s2SLogic.Admin.ValidateUserInConfiguredGroup(FinanceConstants.CashCounters.Status.Id, cashCounter.StatusValue, FinanceConstants.CashCounters.CashCounterGroups.AssignedTo, user.Id);

            screenAccess.ReAssign = await _s2SLogic.Admin.ValidateUserInConfiguredGroup(FinanceConstants.CashCounters.Status.Id, cashCounter.StatusValue, FinanceConstants.CashCounters.CashCounterGroups.ReAssign, user.Id);

            return screenAccess;
        }

        public async Task<AssignedOfficer> SelfAssign(AssignedOfficer request)
        {
            var user = request == null ? throw new ArgumentNullException(nameof(request))
                : await _s2SLogic.Admin.LoadUserInformationByUserLoginId(_userProfile.CurrentUser) ?? throw new BusinessException(await _financeUow.MessageRepo.GetMessageByNo(69), HttpStatusCode.BadRequest);
            if (await IsCurrentUserSameAsLastAssignedOfficer(request.ForeignKey, user.UserLoginId))
                throw new BusinessException(await _financeUow.MessageRepo.GetMessageByNo(47), HttpStatusCode.BadRequest);
            var cashCounter = await _financeUow.CashCounterRepo.GetCashCounterById(request.ForeignKey, false) ?? throw new BusinessException(await _financeUow.MessageRepo.GetMessageByNo(3), HttpStatusCode.BadRequest);
            await SelfAssignWorkFlowStep(cashCounter, request);
            await _financeUow.SaveChangesAsync();
            request.Message.InfoMessage = _mapper.Map<uMessageDto>(await _financeUow.MessageRepo.GetMessageByNo(76));
            return request;
        }

        public async Task<bool> IsCurrentUserSameAsLastAssignedOfficer(long cashCounterId, string userLoginId)
        {
            return await _financeUow.CashCounterAssignedCashierRepo
                           .Query(x => x.CashCounterId == cashCounterId)
                           .OrderByDescending(x => x.Id)
                           .Select(x => x.AssignedTo)
                           .FirstOrDefaultAsync() == userLoginId;
        }

        public async Task SelfAssignWorkFlowStep(CashCounter cashCounter, AssignedOfficer request)
        {
            WorkflowParams workflowParams = new WorkflowParams
            {
                ProcessTypeId = WorkflowConstants.ProcessType.Id,
                ProcessTypeValue = LmsCommonConstants.WorkFlow.CashCounterWorkFlow,
                ProcessRefId = cashCounter.Id,
                SourceRefNo = cashCounter.CashCounterRefNo,
                AssignToUserLoginId = _userProfile.CurrentUser
            };
            var workFlow = await _workflowWrapper.SelfAssignWorkflowStep(workflowParams) ?? throw new BusinessException(await _financeUow.MessageRepo.GetMessageByNo(3), HttpStatusCode.BadRequest);
            var existingrecord = await _financeUow.CashCounterRepo.GetCashCounterById(request.ForeignKey, true);
            await InsertCashCounterAssignedOfficerHistory(existingrecord, GetLatestAssignedOfficerHistory(workFlow));
            await InsertCashCounterEmailHistory(existingrecord, GetLatestEmailHistory(workFlow));
        }

        public async Task<AssignedOfficer> ReAssign(AssignedOfficer request)
        {
            var user = request == null ? throw new ArgumentNullException(nameof(request))
                : string.IsNullOrEmpty(request.AssignedToTheOfficer)
                ? throw new BusinessException("Assigned To Officer should not be null")
                : _s2SLogic.Admin.LoadUserInformationByUserLoginId(request.AssignedToTheOfficer) ?? throw new BusinessException(await _financeUow.MessageRepo.GetMessageByNo(69), HttpStatusCode.BadRequest);
            if (await IsCurrentUserSameAsLastAssignedOfficer(request.ForeignKey, request.AssignedToTheOfficer))
                throw new BusinessException(await _financeUow.MessageRepo.GetMessageByNo(47), HttpStatusCode.BadRequest);
            var cashCounter = await _financeUow.CashCounterRepo.GetCashCounterById(request.ForeignKey, false) ?? throw new BusinessException(await _financeUow.MessageRepo.GetMessageByNo(3), HttpStatusCode.BadRequest);
            await ReAssignWorkFlowStep(cashCounter, request);
            await _financeUow.SaveChangesAsync();
            request.Message.InfoMessage = _mapper.Map<uMessageDto>(await _financeUow.MessageRepo.GetMessageByNo(76));
            return request;
        }

        public async Task ReAssignWorkFlowStep(CashCounter cashCounter, AssignedOfficer request)
        {
            WorkflowParams workflowParams = new WorkflowParams
            {
                ProcessTypeId = WorkflowConstants.ProcessType.Id,
                ProcessTypeValue = LmsCommonConstants.WorkFlow.CashCounterWorkFlow,
                ProcessRefId = cashCounter.Id,
                SourceRefNo = cashCounter.CashCounterRefNo,
                AssignToUserLoginId = request.AssignedToTheOfficer,
            };
            var workFlow = await _workflowWrapper.AssignWorkflowStepToUser(workflowParams) ?? throw new BusinessException(await _financeUow.MessageRepo.GetMessageByNo(3), HttpStatusCode.BadRequest);
            var existingRecord = await _financeUow.CashCounterRepo.GetCashCounterById(cashCounter.Id, true);
            await InsertCashCounterAssignedOfficerHistory(existingRecord, GetLatestAssignedOfficerHistory(workFlow));
            await InsertCashCounterEmailHistory(existingRecord, GetLatestEmailHistory(workFlow));
        }

        #endregion

        #region Assigned Officer DDL

        public async Task<DDL> CashCounterAssignedOfficersDDL(string statusValue, string branchValue)
        {
            return new DDL
            {
                Key = "AssignedOfficersDDL",
                Value = await _s2SLogic.Admin.LoadAllUserByBranchAndConfigValues(statusValue, FinanceConstants.CashCounters.Status.Id,
                    FinanceConstants.CashCounters.CashCounterGroups.AssignedTo, _userProfile.CurrentUser, branchValue)
            };
        }

        #endregion

        #region Load Cash Counter Status Histories

        public virtual async Task<StatusHistorySectionDto> LoadCashCounterStatusHistories(long cashCounterId)
        {
            if (cashCounterId <= 0) throw new ArgumentOutOfRangeException(nameof(cashCounterId));

            var statusHistories = await _financeUow.CashCounterStatusHistoryRepo.GetAllCashCounterStatusHistoryById(cashCounterId);
            bool hasData = statusHistories.Items?.Any() ?? false;

            statusHistories.Message.InfoMessage = _mapper.Map<uMessageDto>(await _financeUow.MessageRepo.GetMessageByNo(hasData ? 71 : 3, "CashCounter Status Histories"));
            return statusHistories;
        }

        #endregion

        #region Load Cash Counter Email Histories

        public virtual async Task<EmailHistorySectionDto> LoadCashCounterEmailHistories(long cashCounterId)
        {
            if (cashCounterId <= 0) return new EmailHistorySectionDto();

            var cashCounterEmailHistory = await _financeUow.CashCounterEmailHistoryRepo.GetAllCashCounterEmailHistoryById(cashCounterId);

            bool hasData = cashCounterEmailHistory.Items?.Any() ?? false;

            cashCounterEmailHistory.Message.InfoMessage = _mapper.Map<uMessageDto>(await _financeUow.MessageRepo.GetMessageByNo(hasData ? 71 : 3, "CashCounter Email Histories"));

            return cashCounterEmailHistory;
        }

        #endregion

        #endregion

        #region Deposit Book Initial Data

        public virtual async Task<DDLData> CashCounterDepositBookInitialData()
        {
            DDLData dddData = new DDLData();
            Dictionary<int, string> _key = new Dictionary<int, string>()
            {
                { FinanceConstants.DepositBook.DepositBookStatus.Id, "DDLDepositBookStatus" }
            };

            return new DDLData { data = await _financeUow.ConfigValueRepo.LoadConfigDDLs(_key) };
        }

        #endregion

        #region Deposit Book Search Screen for Cash counter

        public virtual async Task<CashCounterDepositBookSearch> CreateCashCounterDepositBookSearch()
        {
            return new CashCounterDepositBookSearch();
        }

        public virtual async Task<SearchResult<CashCounterDepositBookSearchResults>> SearchCashCounterDepositBook(CashCounterDepositBookSearch request)
        {
            ArgumentNullException.ThrowIfNull(request, nameof(request));

            if (string.IsNullOrEmpty(request.OrderByColumnName))
                request.OrderByColumnName = nameof(CashCounterDepositBookSearchResults.Id);

            var result = await _financeUow.CashCounterDepositBookSearchRepo.SearchAsync(request);
            if (result != null)
            {
                result.Msg ??= new AppMessage();
                result.Msg.InfoMessage = result.TotalCount > 0
                    ? _mapper.Map(await _financeUow.MessageRepo.GetMessageByNo(4, result.TotalCount), result.Msg.InfoMessage)
                    : _mapper.Map(await _financeUow.MessageRepo.GetMessageByNo(3), result.Msg.InfoMessage);
                return result;
            }

            return new SearchResult<CashCounterDepositBookSearchResults>();
        }

        #endregion

        #region Load DepositBook

        public virtual async Task<CashCounterDepositBookSectionDto> LoadDepositBookByCashCounterId(long cashCounterId)
        {
            if (cashCounterId <= 0) throw new ArgumentOutOfRangeException(nameof(cashCounterId));

            var depositBooks = await _financeUow.DepositBookRepo.GetDepositBooksByCashCounterId(cashCounterId);

            depositBooks.Msg.InfoMessage = _mapper.Map<uMessageDto>(await _financeUow.MessageRepo.GetMessageByNo((depositBooks.Items.Any() ? 71 : 3), "Cash Counter Deposit Books"));
            return depositBooks;
        }

        #endregion

        #region Load Cash Counter Assigned Cashiers

        public virtual async Task<CashCounterAssignedCashiers> LoadCashCounterAssignedCashierByCashCounterId(long cashCounterId)
        {
            if (cashCounterId <= 0) throw new ArgumentOutOfRangeException(nameof(cashCounterId));

            var assignedCashier = await _financeUow.CashCounterAssignedCashierHistoryRepo.GetCashCounterAssignedCashierByCashCounterId(cashCounterId);

            assignedCashier.Msg.InfoMessage = _mapper.Map<uMessageDto>(await _financeUow.MessageRepo.GetMessageByNo((assignedCashier.Items.Any() ? 71 : 3), "CashCounter Assigned Cashier"));

            return assignedCashier;
        }

        #endregion

        #region Load Assigned Officer History By CashCounterId

        public virtual async Task<AssignedOfficerSectionDto> LoadAssignedOfficerHistoryByCashCounterId(long cashCounterId)
        {
            if (cashCounterId <= 0) throw new ArgumentOutOfRangeException(nameof(cashCounterId));

            var assignedOfficer = await _financeUow.CashCounterAssignedOfficerHistoryRepo.GetCashCounterAssignedOfficerHistoryByCashCounterId(cashCounterId);

            assignedOfficer.Message.InfoMessage = _mapper.Map<uMessageDto>(await _financeUow.MessageRepo.GetMessageByNo((assignedOfficer.Items.Any() ? 71 : 3), "CashCounter Assigned Officer"));

            return assignedOfficer;
        }

        #endregion
        #region  Operation Hour

        public virtual async Task<CashCounterOperationHourDto> GetOperationHourByOperationHourId(long operationHourId)
        {
            if (operationHourId == 0)
            {
                var message = await _financeUow.MessageRepo.GetMessageByNo(2, "Operation Hour Id");
                throw new BusinessException(message.Msg, HttpStatusCode.BadRequest);
            }

            var operationHour = await _financeUow.CashCounterTimingRepo.GetByIdAsync(operationHourId);

            if (operationHour == null)
            {
                var message = await _financeUow.MessageRepo.GetMessageByNo(70);
                throw new BusinessException(message.Msg, HttpStatusCode.BadRequest);
            }

            operationHour.infoMessge = await _financeUow.MessageRepo.GetMessageByNo(71);

            return _mapper.Map<CashCounterOperationHourDto>(operationHour);
        }

        public virtual async Task<CashCounterOperationHourDto> SaveOperationHour(CashCounterOperationHourDto request)
        {
            ArgumentNullException.ThrowIfNull(request, nameof(request));

            SetCurrentDateForOperationHours(request);

            var operationHour = _mapper.Map<CashCounterTiming>(request);

            await ValidateOperationHour(operationHour);

            if (operationHour.HasError)
                return _mapper.Map<CashCounterOperationHourDto>(operationHour);

            operationHour = operationHour.Id > 0 ? await _financeUow.CashCounterTimingRepo.UpdateOperationHourAsync(request)
                    : await _financeUow.CashCounterTimingRepo.InsertOperationHourAsync(operationHour);

            await _financeUow.SaveChangesAsync();

            return _mapper.Map<CashCounterOperationHourDto>(operationHour);
        }

        public virtual async Task SetCurrentDateForOperationHours(CashCounterOperationHourDto request)
        {
            var times = new HashSet<DateTime>
            {
                request.StartTime.Value,
                request.EndTime.Value,
                request.BreakStartTime.Value,
                request.BreakEndTime.Value
            };

            string timeFromConfig = times.ToString();
            TimeSpan configTime = TimeSpan.Parse(timeFromConfig);
        }

        private async Task ValidateOperationHour(CashCounterTiming operationHour)
        {
            async Task AddErrorIf(Func<bool> condition, string fieldName)
            {
                if (condition())
                    operationHour.errorMsgList.Add(await _financeUow.MessageRepo.GetMessageByNo(2, fieldName));

            }

            await AddErrorIf(() => operationHour.StartTime == DateTime.MinValue || operationHour.StartTime == DateTime.MaxValue, "Work Start Time");
            await AddErrorIf(() => operationHour.EndTime == DateTime.MinValue || operationHour.EndTime == DateTime.MaxValue, "Work End Time");
            await AddErrorIf(() => operationHour.BreakStartTime == DateTime.MinValue || operationHour.BreakStartTime == DateTime.MaxValue, "Break Start Time");
            await AddErrorIf(() => operationHour.BreakEndTime == DateTime.MinValue || operationHour.BreakEndTime == DateTime.MaxValue, "Break End Time");

            if (operationHour.HasError)
            {
                throw new BusinessException(operationHour.errorMsgList.Select(x => x.Msg).ToList(), HttpStatusCode.BadRequest);
            }
        }

        public virtual async Task<CashCounteroperatonHoursDto> GetAllOperationHoursBasedOnCashCounterId(long CashCounterId)
        {
            var operationHours = await _financeUow.CashCounterTimingRepo.GetOperationHoursBasedOnCashCounterId(CashCounterId);
            operationHours.Msg.InfoMessage = _mapper.Map<uMessageDto>(await _financeUow.MessageRepo.GetMessageByNo((operationHours.CashCounterTimings.Any() ? 2991 : 2992), "Operation Hours"));
            return operationHours;
        }

        public async Task<CashCounteroperatonHoursDto> SaveOperationHours(CashCounteroperatonHoursDto request)
        {
            ArgumentNullException.ThrowIfNull(request, nameof(request));

            var response = new CashCounteroperatonHoursDto();
            bool isUpdated = false;
            uMessage insertedMessage = new uMessage();

            foreach (var field in request.CashCounterTimings)
            {
                bool isInserted;
                field.CashCounterId = request.CashCounterId;
                SetCurrentDateForOperationHours(field);

                var operationHour = _mapper.Map<CashCounterTiming>(field);

                await ValidateOperationHour(operationHour);

                if (operationHour.HasError)
                    throw new BusinessException(request.Msg.ErrorMessage.Select(x => x.Msg), HttpStatusCode.BadRequest);

                if (operationHour.Id > 0)
                {
                    var existingRecord = await _financeUow.CashCounterTimingRepo.GetByIdAsync(operationHour.Id);
                    if (existingRecord == null) throw new BusinessException("Operation Hour record not found.");

                    bool hasChanges = !AreEqual(existingRecord, operationHour);

                    operationHour.Day = existingRecord.Day;

                    if (hasChanges)
                    {
                        operationHour = await _financeUow.CashCounterTimingRepo.UpdateOperationHourAsync(field);
                        await _financeUow.SaveChangesAsync();

                        isUpdated = true;
                    }
                }
                else
                {
                    await _financeUow.CashCounterTimingRepo.InsertOperationHourAsync(operationHour);
                    await _financeUow.SaveChangesAsync();
                    field.Id = operationHour.Id;
                    isInserted = true;
                    insertedMessage = operationHour.infoMessge ?? new uMessage();
                }

                var dto = _mapper.Map<CashCounterOperationHourDto>(operationHour);

                response.CashCounterTimings.Add(dto);
            }

            response.Msg.InfoMessage = _mapper.Map<uMessageDto>(isUpdated
                        ? await _financeUow.MessageRepo.GetMessageByNo(76)
                        : await _financeUow.MessageRepo.GetMessageByNo(78));

            return response;
        }

        private bool AreEqual(CashCounterTiming existing, CashCounterTiming incoming)
        {
            if (existing == null || incoming == null)
                return false;

            return existing.StartTime == incoming.StartTime
                && existing.EndTime == incoming.EndTime
                && existing.BreakStartTime == incoming.BreakStartTime
                && existing.BreakEndTime == incoming.BreakEndTime
                && existing.IsHoliday == incoming.IsHoliday;
        }

        public virtual async Task<CashCounterDto> GetCashCounter(long cashCounterId)
        {
            if (cashCounterId == 0)
            {
                var message = await _financeUow.MessageRepo.GetMessageByNo(2, "Cash Counter Id");
                throw new BusinessException(message.Msg, HttpStatusCode.BadRequest);
            }

            var cashCounter = await _financeUow.CashCounterRepo.FetchCashCounterWithOfficerHistory(cashCounterId);
            if (cashCounter == null)
            {
                var message = await _financeUow.MessageRepo.GetMessageByNo(70);
                throw new BusinessException(message.Msg, HttpStatusCode.BadRequest);
            }

            cashCounter.infoMessge = await _financeUow.MessageRepo.GetMessageByNo(71);

            return _mapper.Map<CashCounterDto>(cashCounter);
        }
        #endregion
    }
}
