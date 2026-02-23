using AutoMapper;
using Finance.Domain;
using Finance.Interfaces;
using Galaxy.Domain.Exceptions;
using Galaxy.Domain.Models;
using Galaxy.Dto;
using ITGAdmin.Constant.Constants;
using LMS.Constants;
using LMS.Dto;
using LMS.S2SLogic;
using LMS.Utility;
using System.Net;

namespace Finance.Application
{
    public class AssignedCashierService : IAssignedCashierService
    {
        private readonly IFinanceUow _financeUow;
        private readonly IMapper _mapper;
        private readonly IS2SLogic _s2SLogic;
        protected readonly BaseRequestProfile _userProfile;
        public AssignedCashierService(IFinanceUow financeUow, IMapper mapper, IS2SLogic S2SLogic, BaseRequestProfile UserProfile)
        {
            _financeUow = financeUow;
            _mapper = mapper;
            _s2SLogic = S2SLogic;
            _userProfile = UserProfile;
        }

        #region Search
        public async Task<DDLData> GetCashierSearchInitialData()
        {
            Dictionary<int, string> _keyValueMappings = new Dictionary<int, string>
                {
                    { FinanceConstants.CashCounters.Status.Id, "DDLCashCounterStatus" },{CommonConstants.Branch.Id, "DDLBranch" }
                };

            return new DDLData { data = await _financeUow.ConfigValueRepo.LoadConfigDDLs(_keyValueMappings) };
        }

        public async Task<CashierSearchDto> GetCashierSearch()
        {
            return new CashierSearchDto();
        }

