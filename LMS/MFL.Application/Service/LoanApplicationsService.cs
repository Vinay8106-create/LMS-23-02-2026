using AutoMapper;
using Galaxy.Domain.Exceptions;
using Galaxy.Domain.Models;
using Galaxy.Dto;
using Galaxy.Workflow.Constants;
using Galaxy.Workflow.Runtime.Domain.Models;
using Google.Protobuf;
using ITGAdmin.Constant.Constants;
using LMS.Constants;
using LMS.Dto;
using LMS.Dto.LoanApplications.Model.LoanApplicant;
using LMS.Dto.LoanApplications.Model.LoanApplication;
using LMS.S2SLogic;
using LMS.Utility;
using LoanMasterModule.Domain;
using Master.Application;
using Master.Domain;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Net;
using System.Threading.Tasks;

namespace LoanMasterModule.Application
{
    public class LoanApplicationsService : ILoanApplicationsService
    {
        private readonly ILoanMasterDraftUow _iLoanMasterDraftUow;
        private readonly ILoanApplicationUow _iLoanApplicationUow;
        private readonly IMapper _mapper;
        private readonly BaseRequestProfile _userProfile;
        private readonly IWorkFlowWrapper _workflowWrapper;
        private readonly IS2SLogic _s2SLogic;
        private readonly IAddressService _addressService;
        private readonly IDocumentFileService _idocumentFileService;

        public LoanApplicationsService(IMapper mapper, BaseRequestProfile baseRequestProfile, ILoanMasterDraftUow loanMasterDraftUow, ILoanApplicationUow LoanApplicationUow, IWorkFlowWrapper workflowWrapper, IS2SLogic s2SLogic, IAddressService addressService, IDocumentFileService idocumentFileService)
        {
            _iLoanApplicationUow = LoanApplicationUow;
            _mapper = mapper;
            _userProfile = baseRequestProfile;
            _workflowWrapper = workflowWrapper;
            _s2SLogic = s2SLogic;
            _iLoanMasterDraftUow = loanMasterDraftUow;
            _addressService = addressService;
            _idocumentFileService = idocumentFileService;
        }

        #region Loan Eligibility

        public virtual async Task<LoanEligibilityDto> CreateLoanEligibility()
        {
            return new LoanEligibilityDto();
        }

        public virtual async Task<LoanEligibilityDto> SaveLoanEligibility(LoanEligibilityDto loanEligibilityDto)
        {
            var loanMaster = await _iLoanMasterDraftUow.LoanMasterRepo.GetLoanMasterById(loanEligibilityDto.LoanEligibilityCheck.LoanMasterId) ?? throw new BusinessException(await _iLoanApplicationUow.MessageRepo.GetMessageByNo(3), HttpStatusCode.BadRequest);
            var loanMasterDetail = loanMaster.LoanMasterDetails?.FirstOrDefault() ?? throw new BusinessException("Loan configuration not found.");
            var loanAmount = loanEligibilityDto.LoanEligibilityCheck.LoanAmount;
            if (loanAmount > 0 && loanAmount < loanMasterDetail.MinLoanAmount || loanAmount > loanMasterDetail.MaxLoanAmount)
                throw new BusinessException($"Loan Amount must be between {loanMasterDetail.MinLoanAmount} and {loanMasterDetail.MaxLoanAmount}.");
            var customer = _mapper.Map<LoanEligibilityCustomer>(loanEligibilityDto.LoanEligibilityCustomer);
            var check = _mapper.Map<LoanEligibilityCheck>(loanEligibilityDto.LoanEligibilityCheck);
            await _iLoanMasterDraftUow.LoanEligibilityCustomerRepo.AddAsync(customer);
            await _iLoanMasterDraftUow.SaveChangesAsync();
            check.SurplusAmount = GetSurplusAmount(check);
            check.LoanEligibilityCustomerId = customer.Id;
            check.IsEligible = IsEligible(loanMasterDetail, check);
            if (loanMaster is not null)
                check.IsApplied = 'Y';
            else
                check.IsApplied = 'N';
            await _iLoanMasterDraftUow.LoanEligibilityCheckRepo.AddAsync(check);
            await _iLoanMasterDraftUow.SaveChangesAsync();

            return new LoanEligibilityDto
            {
                LoanEligibilityCustomer = _mapper.Map<LoanEligibilityCustomerDto>(customer),
                LoanEligibilityCheck = _mapper.Map<LoanEligibilityCheckDto>(check),
            };
        }

        public char IsEligible(LoanMasterDetail loanMasterDetail, LoanEligibilityCheck loanEligibilityCheck)
        {
            var interestRate = (loanMasterDetail.MinInterestRate != 0 ? loanMasterDetail.MinInterestRate : loanMasterDetail.FixedInterestRate) / 100M;
            var monthlyInterestRate = interestRate / 12M;
            decimal power = 1M;
            for (int i = 0; i < loanEligibilityCheck.LoanTenure; i++)
            {
                power *= (1 + monthlyInterestRate);
            }
            decimal MonthlyEMi = (monthlyInterestRate * power) / (power - 1) * loanEligibilityCheck.LoanAmount;
            loanEligibilityCheck.MonthlyEMI = Decimal.Round((MonthlyEMi), 2);
            var TotalRepaymentAmount = MonthlyEMi * loanEligibilityCheck.LoanTenure;
            var remainingSurplusAmount = loanEligibilityCheck.SurplusAmount - loanEligibilityCheck.MonthlyEMI;
            if (remainingSurplusAmount > 0) return 'Y';
            else return 'N';
        }

        private decimal GetSurplusAmount(LoanEligibilityCheck check)
        {
            var incomes = new[]
            {
                check.PrimaryIncome,
                check.SecondaryIncome,
                check.OtherIncome
            };
            if (!incomes.Any(x => x is > 0))
                throw new BusinessException("All income values cannot be zero.");
            var expenses = new[]
            {
                check.Groceries,
                check.Rent,
                check.Electricity,
                check.Telephone,
                check.Water,
                check.HouseKeeping,
                check.SchoolFees,
                check.Travelling,
                check.Entertainment,
                check.Internet,
                check.Donation,
                check.ForCourts,
                check.CarpenterFinance,
                check.OtherHirePurchases,
                check.LifeInsurance,
                check.VehicleInsurance,
                check.PropertyInsurance,
                check.CreditCard,
                check.OtherLoan
            };
            if (!expenses.Any(x => x is > 0))
                throw new BusinessException("All expense values cannot be zero.");
            decimal totalIncome = incomes.Sum(x => x ?? 0);
            decimal totalExpense = expenses.Sum(x => x ?? 0);
            decimal surplusAmount = totalIncome - totalExpense;
            if (surplusAmount <= 0) throw new BusinessException("Surplus Amount is not eligible.");

            return surplusAmount;
        }

        public async Task<LoanEligibilityDto> OpenLoanEligibility(long loanEligibilityCustomerId)
        {
            var loanEligibility = await _iLoanMasterDraftUow.LoanEligibilityCustomerRepo.GetCustomerWithEligibilityCheck(loanEligibilityCustomerId) ?? throw new BusinessException("Loan eligibility customer not found.");

            return new LoanEligibilityDto
            {
                LoanEligibilityCustomer = _mapper.Map<LoanEligibilityCustomerDto>(loanEligibility.LoanEligibilityCustomer),
                LoanEligibilityCheck = _mapper.Map<LoanEligibilityCheckDto>(loanEligibility)
            };
        }

        public async Task<LoanEligibilityDetailDto> GetLoanEligibilityDetails(string request)
        {
            var loanMasterDetail = await _iLoanMasterDraftUow.LoanMasterRepo.GetLoanMasterByLoanTypeValue(request) ?? throw new BusinessException("Invalid Loan Master.");
            return new LoanEligibilityDetailDto
            {
                LoanMasterId = loanMasterDetail.LoanMasterId,
                LoanCode = loanMasterDetail.LoanMaster.LoanCode,
                MinInterestRate = loanMasterDetail.MinInterestRate,
                MaxInterestRate = loanMasterDetail.MaxInterestRate,
                FixedInterestRate = loanMasterDetail.FixedInterestRate,
                MinLoanAmount = loanMasterDetail.MinLoanAmount,
                MaxLoanAmount = loanMasterDetail.MaxLoanAmount,
                FixedLoanAmount = loanMasterDetail.FixedLoanAmount
            };
        }

        #endregion

        #region Loan Application

        public virtual async Task<DDLData> GetLoanApplicationInitialData()
        {
            Dictionary<int, string> _keyValueMapping = new Dictionary<int, string>
            {
                { LoanApplicationConstants.LoanApplicationConst.LoanTypeId,"DDLLoanType" },
                { LoanApplicationConstants.LoanApplicationConst.ApplicationTypeId,"DDLApplicationType" },
                { LoanApplicationConstants.LoanApplicationConst.ApplicationStatusId,"DDLApplicationStatus" },
                { LoanApplicationConstants.LoanApplicationConst.LoanApplicationCategoryId,"DDLLoanApplicationCategory" },
                { LoanApplicationConstants.LoanApplicationConst.InterestCalculationTypeId,"DDLInterestCalculationType" },
                { LoanApplicationConstants.LoanApplicationConst.ApplicationSubTypeId,"DDLApplicationSubType" },
                { LoanApplicationConstants.LoanApplicationConst.MemberTypeId,"DDLMemberType" },
                { LoanApplicationConstants.LoanApplicationConst.GenderId,"DDLGender" },
                { LoanApplicationConstants.LoanApplicationConst.MaritalStatusId,"DDLMaritalStatus" },
                { LoanApplicationConstants.LoanApplicationConst.AccountTypeId,"DDLAccountType" },
                { LoanApplicationConstants.LoanApplicationConst.PaymentModeId,"DDLPaymentMode" },
                { LoanApplicationConstants.LoanApplicationConst.LoanPaymentStatusId,"DDLLoanPaymentStatus" },
                { LoanApplicationConstants.LoanApplicationConst.CheckListId,"DDLCheckList" },
                { LoanApplicationConstants.LoanApplicationConst.DocumentTypeId,"DDLDocumentType" },
                { LoanApplicationConstants.LoanApplicationConst.ApplicantRelationshipId,"DDLApplicantRelationship" },
                { LoanApplicationConstants.LoanApplicationConst.CurrencyTypeId,"DDLCurrencyType" },
                { LoanApplicationConstants.LoanApplicationConst.RepaymentModeId,"DDLRepaymentMode" },
            };
            return new DDLData { data = await _iLoanMasterDraftUow.ConfigValueRepo.LoadConfigDDLs(_keyValueMapping) };
        }
        public virtual async Task<LoanApplicationSearch> GetLoanApplicationSearch()
        {
            return new LoanApplicationSearch();
        }

        public virtual async Task<SearchResult<LoanApplicationSearchResults>> SearchLoanApplication(LoanApplicationSearch request)
        {
            ArgumentNullException.ThrowIfNull(request, nameof(request));
            if (string.IsNullOrEmpty(request.OrderByColumnName))
                request.OrderByColumnName = nameof(LoanApplicationSearchResults.LoanApplicationId);

            var result = await _iLoanMasterDraftUow.LoanApplicationSearchRepo.SearchAsync(request);
            if (result != null)
            {
                result.Msg ??= new AppMessage();
                result.Msg.InfoMessage = result.TotalCount > 0
                    ? _mapper.Map(await _iLoanMasterDraftUow.MessageRepo.GetMessageByNo(4, result.TotalCount), result.Msg.InfoMessage)
                    : _mapper.Map(await _iLoanMasterDraftUow.MessageRepo.GetMessageByNo(3), result.Msg.InfoMessage);
                return result;
            }
            return new SearchResult<LoanApplicationSearchResults>();
        }

        public virtual async Task<LoanApplicationDto> CreateLoanApplication()
        {
            return _mapper.Map<LoanApplicationDto>(new LoanApplication
            {
                ReceivedBy = _userProfile.CurrentUser,
                EnteredBy = _userProfile.CurrentUser

            });
        }