        public async Task<SearchResult<CashierSearchResultsDto>> SearchCashier(CashierSearchDto request)
        {
            ArgumentNullException.ThrowIfNull(request, nameof(request));

            if (string.IsNullOrEmpty(request.OrderByColumnName))
            {
                request.OrderByColumnName = nameof(CashierSearchResultsDto.Id);
            }
            try
            {
                var result = await _financeUow.CashierSearchRepo.SearchAsync(request);
                if (result != null)
                {
                    result.Msg ??= new AppMessage();

                    result.Msg.InfoMessage = result.TotalCount > 0
                        ? _mapper.Map(await _financeUow.MessageRepo.GetMessageByNo(4, result.TotalCount), result.Msg.InfoMessage)
                        : _mapper.Map(await _financeUow.MessageRepo.GetMessageByNo(3), result.Msg.InfoMessage);
                    return result;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return new SearchResult<CashierSearchResultsDto>();
        }

        public async Task<ByteResponse> GenerateCashierSearchResultAsCSV(CashierSearchDto cashierSearchDto)
        {
            return await GenerateExportFileAsync(cashierSearchDto, isExcel: true);
        }

        private async Task<ByteResponse> GenerateExportFileAsync(CashierSearchDto request, bool isExcel)
        {
            request.OrderByColumnName = string.IsNullOrEmpty(request.OrderByColumnName)
                ? nameof(CashierSearchResultsDto.Id)
                : request.OrderByColumnName;

            var items = await _financeUow.CashierSearchRepo.SearchAsync(request);
            var dataTable = FileWrapper.ConvertListObjectToDataTable(items.Items);
            var basePath = await GetAttachmentBasePathAsync();

            var exportRequest = new ExcelExportRequest
            {
                ScreenName = "Assigned Cashier",
                FolderPath = "Assigned Cashier",
                BasePath = basePath,
                ColumnMappings = GetCashierColumnMappings(),
                Data = dataTable
            };

            var response = isExcel
                ? FileWrapper.GenerateExcelFile(exportRequest)
                : FileWrapper.GenerateExcelFile(exportRequest);

            if (response.GeneratedFile?.Length > 0)
            {
                return new ByteResponse
                {
                    ByteData = response.GeneratedFile,
                    ContentType = isExcel ? FileWrapper.file_type_excel : FileWrapper.file_type_pdf,
                    FileName = response.FileName
                };
            }

            throw new BusinessException(
                $"{(isExcel ? "Excel" : "Pdf")} Cannot be Generated Right Now. Please Contact Admin",
                HttpStatusCode.InternalServerError
            );
        }

        private async Task<string> GetAttachmentBasePathAsync() =>
       await _financeUow.ConfigMetaDataRepo.GetConfigMetadataValueByIdAndConstantAndMetadataName(
           CommonConstants.BasePathConfiguration.Id,
           CommonConstants.BasePathConfiguration.AttachmentFolderPathConstants,
               "AttachmentFolder"
           ) ?? string.Empty;

        private Dictionary<string, string> GetCashierColumnMappings() => new()
        {
            { "COUNTERREFNO", "Counter Ref No" },
            { "BRANCH", "Branch" },
            { "CASHIERNAME", "Cashier Name" },
            { "COUNTERNAME", "Counter Name" },
            { "COUNTERNO/COUNTERCODE", "Counter No/Counter Code" },
            { "EFFECTIVEDATE", "Effective Date" },
            { "LASTDATEOFOPERATION", "Last Date of Operation" },
            { "STATUS", "Status" }
        };


        public async Task<ByteResponse> GenerateCashierSearchResultAsPDF(CashierSearchDto cashierSearchDto)
        {
            return await GenerateExportFileAsync(cashierSearchDto, isExcel: false);
        }


        #endregion

        #region Assigned Cashier
        public async Task<DDLData> GetCashierInitialData()
        {
            Dictionary<int, string> _keyValueMappings = new Dictionary<int, string>
                {
                    { CommonConstants.Status.Id, "DDLCashierStatus" }
                };

            return new DDLData { data = await _financeUow.ConfigValueRepo.LoadConfigDDLs(_keyValueMappings) };
        }

        public async Task<DDLData> GetAllCashiersByCashCounterBranch(string branch)
        {
            if (string.IsNullOrEmpty(branch))
            {
                var message = await _financeUow.MessageRepo.GetMessageByNo(2, "Branch");
                throw new BusinessException(message.Msg, HttpStatusCode.BadRequest);
            }
            List<DDLClass> lstddlClass = await _s2SLogic.Admin.LoadAllUserByBranchAndConfigValues(FinanceConstants.DepositBook.DepositBookStatus.Created, FinanceConstants.DepositBook.DepositBookStatus.Id, FinanceConstants.CashierGroup.CashierGrp, string.Empty, branch);

            DDL ldDL = new DDL
            {
                Key = "CashierDDL",
                Value = lstddlClass
            };

            DDLData ddlData = new DDLData();
            ddlData.data.Add(ldDL);

            return ddlData;
        }

        public async Task<CashCounterCashierDto> CreateCashierForCashCounter()
        {
            var user = await _financeUow.CashCounterRepo.GetLoggedInUserInformation(_userProfile.CurrentUser);
            return new CashCounterCashierDto()
            {
                StatusValue = CommonConstants.Status.Active,
                Status = await _financeUow.ConfigValueRepo.LoadConfigDescription(CommonConstants.Status.Id, CommonConstants.Status.Active),
                AssignedToFullName = ConstantWrapper.GetFullName(user),
                StartDate = DateTime.UtcNow
            };
        }


        public async Task<CashCounterCashierDto> SaveCashierForCashCounter(CashCounterCashierDto request)
        {
            if (request == null) return new CashCounterCashierDto();
            var cashCounterAssignedCashier = _mapper.Map<CashCounterAssignedCashier>(request);
            cashCounterAssignedCashier.errorMsgList ??= new List<uMessage>();
            await ValidatemandatoryFields(cashCounterAssignedCashier);
            if (!cashCounterAssignedCashier.HasError)
            {
                try
                {
                    await _financeUow.CashCounterAssignedCashierRepo.ValidateIfTheCashCounterIsApproved(cashCounterAssignedCashier, _financeUow);
                    await _financeUow.CashCounterAssignedCashierRepo.ValidateIfSelectedAssignedUserIsAlreadyExists(cashCounterAssignedCashier, _financeUow);
                }
                catch (BusinessException ex)
                {
                    throw new BusinessException("");
                }
            }
            if (cashCounterAssignedCashier.HasError)
                return _mapper.Map<CashCounterCashierDto>(cashCounterAssignedCashier);
            try
            {
                await _financeUow.BeginTransactionAsync();

                cashCounterAssignedCashier = cashCounterAssignedCashier.Id > 0
                    ? await _financeUow.CashCounterAssignedCashierRepo.UpdateCashier(request)
                    : await _financeUow.CashCounterAssignedCashierRepo.InsertCashier(cashCounterAssignedCashier);

                await _financeUow.SaveChangesAsync();
                await _financeUow.CommitTransactionAsync();
                var Response = _mapper.Map<CashCounterCashierDto>(cashCounterAssignedCashier);
                Response.AssignedToFullName = await GetUserFullNameByUserLoginId(Response.AssignedTo);
                Response.Status = _financeUow.ConfigValueRepo.Query(x => x.ConfigId == cashCounterAssignedCashier.StatusId && x.ConfigConstant == Response.StatusValue).Select(x => x.Description).FirstOrDefault();
                if ((Response.Msg.ErrorMessage == null || Response.Msg.ErrorMessage.Count == 0) && Response.Version > 1)
                {
                    Response.IsReloadCashierHistory = true;
                }
                return Response;
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }

        private async Task ValidatemandatoryFields(CashCounterAssignedCashier cashCounterAssignedCashier)
        {
            if (string.IsNullOrEmpty(cashCounterAssignedCashier.AssignedTo))
            {
                cashCounterAssignedCashier.errorMsgList ??= new List<uMessage>();
                cashCounterAssignedCashier.errorMsgList.Add(await _financeUow.MessageRepo.GetMessageByNo(2, "Assigned User"));
            }

            if (string.IsNullOrEmpty(cashCounterAssignedCashier.StatusValue))
            {
                cashCounterAssignedCashier.errorMsgList ??= new List<uMessage>();
                cashCounterAssignedCashier.errorMsgList.Add(await _financeUow.MessageRepo.GetMessageByNo(2, "Status"));
            }

            if (string.IsNullOrEmpty(cashCounterAssignedCashier.Notes))
            {
                cashCounterAssignedCashier.errorMsgList ??= new List<uMessage>();
                cashCounterAssignedCashier.errorMsgList.Add(await _financeUow.MessageRepo.GetMessageByNo(2, "Notes"));
            }

            if (cashCounterAssignedCashier.StartDate == null)
            {
                cashCounterAssignedCashier.errorMsgList ??= new List<uMessage>();
                cashCounterAssignedCashier.errorMsgList.Add(await _financeUow.MessageRepo.GetMessageByNo(2, "Start Date"));
            }
        }

        public async Task<string> GetUserFullNameByUserLoginId(string userLoginId)
        {
            var entityUser = await _financeUow.DepositBookRepo.GetLoggedInUserInformation(userLoginId);
            string firstName = entityUser?.FirstName?.Trim();
            string middleName = entityUser?.MiddleName?.Trim();
            string lastName = entityUser?.LastName?.Trim();

            return string.Join(" ", new[] { firstName, middleName, lastName }
                .Where(name => !string.IsNullOrWhiteSpace(name)));
        }


        public async Task<CashCounterCashierDto> GetCashierByCashierId(long cashierId)
        {
            if (cashierId == 0)
            {
                var message = await _financeUow.MessageRepo.GetMessageByNo(2, "Cashier Id");
                throw new BusinessException(message.Msg, HttpStatusCode.BadRequest);
            }

            var cashCounterAssignedCashier = await _financeUow.CashCounterAssignedCashierRepo.GetCashierByCashierId(cashierId) ?? new CashCounterAssignedCashier();
            if (cashCounterAssignedCashier == null)
            {
                var message = await _financeUow.MessageRepo.GetMessageByNo(70);
                throw new BusinessException(message.Msg, HttpStatusCode.BadRequest);
            }

            cashCounterAssignedCashier.infoMessge = await _financeUow.MessageRepo.GetMessageByNo(71);
            var response = _mapper.Map<CashCounterCashierDto>(cashCounterAssignedCashier);
            response.IsReloadCashierHistory = _financeUow.CashCounterAssignedCashierHistoryRepo.Query(x => x.CashCounterAssignedCashierId == cashierId).Any();
            return _mapper.Map<CashCounterCashierDto>(cashCounterAssignedCashier);
        }

        public async Task<CashCounterHeaderDto> GetCashierHeaderInformationByAssignedCashierId(long cashCounterId)
        {
            if (cashCounterId == 0)
            {
                var message = await _financeUow.MessageRepo.GetMessageByNo(2, "Cashier Id");
                throw new BusinessException(message.Msg, HttpStatusCode.BadRequest);
            }

            var cashCounter = await _financeUow.CashCounterAssignedCashierRepo.GetCashierHeaderInformationByCashCounterId(cashCounterId) ?? new Domain.CashCounter();
            //var cashCounter =  _FinanceUow.CashCounterRepo.Query(x => x.Id == cashCounterId).FirstOrDefault();
            if (cashCounter == null)
            {
                var message = await _financeUow.MessageRepo.GetMessageByNo(70);
                throw new BusinessException(message.Msg, HttpStatusCode.BadRequest);
            }

            cashCounter.infoMessge = await _financeUow.MessageRepo.GetMessageByNo(71);

            return _mapper.Map<CashCounterHeaderDto>(cashCounter);
        }


        #endregion

        #region Get List
        public async Task<CashCounterCashiers> GetAllCashiersByCashCounterId(long CashCounterId)
        {
            var cashCounterCashiers = await _financeUow.CashCounterAssignedCashierRepo.GetAllCashiersByCashCounterId(CashCounterId) ?? new CashCounterCashiers();

            bool hasData = cashCounterCashiers.Items?.Any() == true;
            int messageNo = hasData ? FinanceConstants.MessageNo.No_1013 : FinanceConstants.MessageNo.No_1014;

            cashCounterCashiers.Msg ??= new AppMessage();
            cashCounterCashiers.Msg.InfoMessage = _mapper.Map<uMessageDto>(
                await _financeUow.MessageRepo.GetMessageByNo(messageNo)
            );

            return cashCounterCashiers;
        }

        public async Task<CashCounterCashierHistorySectionDto> GetCashierHistoryByCashierId(long CashierId)
        {
            if (CashierId == 0)
                throw new BusinessException(await _financeUow.MessageRepo.GetMessageByNo(2, "Assigned Cashier Id"), HttpStatusCode.BadRequest);
            var cashCounterCashierHistories = await _financeUow.CashCounterAssignedCashierHistoryRepo.GetCashierHistoryByCashierId(CashierId) ?? new CashCounterCashierHistorySectionDto();

            bool hasData = cashCounterCashierHistories.Items?.Any() == true;
            int messageNo = hasData ? FinanceConstants.MessageNo.No_1015 : FinanceConstants.MessageNo.No_1016;

            cashCounterCashierHistories.Msg ??= new AppMessage();
            cashCounterCashierHistories.Msg.InfoMessage = _mapper.Map<uMessageDto>(
                await _financeUow.MessageRepo.GetMessageByNo(messageNo)
            );

            return cashCounterCashierHistories;
        }

        public async Task<cashCounterDepositBookDto> GetAllDepositBookByCashierId(long CashierId, long CashCounterId)
        {
            var cashCounterDepositBookDto = await _financeUow.DepositBookRepo.GetAllDepositBookByCashierId(CashierId, CashCounterId) ?? new cashCounterDepositBookDto();

            bool hasData = cashCounterDepositBookDto.Items?.Any() == true;
            int messageNo = hasData ? FinanceConstants.MessageNo.No_1017 : FinanceConstants.MessageNo.No_1016;

            cashCounterDepositBookDto.Msg ??= new AppMessage();
            cashCounterDepositBookDto.Msg.InfoMessage = _mapper.Map<uMessageDto>(
                await _financeUow.MessageRepo.GetMessageByNo(messageNo)
            );

            return cashCounterDepositBookDto;
        }
        #endregion
    }
}