        public virtual async Task<LoanApplicationDto> SaveLoanApplication(LoanApplicationDto request)
        {
            try
            {
                ArgumentNullException.ThrowIfNull(nameof(request));
                var loanApplication = _mapper.Map<LoanApplication>(request);
                await ValidateMandatoryFields(loanApplication);
                await IsUserValidToCreate(loanApplication);
                var result = loanApplication.Id > 0 ? await UpdateLoanApplicationAsync(loanApplication) : await InsertLoanApplication(loanApplication);
                if (result.Id == 0)
                {
                    await SaveLoanApplicationWithChild(result);
                    await _iLoanApplicationUow.SaveChangesAsync();
                    await InitiateLoanApplicationWorkflow(result);
                }
                return _mapper.Map<LoanApplicationDto>(result);
            }
            catch (Exception ex)
            {
                throw new BusinessException(ex.Message);
            }
        }

        private async Task ValidateMandatoryFields(LoanApplication request)
        {
            await AddErrorIf(() => string.IsNullOrWhiteSpace(request.LoanApplicationCategoryValue), "Category");
            await AddErrorIf(() => string.IsNullOrWhiteSpace(request.ApplicationTypeValue), "Application Type");
            await AddErrorIf(() => string.IsNullOrWhiteSpace(request.ApplicationSubTypeValue), "Application Sub Type");
            await AddErrorIf(() => request.LoanMasterId == 0, "Loan Type");
            await AddErrorIf(() => string.IsNullOrWhiteSpace(request.LoanCode), "Loan Code");
            await AddErrorIf(() => string.IsNullOrWhiteSpace(request.ReceivedModeValue), "Received Mode");
            await AddErrorIf(() => string.IsNullOrWhiteSpace(request.ReceivedBy), "Received By");
            await AddErrorIf(() => string.IsNullOrWhiteSpace(Convert.ToString(request.ReceivedDate)), "Received Date");
            await AddErrorIf(() => string.IsNullOrWhiteSpace(request.AppliedBy), "Applied By");
            await AddErrorIf(() => string.IsNullOrWhiteSpace(Convert.ToString(request.AppliedDate)), "Received Date");

            async Task AddErrorIf(Func<bool> condition, string fieldName)
            {
                if (condition())
                    request.errorMsgList.Add(await _iLoanMasterDraftUow.MessageRepo.GetMessageByNo(2, fieldName));
            }

            if (request.HasError)
                throw new BusinessException(request.errorMsgList.Select(x => x.Msg).ToList(), HttpStatusCode.BadRequest);
        }

        public async Task<LoanApplication> InsertLoanApplication(LoanApplication loanApplication)
        {
            await _iLoanApplicationUow.LoanApplicationRepo.AddAsync(loanApplication);
            return loanApplication;
        }

        private async Task<LoanApplication> UpdateLoanApplicationAsync(LoanApplication request)
        {
            LoanApplication loanApplication = await _iLoanApplicationUow.LoanApplicationRepo.GetLoanApplicationById(request.Id, true);
            if (loanApplication != null)
            {
                loanApplication = _mapper.Map(request, loanApplication);
                await _iLoanMasterDraftUow.SaveChangesAsync();
            }
            return loanApplication ?? request;
        }


        private async Task IsUserValidToCreate(LoanApplication loanApplication)
        {
            var user = await _iLoanApplicationUow.LoanApplicationRepo.GetLoggedInUserInformation(_userProfile.CurrentUser);
            if (!await _s2SLogic.Admin.ValidateUserInConfiguredGroup(LoanApplicationConstants.LoanApplicationConst.ApplicationStatusId, loanApplication.ApplicationStatusValue, LoanMasterConstants.LoanMasterDraft.AssignedTo, user.Id))
                throw new BusinessException(await _iLoanMasterDraftUow.MessageRepo.GetMessageByNo(1001), HttpStatusCode.BadRequest);
        }

        public async Task InitiateLoanApplicationWorkflow(LoanApplication request)
        {
            var workflowParams = new WorkflowParams
            {
                ProcessTypeId = WorkflowConstants.ProcessType.Id,
                ProcessTypeValue = LoanApplicationConstants.LoanApplicationConst.LoanApplicationWorkFlow,
                ProcessRefId = request.Id,
                SourceRefNo = request.LoanCode,
                AssignToInitiator = CommonConstants.True,
                AssignByWorkLoad = CommonConstants.True
            };
            var workflow = await _workflowWrapper.InitiateWorkflow(workflowParams);
            if (workflow == null) return;
            await SetLoanApplicationChilds(workflow, request.Id);
        }

        private async Task SetLoanApplicationChilds(Workflows workflow, long Id)
        {
            var loanApplication = await _iLoanApplicationUow.LoanApplicationRepo.GetByIdAsync(Id, true);
            if (loanApplication == null) return;
            await InsertLoanApplicationAssignedOfficerHistory(loanApplication, GetLatestAssignedOfficerHistory(workflow));
            await InsertLoanApplicationEmailHistory(loanApplication, GetLatestEmailHistory(workflow));
            await InsertLoanApplicationStatusHistory(loanApplication);
            await _iLoanMasterDraftUow.SaveChangesAsync();
        }

        private async Task InsertLoanApplicationAssignedOfficerHistory(LoanApplication loanApplication, WorkflowElementStepAssignedHistory? workflowElementStepAssignedHistory)
        {
            var user = await _iLoanApplicationUow.LoanApplicationRepo.GetLoggedInUserInformation(_userProfile.CurrentUser);

            if (workflowElementStepAssignedHistory is not null)
            {
                var loanApplicationAssignedOfficer = new LoanApplicationAssignedOfficer
                {
                    AssignedToOfficer = workflowElementStepAssignedHistory.AssignedTo,
                    StatusId = loanApplication.ApplicationStatusId,
                    StatusValue = loanApplication.ApplicationStatusValue ?? string.Empty,
                    AssignedByOfficer = _userProfile.CurrentUser,
                    AssignedDate = workflowElementStepAssignedHistory.AssignedDatetime,
                    BranchId = user.BranchId.Value,
                    BranchValue = user.BranchValue
                };

                loanApplication.LoanApplicationAssignedOfficers ??= new Collection<LoanApplicationAssignedOfficer>();
                loanApplication.LoanApplicationAssignedOfficers.Add(loanApplicationAssignedOfficer);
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

        private async Task InsertLoanApplicationEmailHistory(LoanApplication loanApplication, WorkflowElementStepEmailHistory? workflowElementStepEmailHistory)
        {
            if (workflowElementStepEmailHistory is not null)
            {
                LoanApplicationEmailHistory loanApplicationEmailHistory = new LoanApplicationEmailHistory();
                loanApplicationEmailHistory.CommunicationTrackingId = workflowElementStepEmailHistory.CommunicationTrackingId;
                loanApplicationEmailHistory.SentBy = _userProfile.CurrentUser;
                loanApplicationEmailHistory.SentDate = workflowElementStepEmailHistory.SentDate ?? DateTime.UtcNow;
                loanApplication.LoanApplicationEmailHistories ??= new Collection<LoanApplicationEmailHistory>();
                loanApplication.LoanApplicationEmailHistories.Add(loanApplicationEmailHistory);
            }
        }

        private WorkflowElementStepEmailHistory? GetLatestEmailHistory(Workflows entity)
        {
            var lastWorkflowElementStep = entity.WorkflowElementSteps.OrderByDescending(x => x.Id).FirstOrDefault();
            if (lastWorkflowElementStep == null || lastWorkflowElementStep.WorkflowElementStepEmailHistories == null) return null;
            return lastWorkflowElementStep.WorkflowElementStepEmailHistories.OrderByDescending(x => x.Id).FirstOrDefault();
        }

        public async Task InsertLoanApplicationStatusHistory(LoanApplication loanApplication)
        {
            bool statusHistory = false;
            if (loanApplication.Id > 0)
            {
                var existingRecord = await _iLoanApplicationUow.LoanApplicationRepo.GetLoanApplicationById(loanApplication.Id, false);
                if (existingRecord != null || !string.Equals(existingRecord.ApplicationStatusValue, loanApplication.ApplicationStatusValue))
                    statusHistory = true;
            }
            else
                statusHistory = true;
            if (statusHistory)
            {
                LoanApplicationStatusHistory loanApplicationStatusHistory = new LoanApplicationStatusHistory();
                loanApplicationStatusHistory.ChangedDate = DateTime.UtcNow;
                loanApplicationStatusHistory.StatusValue = loanApplication.ApplicationStatusValue ?? string.Empty;
                loanApplicationStatusHistory.ChangedBy = _userProfile.CurrentUser;
                loanApplication.LoanApplicationStatusHistories ??= new Collection<LoanApplicationStatusHistory>();
                loanApplication.LoanApplicationStatusHistories.Add(loanApplicationStatusHistory);
            }
        }

        private async Task SaveLoanApplicationWithChild(LoanApplication loanApplication)
        {
            var loanMaster = await _iLoanMasterDraftUow.LoanMasterRepo.GetLoanMasterById(loanApplication.LoanMasterId) ?? throw new BusinessException("Loan master not found");
            var loanMasterDetail = loanMaster.LoanMasterDetails?
                .Where(x =>
                    x.LoanApplicationTypeValue == loanApplication.ApplicationTypeValue &&
                    x.LoanApplicationSubTypeValue == loanApplication.ApplicationSubTypeValue &&
                    (loanApplication.MemberTypeValue == null ? x.MemberTypeValue == null : x.MemberTypeValue == loanApplication.MemberTypeValue))
                .OrderByDescending(x => x.Id)
                .FirstOrDefault() ?? throw new BusinessException("Loan configuration not found.");

            loanApplication.LoanMasterId = loanMaster.Id;
            loanApplication.LoanCode = loanMaster.LoanCode;
            loanApplication.MoratoriumPeriodInYear = loanMasterDetail.MoratoriaumPeriodInYear;
            loanApplication.MoratoriumPeriodInMonth = loanMasterDetail.MoratoriaumPeriodInMonth;
            loanApplication.MoratoriumPeriodInDays = loanMasterDetail.MoratoriaumPeriodInDays;
            loanApplication.InterestCalculationTypeId = loanMasterDetail.InterestCalculationTypeId;
            loanApplication.InterestCalculationTypeValue = loanMasterDetail.InterestCalculationTypeValue;
            loanApplication.InterestRate = loanMasterDetail.FixedInterestRate;
            loanApplication.LoanApplicationNo ??= await _iLoanApplicationUow.LoanApplicationRepo.GenerateLoanApplicationReferenceNo();
            await SaveLoanApplicationChild(loanApplication);
        }

        public async Task SaveLoanApplicationChild(LoanApplication loanApplication)
        {
            loanApplication.LoanApplicationFees ??= new Collection<LoanApplicationFees>();
            loanApplication.LoanApplicationDocuments ??= new Collection<Domain.LoanApplicationDocuments>();
            loanApplication.LoanApplicationCheckLists ??= new Collection<LoanApplicationCheckList>();
            loanApplication.LoanApplicationAmountTypes ??= new Collection<LoanApplicationAmountType>();

            var loanApplicationFees = await _iLoanApplicationUow.LoanApplicationRepo.GetLoanApplicationFeesAsync(loanApplication);
            foreach (var applicationFees in loanApplicationFees)
                loanApplication.LoanApplicationFees.Add(new LoanApplicationFees(applicationFees));
            var loanApplicationDocuments = await _iLoanApplicationUow.LoanApplicationRepo.GetLoanApplicationDocumentsAsync(loanApplication);
            foreach (var applicationDocuments in loanApplicationDocuments)
                loanApplication.LoanApplicationDocuments.Add(new Domain.LoanApplicationDocuments(applicationDocuments));
            var loanApplicationCheckLists = await _iLoanApplicationUow.LoanApplicationRepo.GetLoanApplicationCheckListsAsync(loanApplication);
            foreach (var applicationCheckLists in loanApplicationCheckLists)
                loanApplication.LoanApplicationCheckLists.Add(new LoanApplicationCheckList(applicationCheckLists));
            var loanApplicationAmountTypes = await _iLoanApplicationUow.LoanApplicationRepo.GetLoanApplicationAmountTypesAsync(loanApplication);
            foreach (var applicationAmountTypes in loanApplicationAmountTypes)
                loanApplication.LoanApplicationAmountTypes.Add(new LoanApplicationAmountType(applicationAmountTypes));
        }

        public async Task<LoanApplicationDto> OpenLoanApplication(long loanApplicationId)
        {
            ArgumentNullException.ThrowIfNull("Id is null");
            var loanApplication = await _iLoanApplicationUow.LoanApplicationRepo.GetLoanApplicationWithLoanMasterDetailsById(loanApplicationId);
            var result = _mapper.Map<LoanApplicationDto>(loanApplication);
            return result;
        }
        #endregion

        #region Loan Application CheckList

        public async Task<LoanApplicationCheckListSectionDto> LoadLoanApplicationCheckList(long loanApplicationId)
        {
            if (loanApplicationId <= 0) throw new BusinessException("ID should not be empty");
            return await _iLoanApplicationUow.LoanApplicationCheckListRepo.GetAllLoanApplicationCheckListByIdAsync(loanApplicationId);
        }

        public async Task<LoanApplicationCheckListSectionDto> SaveLoanApplicationCheckList(LoanApplicationCheckListDto request)
        {
            if (request is null) throw new BusinessException(nameof(request));
            var existingRecord = await _iLoanApplicationUow.LoanApplicationCheckListRepo.GetLoanApplicationCheckListByIdAsync(request.Id, true) ?? throw new BusinessException("Record is not found");
            var dbValue = existingRecord.CheckedValue ?? 'N';
            var requestValue = request.CheckedValue ?? 'N';
            if (dbValue == requestValue) throw new BusinessException("Already Checked in table");
            if (requestValue == 'Y')
            {
                existingRecord.CheckedValue = 'Y';
                existingRecord.CheckedBy = _userProfile.CurrentUser;
                existingRecord.CheckedDate = DateTime.UtcNow;
            }
            else existingRecord.CheckedValue = 'N';
            await _iLoanApplicationUow.SaveChangesAsync();
            return await _iLoanApplicationUow.LoanApplicationCheckListRepo.GetAllLoanApplicationCheckListByIdAsync(existingRecord.LoanApplicationId!.Value);

        }


        #endregion

        #region Loan Application Documents

        public async Task<LoanApplicationDocumentsDto> OpenLoanApplicationDocument(long loanApplicationDocumentId)
        {
            if (loanApplicationDocumentId is 0) throw new BusinessException("ID should not be empty");
            return _mapper.Map<LoanApplicationDocumentsDto>((object)await _iLoanApplicationUow.LoanApplicationDocumentsRepo.GetLoanApplicationDocumentById(loanApplicationDocumentId, false));
        }

        public async Task<LoanApplicationDocumentsSectionDto> LoadLoanApplicationDocuments(long loanApplicationId)
        {
            if (loanApplicationId <= 0) throw new BusinessException("ID should not be empty");
            return await _iLoanApplicationUow.LoanApplicationDocumentsRepo.GetAllLoanApplicationDocumentsByIdAsync(loanApplicationId);
        }


        public virtual async Task<SuccessResponse> SaveLoanApplicationDocument(UploadLoanApplicationDocumentDto request)
        {
            if (request == null || request.DocumentFile == null) throw new BusinessException(nameof(request));
            try
            {
                var loanApplicationdocument = _mapper.Map<LoanApplicationDocuments>(request);

                request.DocumentFile.RelativePath = await GetRelativePath(request.LoanApplicationDocumentId);
                loanApplicationdocument.DocumentId = (await _idocumentFileService.SaveDocumentFile(request.DocumentFile)).Id;
                loanApplicationdocument.UpdatedBy = _userProfile.CurrentUser;

                loanApplicationdocument = loanApplicationdocument.Id > 0 ? await UpdateLoanApplicationDocumentAsync(loanApplicationdocument) : await InsertLoanApplicationDocumentAsync(loanApplicationdocument);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return new SuccessResponse { IsUploaded = CommonConstants.True };
        }

        public virtual async Task<LoanApplicationDocuments> InsertLoanApplicationDocumentAsync(LoanApplicationDocuments loanApplicationdocument)
        {
            await _iLoanApplicationUow.LoanApplicationDocumentsRepo.AddAsync(loanApplicationdocument);
            await _iLoanApplicationUow.SaveChangesAsync();
            return loanApplicationdocument;
        }


        public virtual async Task<string?> GetRelativePath(long Id)
        {
            var attachmentFolder = await GetAttachmentPathFolder();
            attachmentFolder = attachmentFolder + "\\" + "LoanApplication" + "\\" + Id;

            return attachmentFolder;
        }

        public virtual async Task<string> GetAttachmentPathFolder()
        {
            var metaDataValue = await _iLoanApplicationUow.ConfigMetaDataRepo.GetConfigMetadataValueByIdAndConstantAndMetadataName(LoanApplicationConstants.AttachmentPath.AttacthMentPathID, LoanApplicationConstants.AttachmentPath.AttachmentFolder,
                LoanApplicationConstants.AttachmentPath.AttachmentFolderMetadataName);
            return metaDataValue ?? string.Empty;
        }

        public virtual async Task<LoanApplicationDocuments> UpdateLoanApplicationDocumentAsync(LoanApplicationDocuments loanApplicationdocument)
        {
            if (loanApplicationdocument is not null)
            {
                await _iLoanApplicationUow.SaveChangesAsync();
                return loanApplicationdocument;
            }
            return new();
        }


        //public virtual async Task<LoanApplicationDocumentsDto> ApproveLoanApplicationDocument(LoanApplicationDocumentsDto request) {
        //    if (request == null) throw new BusinessException(nameof(request));

        //    var existingRecord = await _iLoanApplicationUow.LoanApplicationDocumentsRepo.GetLoanApplicationDocumentById(request.LoanApplicationId, CommonConstants.True) ?? new LoanApplicationDocuments();

        //    existingRecord = existingRecord.Id > 0 ? await UpdateLoanApplicationDocumentAsync(existingRecord) : throw new BusinessException(await _iLoanApplicationUow.MessageRepo.GetMessageByNo(2601), HttpStatusCode.BadRequest);
        //    return _mapper.Map<LoanApplicationDocumentsDto>(existingRecord);
        //}
        //public virtual async Task<LoanApplicationDocumentsDto> RejectLoanApplicationDocument(LoanApplicationDocumentsDto request) {
        //    if (request == null) throw new BusinessException(nameof(request));

        //    var existingRecord = await _MemberUow.MemberApplicationDocumentsDetailRepo.GetByIdAsync(request.ApplicationDocumentDetailId, CommonConstants.True) ?? new MemberApplicationDocumentsDetail();
        //    existingRecord.DocumentStatusValue = MemberConstants.MemberApplicationConstants.DocumentStatus.Rejected;
        //    existingRecord.Comments = request.comments;

        //    existingRecord = existingRecord.Id > 0 ? await UpdateMemberDocumentDetailAsync(existingRecord) : throw new BusinessException(await _MemberUow.MessageRepo.GetMessageByNo(2601), HttpStatusCode.BadRequest);
        //    return _mapper.Map<ApplicationDocumentDetail>(existingRecord);
        //}




        //public virtual async Task<SuccessResponse> DeleteLoanApplicationDocument(long documentId) {

        //    var response = new SuccessResponse();
        //    var documentFile = await _imasterUow.DocumentFileRepo.GetDocumentFileById(documentId);

        //    if (documentFile == null || documentFile.Id == 0) return response;

        //    var fileEntity = await _idocumentFileService.DeleteDocument(documentFile.Id);

        //    if (fileEntity.Msg.ErrorMessage.Count == 0) {
        //        _imasterUow.MemberApplicationDocumentsDetailRepo.Delete(documentDetail);
        //        await _imasterUow.SaveChangesAsync();

        //        response.IsDeleted = CommonConstants.True;

        //        response.Msg.InfoMessage = _mapper.Map<uMessageDto>(await _MemberUow.MessageRepo.GetMessageByNo(5728, "Document File"));
        //        throw new BusinessException(response.Msg.InfoMessage.Msg, CommonConstants.True, HttpStatusCode.Accepted);
        //    }
        //    else {
        //        var message = await _MemberUow.MessageRepo.GetMessageByNo(70);
        //        throw new BusinessException(message, HttpStatusCode.BadRequest);
        //    }
        //}

        #endregion

        #region Loan Application Fees

        public async Task<LoanApplicationFeesSectionDto> LoadLoanApplicationFees(long loanApplicationId)
        {
            if (loanApplicationId is 0) throw new BusinessException("ID should not be empty");
            return await _iLoanApplicationUow.LoanApplicationFeesRepo.GetAllLoanApplicationFeesByIdAsync(loanApplicationId);
        }

        public async Task<LoanApplicationFeesSectionDto> SaveLoanApplicationFees(LoanApplicationFeesDto request)
        {
            if (request is null) throw new BusinessException("Request cannot be null");
            var existingRecord = await _iLoanApplicationUow.LoanApplicationFeesRepo.GetLoanApplicationFeesByIdAsync(request.Id, true) ?? throw new BusinessException("Fee record not found");
            if (request.IncludeInLoan == existingRecord.IncludeInLoan) throw new BusinessException("Fee already in this state");
            existingRecord = _mapper.Map(request, existingRecord);
            await _iLoanApplicationUow.SaveChangesAsync();
            return await UpdateLoanApplicationTotalLoanAmount(existingRecord);
        }

        public async Task<LoanApplicationFeesSectionDto> UpdateLoanApplicationTotalLoanAmount(LoanApplicationFees request)
        {
            var feeList = await _iLoanApplicationUow.LoanApplicationFeesRepo.GetAllLoanApplicationFeesByIdAsync(request.LoanApplicationId);
            decimal includedFeeTotal = feeList.Items?.Sum(x => x.IncludeInLoan == 'Y' ? x.FeeAmount : 0m) ?? 0m;
            var loanApplication = await _iLoanApplicationUow.LoanApplicationRepo.GetLoanApplicationById(request.LoanApplicationId, true) ?? throw new BusinessException("Loan application not found");
            loanApplication.TotalLoanAmount = loanApplication.ApprovedAmount + includedFeeTotal;
            await _iLoanApplicationUow.SaveChangesAsync();
            return new LoanApplicationFeesSectionDto
            {
                Items = feeList.Items,
            };
        }

        #endregion

        #region Loan Application Notes

        public async Task<ApplicationNotesDetail> CreateLoanApplicationNotes(long loanApplicationId)
        {
            var loanApplication = await _iLoanApplicationUow.LoanApplicationRepo.GetLoanApplicationById(loanApplicationId, false);
            if (loanApplication == null) return new ApplicationNotesDetail();
            DDL ddl = await GetLoanApplicationtNotesDDL(loanApplication);
            var user = await _iLoanApplicationUow.LoanApplicationRepo.GetLoggedInUserInformation(_userProfile.CurrentUser);
            return new ApplicationNotesDetail()
            {
                StatusId = loanApplication.ApplicationStatusId,
                StatusValue = loanApplication.ApplicationStatusValue,
                LoanApplicationId = loanApplication.Id,
                EnteredBy = _userProfile.CurrentUser,
                EnteredDate = DateTime.UtcNow,
                Notes = string.Empty,
                EnteredByFullName = ConstantWrapper.GetFullName(user),
                Status = string.Empty,
                NotesDDL = ddl
            };
        }

        public async Task<DDL> GetLoanApplicationtNotesDDL(LoanApplication loanApplication)
        {
            List<DDLClass> ddlClasses = await _iLoanApplicationUow.ConfigValueRepo.ConvertConfigValuesToDDLClass(LoanApplicationConstants.LoanApplicationConst.ApplicationStatusId) ?? new List<DDLClass>();
            if (ddlClasses == null || ddlClasses.Count == 0) return new DDL();
            var newStatus = loanApplication.ApplicationStatusValue switch
            {
                LoanApplicationConstants.LoanApplicationConst.PendingSubmission => new HashSet<string>
                {
                    LoanApplicationConstants.LoanApplicationConst.PendingVerification,
                    LoanApplicationConstants.LoanApplicationConst.Cancelled
                },
                LoanApplicationConstants.LoanApplicationConst.PendingVerification => new HashSet<string>
                {
                    LoanApplicationConstants.LoanApplicationConst.PendingApproval,
                    LoanApplicationConstants.LoanApplicationConst.Rejected
                },
                LoanApplicationConstants.LoanApplicationConst.PendingApproval => new HashSet<string>
                {
                    LoanApplicationConstants.LoanApplicationConst.Approved,
                    LoanApplicationConstants.LoanApplicationConst.Rejected
                },
                LoanApplicationConstants.LoanApplicationConst.Rejected => new HashSet<string>
                {
                    LoanApplicationConstants.LoanApplicationConst.PendingVerification,
                    LoanApplicationConstants.LoanApplicationConst.Cancelled
                },
                LoanApplicationConstants.LoanApplicationConst.Cancelled => new HashSet<string>
                {
                    null
                },
                LoanApplicationConstants.LoanApplicationConst.Approved => new HashSet<string>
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
                Key = LoanApplicationConstants.LoanApplicationConst.NotesDDL,
                Value = ddlClasses
            };
        }

        public virtual async Task<ApplicationNotesDetail> SaveLoanApplicationNotes(ApplicationNotesDetail request)
        {
            if (request == null) throw new ArgumentNullException(nameof(request));
            var loanApplication = await _iLoanApplicationUow.LoanApplicationRepo.GetLoanApplicationById(request.LoanApplicationId.Value, true);
            if (request.LoanApplicationId == 0 || loanApplication == null)
            {
                var message = await _iLoanApplicationUow.MessageRepo.GetMessageByNo(2984);
                throw new BusinessException(message, HttpStatusCode.BadRequest);
            }
            await IsUserValidToChangeStatus(request);
            var notes = _mapper.Map<LoanApplicationNotes>(request);
            if (notes == null) return request;
            var previousStatus = loanApplication.ApplicationStatusValue;
            notes.EnteredBy = _userProfile.CurrentUser;
            notes.EnteredDate = DateTime.UtcNow;
            if (loanApplication.ApplicationStatusValue != notes.StatusValue)
            {
                loanApplication.ApplicationStatusValue = notes.StatusValue;
                await CompleteLoanMasterDraftWorkFlow(loanApplication, notes);
                if (notes.HasError)
                    throw new BusinessException(notes.errorMsgList.Select(x => x.Msg), HttpStatusCode.BadRequest);
            }
            await _iLoanApplicationUow.LoanApplicationNotesRepo.AddAsync(notes);
            await _iLoanApplicationUow.SaveChangesAsync();
            return _mapper.Map<ApplicationNotesDetail>(notes);
        }

        private async Task IsUserValidToChangeStatus(ApplicationNotesDetail request)
        {
            var user = await _iLoanApplicationUow.LoanApplicationRepo.GetLoggedInUserInformation(_userProfile.CurrentUser);
            if (!await _s2SLogic.Admin.ValidateUserInConfiguredGroup(LoanApplicationConstants.LoanApplicationConst.ApplicationStatusId, request.StatusValue, LoanApplicationConstants.LoanApplicationConst.Group, user.Id))
                throw new BusinessException(await _iLoanApplicationUow.MessageRepo.GetMessageByNo(1001), HttpStatusCode.BadRequest);
        }

        public async Task CompleteLoanMasterDraftWorkFlow(LoanApplication loanApplication, LoanApplicationNotes notes)
        {
            var workflowParams = new WorkflowParams
            {
                ProcessTypeId = WorkflowConstants.ProcessType.Id,
                ProcessTypeValue = LoanApplicationConstants.LoanApplicationConst.LoanApplicationWorkFlow,
                ProcessRefId = notes.LoanApplicationId.Value,
                SourceRefNo = loanApplication.LoanCode,
                BaseEntity = loanApplication,
            };
            var (currentflowStep, newflowStep) = await _workflowWrapper.CompleteWorkflowStep(workflowParams);
            if (newflowStep == null) return;
            await SetLoanApplicationChilds(newflowStep, loanApplication.Id, notes);
        }

        private async Task SetLoanApplicationChilds(WorkflowElementStep newflowStep, long Id, LoanApplicationNotes notes)
        {
            var loanApplication = await _iLoanApplicationUow.LoanApplicationRepo.GetByIdAsync(Id, true);
            if (loanApplication == null) return;
            loanApplication.ApplicationStatusValue = notes.StatusValue;
            await InsertLoanApplicationAssignedOfficerHistory(loanApplication, GetLatestAssignedOfficerHistory(newflowStep));
            await InsertLoanApplicationEmailHistory(loanApplication, GetLatestEmailHistory(newflowStep));
            await InsertLoanApplicationStatusHistory(loanApplication);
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

        public async Task<ApplicationNotesDetailSectionDto> LoadLoanApplicationNotes(long loanApplicationId)
        {
            if (loanApplicationId <= 0) throw new BusinessException("Id should not be O or Empty");
            return await _iLoanApplicationUow.LoanApplicationNotesRepo.GetAllLoanApplicationNotesById(loanApplicationId);
        }

        #endregion

        #region Get Screen Access and Calculations (MonthlyEMI, Amortization)

        public async Task<ScreenAccess> GetScreenAccess(long loanApplicationId)
        {
            ScreenAccess screenAccess = new ScreenAccess();
            var loanApplication = await _iLoanApplicationUow.LoanApplicationRepo.GetLoanApplicationById(loanApplicationId, true) ?? throw new BusinessException("Invalid Loan Application Id");
            var user = await _iLoanApplicationUow.LoanApplicationRepo.GetLoggedInUserInformation(_userProfile.CurrentUser);

            screenAccess.IsCurrentUserAccess = (loanApplication.LoanApplicationAssignedOfficers != null
                && loanApplication.LoanApplicationAssignedOfficers.Count > 0
                && string.Equals(loanApplication.LoanApplicationAssignedOfficers.OrderByDescending(x => x.Id).FirstOrDefault().AssignedToOfficer, _userProfile.CurrentUser, StringComparison.OrdinalIgnoreCase)) ? true : false;

            screenAccess.SelfAssign = screenAccess.IsCurrentUserAccess == true ? false : await _s2SLogic.Admin.ValidateUserInConfiguredGroup(LoanApplicationConstants.LoanApplicationConst.ApplicationStatusId, loanApplication.ApplicationStatusValue, LoanApplicationConstants.LoanApplicationConst.AssignedTo, user.Id);

            screenAccess.ReAssign = await _s2SLogic.Admin.ValidateUserInConfiguredGroup(LoanApplicationConstants.LoanApplicationConst.ApplicationStatusId, loanApplication.ApplicationStatusValue, LoanApplicationConstants.LoanApplicationConst.ReAssign, user.Id);

            return screenAccess;
        }

        public async Task<ApplicationAssignedOfficer> SelfAssign(ApplicationAssignedOfficer request)
        {
            var user = request == null ? throw new ArgumentNullException(nameof(request))
                : await _s2SLogic.Admin.LoadUserInformationByUserLoginId(_userProfile.CurrentUser) ?? throw new BusinessException(await _iLoanApplicationUow.MessageRepo.GetMessageByNo(69), HttpStatusCode.BadRequest);
            if (await IsCurrentUserSameAsLastAssignedOfficer(request.LoanApplicationId, user.UserLoginId))
                throw new BusinessException(await _iLoanApplicationUow.MessageRepo.GetMessageByNo(47), HttpStatusCode.BadRequest);
            var loanApplication = await _iLoanApplicationUow.LoanApplicationRepo.GetLoanApplicationById(request.LoanApplicationId, false) ?? throw new BusinessException(await _iLoanApplicationUow.MessageRepo.GetMessageByNo(3), HttpStatusCode.BadRequest);
            await SelfAssignWorkFlowStep(loanApplication, request);
            await _iLoanApplicationUow.SaveChangesAsync();
            request.Message.InfoMessage = _mapper.Map<uMessageDto>(await _iLoanApplicationUow.MessageRepo.GetMessageByNo(76));
            return request;
        }

        public async Task<bool> IsCurrentUserSameAsLastAssignedOfficer(long loanApplicationId, string userLoginId)
        {
            return await _iLoanApplicationUow.LoanApplicationAssignedOfficerRepo
                           .Query(x => x.LoanApplicationId == loanApplicationId)
                           .OrderByDescending(x => x.Id)
                           .Select(x => x.AssignedToOfficer)
                           .FirstOrDefaultAsync() == userLoginId;
        }

        public async Task SelfAssignWorkFlowStep(LoanApplication loanApplication, ApplicationAssignedOfficer request)
        {
            WorkflowParams workflowParams = new WorkflowParams
            {
                ProcessTypeId = WorkflowConstants.ProcessType.Id,
                ProcessTypeValue = LoanApplicationConstants.LoanApplicationConst.LoanApplicationWorkFlow,
                ProcessRefId = loanApplication.Id,
                SourceRefNo = loanApplication.LoanCode,
                AssignToUserLoginId = _userProfile.CurrentUser
            };
            var workFlow = await _workflowWrapper.SelfAssignWorkflowStep(workflowParams) ?? throw new BusinessException(await _iLoanApplicationUow.MessageRepo.GetMessageByNo(3), HttpStatusCode.BadRequest);
            var existingrecord = await _iLoanApplicationUow.LoanApplicationRepo.GetLoanApplicationById(request.LoanApplicationId, true);
            await InsertLoanApplicationAssignedOfficerHistory(existingrecord, GetLatestAssignedOfficerHistory(workFlow));
            await InsertLoanApplicationEmailHistory(existingrecord, GetLatestEmailHistory(workFlow));
        }

        public async Task<ApplicationAssignedOfficer> ReAssign(ApplicationAssignedOfficer request)
        {
            var user = request == null ? throw new ArgumentNullException(nameof(request))
                : string.IsNullOrEmpty(request.AssignedToTheOfficer)
                ? throw new BusinessException("Assigned To Officer should not be null")
                : _s2SLogic.Admin.LoadUserInformationByUserLoginId(request.AssignedToTheOfficer) ?? throw new BusinessException(await _iLoanApplicationUow.MessageRepo.GetMessageByNo(69), HttpStatusCode.BadRequest);
            if (await IsCurrentUserSameAsLastAssignedOfficer(request.LoanApplicationId, request.AssignedToTheOfficer))
                throw new BusinessException(await _iLoanApplicationUow.MessageRepo.GetMessageByNo(47), HttpStatusCode.BadRequest);
            var loanApplication = await _iLoanApplicationUow.LoanApplicationRepo.GetLoanApplicationById(request.LoanApplicationId, false) ?? throw new BusinessException(await _iLoanApplicationUow.MessageRepo.GetMessageByNo(3), HttpStatusCode.BadRequest);
            await ReAssignWorkFlowStep(loanApplication, request);
            await _iLoanApplicationUow.SaveChangesAsync();
            request.Message.InfoMessage = _mapper.Map<uMessageDto>(await _iLoanApplicationUow.MessageRepo.GetMessageByNo(76));
            return request;
        }

        public async Task ReAssignWorkFlowStep(LoanApplication loanApplication, ApplicationAssignedOfficer request)
        {
            WorkflowParams workflowParams = new WorkflowParams
            {
                ProcessTypeId = WorkflowConstants.ProcessType.Id,
                ProcessTypeValue = LoanApplicationConstants.LoanApplicationConst.LoanApplicationWorkFlow,
                ProcessRefId = loanApplication.Id,
                SourceRefNo = loanApplication.LoanCode,
                AssignToUserLoginId = request.AssignedToTheOfficer,
            };
            var workFlow = await _workflowWrapper.AssignWorkflowStepToUser(workflowParams) ?? throw new BusinessException(await _iLoanApplicationUow.MessageRepo.GetMessageByNo(3), HttpStatusCode.BadRequest);
            var existingRecord = await _iLoanApplicationUow.LoanApplicationRepo.GetLoanApplicationById(loanApplication.Id, true);
            await InsertLoanApplicationAssignedOfficerHistory(existingRecord, GetLatestAssignedOfficerHistory(workFlow));
            await InsertLoanApplicationEmailHistory(existingRecord, GetLatestEmailHistory(workFlow));
        }

        public async Task<DDL> GetAllAssignedOfficersDDL(string statusValue, string branchValue)
        {
            return new DDL
            {
                Key = "AssignedOfficersDDL",
                Value = await _s2SLogic.Admin.LoadAllUserByBranchAndConfigValues(statusValue, LoanApplicationConstants.LoanApplicationConst.ApplicationStatusId,
                    LoanApplicationConstants.LoanApplicationConst.AssignedTo, _userProfile.CurrentUser, branchValue)
            };
        }

        #endregion

        public Task<decimal> CalculateMonthlyLoanRepaymentAmount(MonthlyEMICalculationDto request)
        {
            var interestRate = (request.MinInterestRate != 0 ? request.MinInterestRate : request.FixedInterestRate) / 100M;
            var monthlyInterestRate = interestRate / 12M;
            decimal power = 1M;
            for (int i = 0; i < request.LoanTenure; i++)
            {
                power *= (1 + monthlyInterestRate);
            }
            decimal MonthlyEMi = (monthlyInterestRate * power) / (power - 1) * request.LoanAmount;

            return Task.FromResult(decimal.Round(MonthlyEMi, 2, MidpointRounding.AwayFromZero));
        }

        public virtual async Task<DocumentResultDto> CreateLoanAmortization(LoanAmortizationInputsDto request)
        {
            LoanApplication loanApplication = await _iLoanApplicationUow.LoanApplicationRepo.GetLoanApplicationById(request.LoanApplicationId, false);
            DocumentResultDto DocumentResultDto = new DocumentResultDto();
            if (request.LoanAmount < 0 || request.InterestRate < 0 || request.LoanTenureInMonths < 0 || string.IsNullOrEmpty(request.InterestType))
                throw new BusinessException("Invalid loan parameters");

            var interestRate = (request.InterestRate) / 100M;
            var monthlyInterestRate = interestRate / 12M;
            decimal power = 1M;
            for (int i = 0; i < request.LoanTenureInMonths; i++)
            {
                power *= (1 + monthlyInterestRate);
            }
            decimal MonthlyEMI = decimal.Round(((monthlyInterestRate * power) / (power - 1) * request.LoanAmount), 2, MidpointRounding.AwayFromZero);

            decimal balance = request.LoanAmount;
            DateTime payDate = request.PayPeriodStartDate != DateTime.MinValue ? request.PayPeriodStartDate : DateTime.Today.AddMonths(1);

            var schedule = new List<LoanAmortizationDetailDto>();

            for (int month = 1; month <= request.LoanTenureInMonths; month++)
            {
                decimal interest = decimal.Round(balance * monthlyInterestRate, 2);
                decimal principle = decimal.Round(MonthlyEMI - interest, 2);

                balance = decimal.Round(balance - principle, 2);
                if (month == request.LoanTenureInMonths && balance != 0)
                {
                    principle += balance;
                    MonthlyEMI += balance;
                    balance = 0;
                }

                schedule.Add(new LoanAmortizationDetailDto
                {
                    MonthNo = month,
                    EmiAmount = MonthlyEMI,
                    PrincipleAmount = principle,
                    InterestAmount = interest,
                    ClosingBalance = balance < 0 ? 0 : balance,
                    PaymentDate = payDate
                });

                payDate = payDate.AddMonths(1);
            }

            string Json = JsonConvert.SerializeObject(new LoanAmortizationResultDto
            {
                LoanApplicationNo = loanApplication.LoanApplicationNo,
                ReceivedDate = loanApplication.ReceivedDate,
                TotalInterestAmount = schedule.Sum(x => x.InterestAmount),
                InterestRate = request.InterestRate,
                TotalPrincipleAmount = schedule.Sum(x => x.PrincipleAmount),
                LoanTenureInMonths = request.LoanTenureInMonths,
                MonthlyEmi = MonthlyEMI,
                TotalAmount = schedule.Sum(x => x.EmiAmount),
                Schedule = schedule
            });
            byte[] bytes = new TemplateUtility().PrintReport(LoanApplicationConstants.Report.Amortization_Schedule, Json);
            if (bytes != null)
            {
                DocumentResultDto.Byte = ByteString.CopyFrom(bytes.ToArray());
            }
            DocumentResultDto.FileType = "application/pdf";
            return DocumentResultDto;
        }

        #region Loan Application Progressive Payment

        public virtual async Task<LoanApplicationProgressivePaymentDto> CreateLoanApplicationProgressivePayment()
        {
            return _mapper.Map<LoanApplicationProgressivePaymentDto>(new LoanApplicationProgressivePayment());
        }

        #endregion

        #region Loan Applicant

        public async Task<DDLData> GetLoanApplicantInitialDataAsync()
        {
            Dictionary<int, string> _keyValueMapping = new Dictionary<int, string>
    {
        {LoanApplicationConstants.LoanApplicationConst.GenderId,"DDLGender"},
        {LoanApplicationConstants.LoanApplicationConst.MaritalStatusId,"DDLMaritalStatus"},
        {LoanApplicationConstants.LoanApplicationConst.CurrentResidenceId,"DDLCurrentResidence"},
        {MasterConstants.Address.ProvinceId,"DDLProvince"},
        {MasterConstants.Address.IsLandId,"DDLIsLand"},
        {MasterConstants.Address.VillageId,"DDLVillage"},
        {MasterConstants.Address.LocationId,"DDLLocation"},
        {MasterConstants.Address.AreaId,"DDLArea"},
        {LoanApplicationConstants.LoanApplicationConst.OccupationId,"DDLOccupation"},
        {LoanApplicationConstants.LoanApplicationConst.DesignationId,"DDLDesignation"},
        };
            return new DDLData { data = await _iLoanApplicationUow.ConfigValueRepo.LoadConfigDDLs(_keyValueMapping) };
        }

        public async Task<LoanApplicantWithAddressDto> CreateLoanApplicant()
        {
            return new LoanApplicantWithAddressDto
            {
                FirstName = string.Empty,
                LastName = string.Empty,
                DateOfBirth = DateTime.Now,
                ContactNo = string.Empty,
                GenderId = LoanApplicationConstants.LoanApplicationConst.GenderId,
                GenderValue = LoanApplicationConstants.LoanApplicationConst.Male,
                MaritalStatusId = LoanApplicationConstants.LoanApplicationConst.MaritalStatusId,
                MaritalStatusValue = LoanApplicationConstants.LoanApplicationConst.Married,
                CurrentResidenceId = LoanApplicationConstants.LoanApplicationConst.CurrentResidenceId,
                CurrentResidenceValue = LoanApplicationConstants.LoanApplicationConst.Owned,
                IsPrimaryApplicant = 'N',
                Address = new AddressDto()
                {
                    Line1 = string.Empty,
                    Line2 = string.Empty,
                    ProvinceId = MasterConstants.Address.ProvinceId,
                    ProvinceValue = MasterConstants.Address.Shefa,
                    IsLandId = MasterConstants.Address.IsLandId,
                    IsLandValue = MasterConstants.Address.Maewo,
                    VillageId = MasterConstants.Address.VillageId,
                    VillageValue = MasterConstants.Address.Ipikil,
                    LocationId = MasterConstants.Address.LocationId,
                    LocationValue = MasterConstants.Address.Maskelynes,
                    AreaId = MasterConstants.Address.AreaId,
                }
            };
        }

        public async Task<LoanApplicantWithAddressDto> SaveLoanApplicant(LoanApplicantWithAddressDto request)
        {
            if (request == null) throw new ArgumentNullException(nameof(LoanApplicantWithAddressDto));
            var loanApplicant = _mapper.Map<LoanApplicant>(request);
            loanApplicant.ValidateMandatoryFields();
            var address = _mapper.Map<Address>(request.Address);
            address.ValidateMandatoryFields(baseValidation: true);
            if (loanApplicant.HasError)
                throw new BusinessException(loanApplicant.errorMsgList.Select(x => x.Msg).ToList(), HttpStatusCode.BadRequest);
            if (address.HasError)
                throw new BusinessException(address.errorMsgList.Select(x => x.Msg).ToList(), HttpStatusCode.BadRequest);
            var savedAddress = await _addressService.SaveAddress(request.Address);
            loanApplicant = loanApplicant.Id > 0 ? await _iLoanApplicationUow.LoanApplicantRepo.UpdateAsync(request) : await _iLoanApplicationUow.LoanApplicantRepo.InsertAsync(loanApplicant);
            loanApplicant.PermanentAddressId = savedAddress.Id;
            await _iLoanApplicationUow.SaveChangesAsync();
            var response = _mapper.Map<LoanApplicantWithAddressDto>(loanApplicant);
            response.Address = _mapper.Map<AddressDto>(savedAddress);
            return response;
        }

        public async Task<LoanApplicantWithAddressDto> OpenLoanApplicant(long loanApplicantId)
        {
            return _mapper.Map<LoanApplicantWithAddressDto>(await _iLoanApplicationUow.LoanApplicantRepo.GetLoanApplicantById(loanApplicantId) ?? throw new BusinessException("Id not found"));
        }

        public async Task<SuccessResponse> DeleteLoanApplicant(long loanApplicantId)
        {
            SuccessResponse successResponse = new SuccessResponse();
            if (loanApplicantId <= 0)
                successResponse.IsDeleted = false;
            var loanApplicant = await _iLoanApplicationUow.LoanApplicantRepo.GetLoanApplicantById(loanApplicantId, true) ?? throw new BusinessException("Id not found");

            if (loanApplicant != null && loanApplicant.Id > 0)
            {
                await _iLoanApplicationUow.BeginTransactionAsync();
                _iLoanApplicationUow.LoanApplicantRepo.Delete(loanApplicant);
                await _iLoanApplicationUow.SaveChangesAsync();
                successResponse.IsDeleted = true;
                successResponse.Msg.InfoMessage = _mapper.Map<uMessageDto>(await _iLoanApplicationUow.MessageRepo.GetMessageByNo(1012));
                successResponse.Msg.InfoMessage.Msg = string.Format(successResponse.Msg.InfoMessage.Msg, "Loan Applicant");
                await _iLoanApplicationUow.CommitTransactionAsync();
                return successResponse;
            }
            else
            {
                successResponse.IsDeleted = false;
                successResponse.Msg.ErrorMessage ??= new List<uMessageDto>();
                var message = (await _iLoanApplicationUow.MessageRepo.GetMessageByNo(2038));
                throw new BusinessException(message.Msg, HttpStatusCode.BadRequest);
            }
        }

        public async Task<LoanApplicantSectionDto> LoadLoanApplicant(long loanApplicationId)
        {
            return await _iLoanApplicationUow.LoanApplicantRepo.GetAllLoanApplicantById(loanApplicationId) ?? throw new BusinessException("Id not found");
        }

        public async Task<LoanApplicantEducationDto> CreateLoanApplicantEducation()
        {
            return new LoanApplicantEducationDto();
        }

        public async Task<LoanApplicantEducationDto> SaveLoanApplicantEducation(LoanApplicantEducationDto request)
        {
            if (request == null) throw new ArgumentNullException(nameof(request));
            var loanApplicantEducation = _mapper.Map<LoanApplicantEducation>(request);
            await ValidateMandatoryFieldsForLoanApplicantEducation(loanApplicantEducation);
            loanApplicantEducation = loanApplicantEducation.Id > 0 ? await UpdateLoanApplicantEducation(loanApplicantEducation) : await InsertLoanApplicantEducation(loanApplicantEducation);
            await _iLoanApplicationUow.SaveChangesAsync();
            return _mapper.Map<LoanApplicantEducationDto>(loanApplicantEducation);
        }

        private async Task ValidateMandatoryFieldsForLoanApplicantEducation(LoanApplicantEducation request)
        {
            await AddErrorIf(() => string.IsNullOrWhiteSpace(request.CourseName), "Course Name");
            await AddErrorIf(() => string.IsNullOrWhiteSpace(request.UniversitySchoolName), "University School Name");
            await AddErrorIf(() => request.CompletionYear <= 0, "Completion Year");

            async Task AddErrorIf(Func<bool> condition, string fieldName)
            {
                if (condition())
                    request.errorMsgList.Add(await _iLoanApplicationUow.MessageRepo.GetMessageByNo(2, fieldName));
            }

            if (request.HasError)
                throw new BusinessException(request.errorMsgList.Select(x => x.Msg).ToList(), HttpStatusCode.BadRequest);
        }
        public async Task<LoanApplicantEducation> InsertLoanApplicantEducation(LoanApplicantEducation request)
        {
            await _iLoanApplicationUow.LoanApplicantEducationRepo.AddAsync(request);
            return request;
        }
        public async Task<LoanApplicantEducation> UpdateLoanApplicantEducation(LoanApplicantEducation request)
        {
            return _mapper.Map(request, await _iLoanApplicationUow.LoanApplicantEducationRepo.GetLoanApplicantEducationById(request.Id, true) ?? throw new BusinessException("Id not found"));
        }

        public async Task<LoanApplicantEducationDto> OpenLoanApplicantEducation(long loanApplicantEducationId)
        {
            return _mapper.Map<LoanApplicantEducationDto>(await _iLoanApplicationUow.LoanApplicantEducationRepo.GetLoanApplicantEducationById(loanApplicantEducationId) ?? throw new BusinessException("Id not found"));
        }

        public async Task<SuccessResponse> DeleteLoanApplicantEducation(long loanApplicantEducationId)
        {
            SuccessResponse successResponse = new SuccessResponse();
            if (loanApplicantEducationId <= 0)
                successResponse.IsDeleted = false;
            var loanApplicantEducation = await _iLoanApplicationUow.LoanApplicantEducationRepo.GetLoanApplicantEducationById(loanApplicantEducationId, true) ?? throw new BusinessException("Id not found");

            if (loanApplicantEducation != null && loanApplicantEducation.Id > 0)
            {
                await _iLoanApplicationUow.BeginTransactionAsync();
                _iLoanApplicationUow.LoanApplicantEducationRepo.Delete(loanApplicantEducation);
                await _iLoanApplicationUow.SaveChangesAsync();
                successResponse.IsDeleted = true;
                successResponse.Msg.InfoMessage = _mapper.Map<uMessageDto>(await _iLoanApplicationUow.MessageRepo.GetMessageByNo(1012));
                successResponse.Msg.InfoMessage.Msg = string.Format(successResponse.Msg.InfoMessage.Msg, "Loan Applicant Education");
                await _iLoanApplicationUow.CommitTransactionAsync();
                return successResponse;
            }
            else
            {
                successResponse.IsDeleted = false;
                successResponse.Msg.ErrorMessage ??= new List<uMessageDto>();
                var message = (await _iLoanApplicationUow.MessageRepo.GetMessageByNo(2038));
                throw new BusinessException(message.Msg, HttpStatusCode.BadRequest);
            }
        }

        public async Task<LoanApplicantEducationSectionDto> LoadLoanApplicantEducation(long loanApplicantId)
        {
            return await _iLoanApplicationUow.LoanApplicantEducationRepo.GetAllLoanApplicantsById(loanApplicantId) ?? throw new BusinessException("Id not found");
        }

        public async Task<LoanApplicantEmploymentDto> CreateLoanApplicantEmployment()
        {
            return new LoanApplicantEmploymentDto()
            {
                OccupationId = LoanApplicationConstants.LoanApplicationConst.OccupationId,
                OccupationValue = LoanApplicationConstants.LoanApplicationConst.Police,
                DesignationId = LoanApplicationConstants.LoanApplicationConst.DesignationId,
                DesignationValue = LoanApplicationConstants.LoanApplicationConst.Manager,
                EmployerName = string.Empty,
                EmployerRefNo = string.Empty,
                EmployeeNo = string.Empty,
                StartDate = DateTime.Now,
                EndDate = DateTime.Now,
                SpouseWorking = 'N',
                MonthlySalaryIncome = 0,
                MonthlyOtherIncome = 0
            };
        }

        public async Task<LoanApplicantEmploymentDto> SaveLoanApplicantEmployment(LoanApplicantEmploymentDto request)
        {
            if (request == null) throw new ArgumentNullException(nameof(request));
            var loanApplicantEmployment = _mapper.Map<LoanApplicantEmployment>(request);
            await ValidateMandatoryFieldsForLoanApplicantEmployment(loanApplicantEmployment);
            loanApplicantEmployment = loanApplicantEmployment.Id > 0 ? await UpdateLoanApplicantEmployment(loanApplicantEmployment) : await InsertLoanApplicantEmployment(loanApplicantEmployment);
            await _iLoanApplicationUow.SaveChangesAsync();
            return _mapper.Map<LoanApplicantEmploymentDto>(loanApplicantEmployment);
        }

        private async Task ValidateMandatoryFieldsForLoanApplicantEmployment(LoanApplicantEmployment request)
        {
            await AddErrorIf(() => string.IsNullOrWhiteSpace(request.EmployerName), "Employer Name");
            await AddErrorIf(() => string.IsNullOrWhiteSpace(request.EmployerRefNo), "Employer Ref No");
            await AddErrorIf(() => string.IsNullOrWhiteSpace(request.OccupationValue), "Occupation Value");
            await AddErrorIf(() => string.IsNullOrWhiteSpace(request.DesignationValue), "Designation Value");
            await AddErrorIf(() => string.IsNullOrWhiteSpace(request.EmployeeNo), "Employee No");
            await AddErrorIf(() => request.StartDate == default, "Start Date");
            await AddErrorIf(() => request.EndDate == default, "End Date");
            await AddErrorIf(() => request.EndDate < request.StartDate, "End Date must be after Start Date");
            await AddErrorIf(() => request.MonthlySalaryIncome <= 0, "Monthly Salary Income");
            await AddErrorIf(() => request.MonthlyOtherIncome < 0, "Monthly Other Income");

            async Task AddErrorIf(Func<bool> condition, string fieldName)
            {
                if (condition())
                    request.errorMsgList.Add(await _iLoanApplicationUow.MessageRepo.GetMessageByNo(2, fieldName));
            }

            if (request.HasError)
                throw new BusinessException(request.errorMsgList.Select(x => x.Msg).ToList(), HttpStatusCode.BadRequest);
        }

        public async Task<LoanApplicantEmployment> InsertLoanApplicantEmployment(LoanApplicantEmployment request)
        {
            await _iLoanApplicationUow.LoanApplicantEmploymentRepo.AddAsync(request);
            return request;
        }

        public async Task<LoanApplicantEmployment> UpdateLoanApplicantEmployment(LoanApplicantEmployment request)
        {
            return _mapper.Map(request, await _iLoanApplicationUow.LoanApplicantEmploymentRepo.GetLoanApplicantEmploymentById(request.Id, true) ?? throw new BusinessException("Id not found"));
        }

        public async Task<LoanApplicantEmploymentDto> OpenLoanApplicantEmployment(long loanApplicantEmploymentId)
        {
            return _mapper.Map<LoanApplicantEmploymentDto>(await _iLoanApplicationUow.LoanApplicantEmploymentRepo.GetLoanApplicantEmploymentById(loanApplicantEmploymentId) ?? throw new BusinessException("Id not found"));
        }

        public async Task<SuccessResponse> DeleteLoanApplicantEmployment(long loanApplicantEmploymentId)
        {
            SuccessResponse successResponse = new SuccessResponse();
            if (loanApplicantEmploymentId <= 0)
                successResponse.IsDeleted = false;
            var loanApplicantEmployment = _iLoanApplicationUow.LoanApplicantEmploymentRepo.GetLoanApplicantEmploymentById(loanApplicantEmploymentId, true).Result ?? throw new BusinessException("Id not found");

            if (loanApplicantEmployment != null && loanApplicantEmployment.Id > 0)
            {
                await _iLoanApplicationUow.BeginTransactionAsync();
                _iLoanApplicationUow.LoanApplicantEmploymentRepo.Delete(loanApplicantEmployment);
                await _iLoanApplicationUow.SaveChangesAsync();
                successResponse.IsDeleted = true;
                successResponse.Msg.InfoMessage = _mapper.Map<uMessageDto>(await _iLoanApplicationUow.MessageRepo.GetMessageByNo(1012));
                successResponse.Msg.InfoMessage.Msg = string.Format(successResponse.Msg.InfoMessage.Msg, "Loan Applicant Employment");
                await _iLoanApplicationUow.CommitTransactionAsync();
                return successResponse;
            }
            else
            {
                successResponse.IsDeleted = false;
                successResponse.Msg.ErrorMessage ??= new List<uMessageDto>();
                var message = (await _iLoanApplicationUow.MessageRepo.GetMessageByNo(2038));
                throw new BusinessException(message.Msg, HttpStatusCode.BadRequest);
            }
        }

        public async Task<LoanApplicantEmploymentSectionDto> LoadLoanApplicantEmployment(long loanApplicantId)
        {
            return await _iLoanApplicationUow.LoanApplicantEmploymentRepo.GetAllLoanApplicantsById(loanApplicantId) ?? throw new BusinessException("Id not found");
        }

        #endregion

        #region Loan ApplicationDetails

        public virtual async Task<DDLData> GetLoanApplicationDetailsInitialData()
        {
            Dictionary<int, string> _keyValueMapping = new Dictionary<int, string>
    {
        { LoanApplicationConstants.LoanEducationApplicationDetail.EducationalInstitutionId,"DDLEducationalInstitution" },
        { LoanApplicationConstants.LoanEducationApplicationDetail.TermTypeId,"DDLTermType" },
        { LoanApplicationConstants.LoanHousingApplicationDetail.AssistanceTypeId,"DDLAssistanceType" },
        { LoanApplicationConstants.LoanHousingApplicationDetail.LoanPurposeTypeId,"DDLHousingLoanPurposeType" },
        { LoanApplicationConstants.LoanMedicalApplicationDetail.MedicalInstituteId,"DDLMedicalInstitute" },
        { LoanApplicationConstants.LoanMedicalApplicationDetail.LoanPurposeTypeId,"DDLMedicalLoanPurposeType" },
        { LoanApplicationConstants.LoanPersonalApplicationDetail.PurposeTypeId,"DDLPersonalPurposeType" },
        { LoanApplicationConstants.LoanVehicleApplicationDetail.LoanPurposeTypeId,"DDLVehicleLoanPurposeType" },
        { LoanApplicationConstants.LoanVehicleApplicationDetail.VehicleTypeId,"DDLVehicleType" },
        { LoanApplicationConstants.LoanVehicleApplicationDetail.VehicleCategoryId,"DDLVehicleCategory" },
        { LoanApplicationConstants.LoanBusinessApplicationDetail.BusinessTypeId,"DDLBusinessType" },
        { LoanApplicationConstants.LoanBusinessApplicationDetail.PurposeTypeId,"DDLBusinessPurposeType" },
    };
            return new DDLData { data = await _iLoanApplicationUow.ConfigValueRepo.LoadConfigDDLs(_keyValueMapping) };
        }

        public async Task<LoanEducationApplicationDetailDto> CreateLoanEducationApplicationDetail()
        {
            return new LoanEducationApplicationDetailDto()
            {
                StudentFirstName = string.Empty,
                StudentLastName = string.Empty,
                Address = string.Empty,
                DateOfBirth = DateTime.UtcNow,
                ApplicantRelationshipValue = string.Empty,
                StudentContactNumber = string.Empty,
                StudentAllowance = 0.00m,
                EducationalInstitutionValue = string.Empty,
                EducationalInstitutionCourseName = string.Empty,
                StartDate = DateTime.UtcNow,
                TermTypeValue = string.Empty,
                InstituteContactPersonName = string.Empty,
                AccommodationFee = 0.00m,
                BookEquipmentFee = 0.00m
            };
        }

        public async Task<LoanEducationApplicationDetailDto> SaveLoanEducationApplicationDetail(LoanEducationApplicationDetailDto request)
        {
            if (request == null) throw new ArgumentNullException(nameof(LoanEducationApplicationDetailDto));
            var loanEducationApplicationDetail = _mapper.Map<LoanEducationApplicationDetail>(request);
            await ValidateMandatoryFieldsForLoanEducationApplicationDetail(loanEducationApplicationDetail);
            loanEducationApplicationDetail = loanEducationApplicationDetail.Id > 0 ? await _iLoanApplicationUow.LoanEducationApplicationDetailRepo.UpdateLoanEducationApplicationDetail(request) : await _iLoanApplicationUow.LoanEducationApplicationDetailRepo.InsertLoanEducationApplicationDetail(loanEducationApplicationDetail);
            await _iLoanApplicationUow.SaveChangesAsync();
            return _mapper.Map<LoanEducationApplicationDetailDto>(loanEducationApplicationDetail);
        }

        private async Task ValidateMandatoryFieldsForLoanEducationApplicationDetail(LoanEducationApplicationDetail request)
        {
            await AddErrorIf(() => string.IsNullOrWhiteSpace(request.StudentFirstName), "Student First Name");
            await AddErrorIf(() => string.IsNullOrWhiteSpace(request.StudentLastName), "Student Last Name");
            await AddErrorIf(() => request.DateOfBirth == default, "Date Of Birth");
            await AddErrorIf(() => string.IsNullOrWhiteSpace(request.ApplicantRelationshipValue), "Applicant Relationship Value");
            await AddErrorIf(() => string.IsNullOrWhiteSpace(request.StudentContactNumber), "Student Contact Number");
            await AddErrorIf(() => !request.StudentAllowance.HasValue || request.StudentAllowance.Value <= 0, "Student Allowance");
            await AddErrorIf(() => string.IsNullOrWhiteSpace(request.EducationalInstitutionValue), "Educational Institution Value");
            await AddErrorIf(() => string.IsNullOrWhiteSpace(request.EducationalInstitutionCourseName), "Educational Institution Course Name");
            await AddErrorIf(() => request.NoOfYears <= 0, "No Of Years");
            await AddErrorIf(() => request.TermFee <= 0, "Term Fee");
            await AddErrorIf(() => !request.AccommodationFee.HasValue || request.AccommodationFee <= 0, "Accommodation Fee");
            await AddErrorIf(() => request.StartDate == default, "Start Date");
            await AddErrorIf(() => string.IsNullOrWhiteSpace(request.TermTypeValue), "Term Type Value");
            await AddErrorIf(() => string.IsNullOrWhiteSpace(request.InstituteContactPersonName), "Institute Contact Person Name");

            async Task AddErrorIf(Func<bool> condition, string fieldName)
            {
                if (condition())
                    request.errorMsgList.Add(await _iLoanApplicationUow.MessageRepo.GetMessageByNo(2, fieldName));
            }

            if (request.HasError)
                throw new BusinessException(request.errorMsgList.Select(x => x.Msg).ToList(), HttpStatusCode.BadRequest);
        }

        public async Task<LoanEducationApplicationDetailDto> OpenLoanEducationApplicationDetail(long loanEducationApplicationDetailId)
        {
            return _mapper.Map<LoanEducationApplicationDetailDto>(await _iLoanApplicationUow.LoanEducationApplicationDetailRepo.GetLoanEducationApplicationDetailById(loanEducationApplicationDetailId) ?? throw new BusinessException("Id not found"));
        }

        public async Task<LoanHousingApplicationDetailDto> CreateLoanHousingApplicationDetail()
        {
            return new LoanHousingApplicationDetailDto()
            {
                AssistanceTypeValue = string.Empty,
                LoanPurposeTypeValue = string.Empty,
                PropertyAddress = string.Empty,
                IncidentCost = 0.00m
            };
        }

        public async Task<LoanHousingApplicationDetailDto> SaveLoanHousingApplicationDetail(LoanHousingApplicationDetailDto request)
        {
            if (request == null) throw new ArgumentNullException(nameof(LoanHousingApplicationDetailDto));
            var loanHousingApplicationDetail = _mapper.Map<LoanHousingApplicationDetail>(request);
            await ValidateMandatoryFieldsForLoanHousingApplicationDetail(loanHousingApplicationDetail);
            loanHousingApplicationDetail = loanHousingApplicationDetail.Id > 0 ? await _iLoanApplicationUow.LoanHousingApplicationDetailRepo.UpdateLoanHousingApplicationDetail(request) : await _iLoanApplicationUow.LoanHousingApplicationDetailRepo.InsertLoanHousingApplicationDetail(loanHousingApplicationDetail);
            await _iLoanApplicationUow.SaveChangesAsync();
            return _mapper.Map<LoanHousingApplicationDetailDto>(loanHousingApplicationDetail);
        }

        private async Task ValidateMandatoryFieldsForLoanHousingApplicationDetail(LoanHousingApplicationDetail request)
        {
            await AddErrorIf(() => string.IsNullOrWhiteSpace(request.AssistanceTypeValue), "Assistance Type Value");
            await AddErrorIf(() => string.IsNullOrWhiteSpace(request.LoanPurposeTypeValue), "LoanPurpose Type Value");
            await AddErrorIf(() => string.IsNullOrWhiteSpace(request.PropertyAddress), "Property Address");
            await AddErrorIf(() => request.LandCost <= 0, "Land Cost");
            await AddErrorIf(() => request.IncidentCost <= 0, "Incident Cost");

            async Task AddErrorIf(Func<bool> condition, string fieldName)
            {
                if (condition())
                    request.errorMsgList.Add(await _iLoanApplicationUow.MessageRepo.GetMessageByNo(2, fieldName));
            }

            if (request.HasError)
                throw new BusinessException(request.errorMsgList.Select(x => x.Msg).ToList(), HttpStatusCode.BadRequest);
        }

        public async Task<LoanHousingApplicationDetailDto> OpenLoanHousingApplicationDetail(long loanHousingApplicationDetailId)
        {
            return _mapper.Map<LoanHousingApplicationDetailDto>(await _iLoanApplicationUow.LoanHousingApplicationDetailRepo.GetLoanHousingApplicationDetailById(loanHousingApplicationDetailId) ?? throw new BusinessException("Id not found"));
        }

        public async Task<LoanMedicalApplicationDetailDto> CreateLoanMedicalApplicationDetail()
        {
            return new LoanMedicalApplicationDetailDto()
            {
                PatientFirstName = string.Empty,
                PatientLastName = string.Empty,
                DateOfBirth = DateTime.UtcNow,
                ApplicantRelationshipValue = string.Empty,
                MedicalInstituteValue = string.Empty,
                LoanPurposeTypeValue = string.Empty,
                PreOperationCost = 0.00m,
                OperationCost = 0.00m,
                PostOperationCost = 0.00m,
                TravelCost = 0.00m,
                IncidentalCost = 0.00m
            };
        }

        public async Task<LoanMedicalApplicationDetailDto> SaveLoanMedicalApplicationDetail(LoanMedicalApplicationDetailDto request)
        {
            if (request == null) throw new ArgumentNullException(nameof(LoanMedicalApplicationDetailDto));
            var loanMedicalApplicationDetail = _mapper.Map<LoanMedicalApplicationDetail>(request);
            await ValidateMandatoryFieldsForLoanMedicalApplicationDetail(loanMedicalApplicationDetail);
            loanMedicalApplicationDetail = loanMedicalApplicationDetail.Id > 0 ? await _iLoanApplicationUow.LoanMedicalApplicationDetailRepo.UpdateLoanMedicalApplicationDetail(request) : await _iLoanApplicationUow.LoanMedicalApplicationDetailRepo.InsertLoanMedicalApplicationDetail(loanMedicalApplicationDetail);
            await _iLoanApplicationUow.SaveChangesAsync();
            return _mapper.Map<LoanMedicalApplicationDetailDto>(loanMedicalApplicationDetail);
        }

        private async Task ValidateMandatoryFieldsForLoanMedicalApplicationDetail(LoanMedicalApplicationDetail request)
        {
            await AddErrorIf(() => string.IsNullOrWhiteSpace(request.PatientFirstName), "Patient First Name");
            await AddErrorIf(() => string.IsNullOrWhiteSpace(request.PatientLastName), "Patient Last Name");
            await AddErrorIf(() => string.IsNullOrWhiteSpace(request.MedicalInstituteValue), "Medical Institute Value");
            await AddErrorIf(() => string.IsNullOrWhiteSpace(request.LoanPurposeTypeValue), "Loan Purpose Type Value");
            await AddErrorIf(() => request.DateOfBirth == default, "Date Of Birth");
            await AddErrorIf(() => request.PreOperationCost <= 0, "Pre Operation Cost");
            await AddErrorIf(() => request.OperationCost <= 0, "Operation Cost");
            await AddErrorIf(() => request.PostOperationCost <= 0, "Post Operation Cost");
            await AddErrorIf(() => request.TravelCost <= 0, "Travel Cost");
            await AddErrorIf(() => request.IncidentalCost <= 0, "Incidental Cost");

            async Task AddErrorIf(Func<bool> condition, string fieldName)
            {
                if (condition())
                    request.errorMsgList.Add(await _iLoanApplicationUow.MessageRepo.GetMessageByNo(2, fieldName));
            }

            if (request.HasError)
                throw new BusinessException(request.errorMsgList.Select(x => x.Msg).ToList(), HttpStatusCode.BadRequest);
        }

        public async Task<LoanMedicalApplicationDetailDto> OpenLoanMedicalApplicationDetail(long loanMedicalApplicationDetailId)
        {
            return _mapper.Map<LoanMedicalApplicationDetailDto>(await _iLoanApplicationUow.LoanMedicalApplicationDetailRepo.GetLoanMedicalApplicationDetailById(loanMedicalApplicationDetailId) ?? throw new BusinessException("Id not found"));
        }

        public async Task<LoanPersonalApplicationDetailDto> CreateLoanPersonalApplicationDetail()
        {
            return new LoanPersonalApplicationDetailDto()
            {
                RequiredForValue = string.Empty,
                PurposeTypeValue = string.Empty,
                RequiredAmount = 0.00m
            };
        }

        public async Task<LoanPersonalApplicationDetailDto> SaveLoanPersonalApplicationDetail(LoanPersonalApplicationDetailDto request)
        {
            if (request == null) throw new ArgumentNullException(nameof(LoanPersonalApplicationDetailDto));
            var loanPersonalApplicationDetail = _mapper.Map<LoanPersonalApplicationDetail>(request);
            await ValidateMandatoryFieldsForLoanPersonalApplicationDetail(loanPersonalApplicationDetail);
            loanPersonalApplicationDetail = loanPersonalApplicationDetail.Id > 0 ? await _iLoanApplicationUow.LoanPersonalApplicationDetailRepo.UpdateLoanPersonalApplicationDetail(request) : await _iLoanApplicationUow.LoanPersonalApplicationDetailRepo.InsertLoanPersonalApplicationDetail(loanPersonalApplicationDetail);
            await _iLoanApplicationUow.SaveChangesAsync();
            return _mapper.Map<LoanPersonalApplicationDetailDto>(loanPersonalApplicationDetail);
        }

        private async Task ValidateMandatoryFieldsForLoanPersonalApplicationDetail(LoanPersonalApplicationDetail request)
        {
            await AddErrorIf(() => string.IsNullOrWhiteSpace(request.RequiredForValue), "Required For Value");
            await AddErrorIf(() => string.IsNullOrWhiteSpace(request.PurposeTypeValue), "Purpose Type Value");
            await AddErrorIf(() => request.RequiredAmount <= 0, "Required Amount");

            async Task AddErrorIf(Func<bool> condition, string fieldName)
            {
                if (condition())
                    request.errorMsgList.Add(await _iLoanApplicationUow.MessageRepo.GetMessageByNo(2, fieldName));
            }

            if (request.HasError)
                throw new BusinessException(request.errorMsgList.Select(x => x.Msg).ToList(), HttpStatusCode.BadRequest);
        }

        public async Task<LoanPersonalApplicationDetailDto> OpenLoanPersonalApplicationDetail(long loanPersonalApplicationDetailId)
        {
            return _mapper.Map<LoanPersonalApplicationDetailDto>(await _iLoanApplicationUow.LoanPersonalApplicationDetailRepo.GetLoanPersonalApplicationDetailById(loanPersonalApplicationDetailId) ?? throw new BusinessException("Id not found"));
        }

        public async Task<LoanVehicleApplicationDetailDto> CreateLoanVehicleApplicationDetail()
        {
            return new LoanVehicleApplicationDetailDto()
            {
                LoanPurposeTypeValue = LoanApplicationConstants.LoanVehicleApplicationDetail.Personal,
                VehicleTypeValue = LoanApplicationConstants.LoanVehicleApplicationDetail.Car,
                VehicleCategoryValue = LoanApplicationConstants.LoanVehicleApplicationDetail.New,
                VehicleManufacturerName = string.Empty,
                VehicleMakeName = string.Empty,
                VehicleModelName = string.Empty,
                VehicleVariantName = string.Empty,
                ChassisNo = string.Empty,
                DealerName = string.Empty,
                DealerCode = string.Empty,
                ManufacturedDate = DateTime.UtcNow,
                VehicleCost = 0.00m,
                AccessoriesCost = 0.00m,
                InsuranceCost = 0.00m,
                RoadTax = 0.00m
            };
        }

        public async Task<LoanVehicleApplicationDetailDto> SaveLoanVehicleApplicationDetail(LoanVehicleApplicationDetailDto request)
        {
            if (request == null) throw new ArgumentNullException(nameof(LoanVehicleApplicationDetailDto));
            var loanVehicleApplicationDetail = _mapper.Map<LoanVehicleApplicationDetail>(request);
            await ValidateMandatoryFieldsForLoanVehicleApplicationDetail(loanVehicleApplicationDetail);
            loanVehicleApplicationDetail = loanVehicleApplicationDetail.Id > 0 ? await _iLoanApplicationUow.LoanVehicleApplicationDetailRepo.UpdateLoanVehicleApplicationDetail(request) : await _iLoanApplicationUow.LoanVehicleApplicationDetailRepo.InsertLoanVehicleApplicationDetail(loanVehicleApplicationDetail);
            await _iLoanApplicationUow.SaveChangesAsync();
            return _mapper.Map<LoanVehicleApplicationDetailDto>(loanVehicleApplicationDetail);
        }

        private async Task ValidateMandatoryFieldsForLoanVehicleApplicationDetail(LoanVehicleApplicationDetail request)
        {
            await AddErrorIf(() => string.IsNullOrWhiteSpace(request.LoanPurposeTypeValue), "Loan Purpose Type Value");
            await AddErrorIf(() => string.IsNullOrWhiteSpace(request.VehicleTypeValue), "Vehicle Type Value");
            await AddErrorIf(() => string.IsNullOrWhiteSpace(request.VehicleCategoryValue), "Vehicle Category Value");
            await AddErrorIf(() => string.IsNullOrWhiteSpace(request.VehicleManufacturerName), "Vehicle Manufacturer Name");
            await AddErrorIf(() => string.IsNullOrWhiteSpace(request.VehicleMakeName), "Vehicle Make Name");
            await AddErrorIf(() => string.IsNullOrWhiteSpace(request.VehicleModelName), "Vehicle Model Name");
            await AddErrorIf(() => string.IsNullOrWhiteSpace(request.VehicleVariantName), "Vehicle Variant Name");
            await AddErrorIf(() => string.IsNullOrWhiteSpace(request.ChassisNo), "Chassis No");
            await AddErrorIf(() => string.IsNullOrWhiteSpace(request.DealerName), "Dealer Name");
            await AddErrorIf(() => string.IsNullOrWhiteSpace(request.DealerCode), "Dealer Code");
            await AddErrorIf(() => request.VehicleCost <= 0, "Vehicle Cost");
            await AddErrorIf(() => request.AccessoriesCost <= 0, "Accessories Cost");
            await AddErrorIf(() => request.InsuranceCost <= 0, "Insurance Cost");
            await AddErrorIf(() => request.RoadTax <= 0, "Road Tax");
            await AddErrorIf(() => request.ManufacturedDate == default, "Manufactured Date");

            async Task AddErrorIf(Func<bool> condition, string fieldName)
            {
                if (condition())
                    request.errorMsgList.Add(await _iLoanApplicationUow.MessageRepo.GetMessageByNo(2, fieldName));
            }

            if (request.HasError)
                throw new BusinessException(request.errorMsgList.Select(x => x.Msg).ToList(), HttpStatusCode.BadRequest);
        }

        public async Task<LoanVehicleApplicationDetailDto> OpenLoanVehicleApplicationDetail(long loanVehicleApplicationDetailId)
        {
            return _mapper.Map<LoanVehicleApplicationDetailDto>(await _iLoanApplicationUow.LoanVehicleApplicationDetailRepo.GetLoanVehicleApplicationDetailById(loanVehicleApplicationDetailId) ?? throw new BusinessException("Id not found"));
        }

        public async Task<LoanBusinessApplicationDetailDto> CreateLoanBusinessApplicationDetail()
        {
            return new LoanBusinessApplicationDetailDto()
            {
                BusinessTypeValue = LoanApplicationConstants.LoanBusinessApplicationDetail.Small,
                PurposeTypeValue = LoanApplicationConstants.LoanBusinessApplicationDetail.New,
                DevelopmentCost = 0.00m,
                InfrastructureCost = 0.00m,
                TravelExpense = 0.00m
            };
        }

        public async Task<LoanBusinessApplicationDetailDto> SaveLoanBusinessApplicationDetail(LoanBusinessApplicationDetailDto request)
        {
            if (request == null) throw new ArgumentNullException(nameof(LoanBusinessApplicationDetailDto));
            var loanBusinessApplicationDetail = _mapper.Map<LoanBusinessApplicationDetail>(request);
            await ValidateMandatoryFieldsForLoanBusinessApplicationDetail(loanBusinessApplicationDetail);
            loanBusinessApplicationDetail = loanBusinessApplicationDetail.Id > 0 ? await _iLoanApplicationUow.LoanBusinessApplicationDetailRepo.UpdateLoanBusinessApplicationDetail(request) : await _iLoanApplicationUow.LoanBusinessApplicationDetailRepo.InsertLoanBusinessApplicationDetail(loanBusinessApplicationDetail);
            await _iLoanApplicationUow.SaveChangesAsync();
            return _mapper.Map<LoanBusinessApplicationDetailDto>(loanBusinessApplicationDetail);
        }

        private async Task ValidateMandatoryFieldsForLoanBusinessApplicationDetail(LoanBusinessApplicationDetail request)
        {
            await AddErrorIf(() => string.IsNullOrWhiteSpace(request.BusinessTypeValue), "Business Type Value");
            await AddErrorIf(() => string.IsNullOrWhiteSpace(request.PurposeTypeValue), "Purpose Type Value");
            await AddErrorIf(() => request.DevelopmentCost <= 0, "Development Cost");
            await AddErrorIf(() => request.InfrastructureCost <= 0, "Infrastructure Cost");
            await AddErrorIf(() => request.TravelExpense <= 0, "Travel Expense");

            async Task AddErrorIf(Func<bool> condition, string fieldName)
            {
                if (condition())
                    request.errorMsgList.Add(await _iLoanApplicationUow.MessageRepo.GetMessageByNo(2, fieldName));
            }

            if (request.HasError)
                throw new BusinessException(request.errorMsgList.Select(x => x.Msg).ToList(), HttpStatusCode.BadRequest);
        }

        public async Task<LoanBusinessApplicationDetailDto> OpenLoanBusinessApplicationDetail(long loanBusinessApplicationDetailId)
        {
            return _mapper.Map<LoanBusinessApplicationDetailDto>(await _iLoanApplicationUow.LoanBusinessApplicationDetailRepo.GetLoanBusinessApplicationDetailById(loanBusinessApplicationDetailId) ?? throw new BusinessException("Id not found"));
        }

        public async Task<LoanAgricultureApplicationDetailDto> CreateLoanAgricultureApplicationDetail()
        {
            return new LoanAgricultureApplicationDetailDto()
            {
                AgricultureLandArea = 0.00m,
                TotalLandCost = 0.00m,
                CultivatedCropName = string.Empty,
                LoanAddress = string.Empty,
            };
        }

        public async Task<LoanAgricultureApplicationDetailDto> SaveLoanAgricultureApplicationDetail(LoanAgricultureApplicationDetailDto request)
        {
            if (request == null) throw new ArgumentNullException(nameof(LoanAgricultureApplicationDetailDto));
            var loanAgricultureApplicationDetail = _mapper.Map<LoanAgricultureApplicationDetail>(request);
            await ValidateMandatoryFieldsForLoanAgricultureApplicationDetail(loanAgricultureApplicationDetail);
            loanAgricultureApplicationDetail = loanAgricultureApplicationDetail.Id > 0 ? await _iLoanApplicationUow.LoanAgricultureApplicationDetailRepo.UpdateLoanAgricultureApplicationDetail(request) : await _iLoanApplicationUow.LoanAgricultureApplicationDetailRepo.InsertLoanAgricultureApplicationDetail(loanAgricultureApplicationDetail);
            await _iLoanApplicationUow.SaveChangesAsync();
            return _mapper.Map<LoanAgricultureApplicationDetailDto>(loanAgricultureApplicationDetail);
        }

        private async Task ValidateMandatoryFieldsForLoanAgricultureApplicationDetail(LoanAgricultureApplicationDetail request)
        {
            await AddErrorIf(() => request.TotalLandCost <= 0, "Total Land Cost");
            await AddErrorIf(() => request.AgricultureLandArea <= 0, "Agriculture Land Area");
            await AddErrorIf(() => string.IsNullOrWhiteSpace(request.LoanAddress), "Loan Address");
            await AddErrorIf(() => string.IsNullOrWhiteSpace(request.CultivatedCropName), "Cultivated Crop Name");

            async Task AddErrorIf(Func<bool> condition, string fieldName)
            {
                if (condition())
                    request.errorMsgList.Add(await _iLoanApplicationUow.MessageRepo.GetMessageByNo(2, fieldName));
            }

            if (request.HasError)
                throw new BusinessException(request.errorMsgList.Select(x => x.Msg).ToList(), HttpStatusCode.BadRequest);
        }

        public async Task<LoanAgricultureApplicationDetailDto> OpenLoanAgricultureApplicationDetail(long loanAgricultureApplicationDetailId)
        {
            return _mapper.Map<LoanAgricultureApplicationDetailDto>(await _iLoanApplicationUow.LoanAgricultureApplicationDetailRepo.GetLoanAgricultureApplicationDetailById(loanAgricultureApplicationDetailId) ?? throw new BusinessException("Id not found"));
        }

        #endregion

    }
}



