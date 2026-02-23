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
using Microsoft.EntityFrameworkCore;
using System.Collections.ObjectModel;
using System.Net;
using StatusHistorySection = LMS.Dto.StatusHistorySection;

namespace Finance.Application
{
    public class DepositBookService : IDepositBookService
    {
        private readonly IFinanceUow _financeUow;
        protected readonly BaseRequestProfile _UserProfile;
        private readonly IS2SLogic _s2SLogic;
        private readonly IMapper _mapper;
        public DepositBookService(IFinanceUow financeUow, IMapper mapper, BaseRequestProfile UserProfile, IS2SLogic S2SLogic)
        {
            _financeUow = financeUow;
            _UserProfile = UserProfile;
            _mapper = mapper;
            _s2SLogic = S2SLogic;
        }


        #region DepositBook Search Initial Data

        public async Task<DDLData> GetDepositBookSearchInitialData()
        {
            Dictionary<int, string> keyValueMappings = new Dictionary<int, string>
            {
                { FinanceConstants.DepositBook.DepositBookStatus.Id, "DDLDepositBookStatus" },
                { CommonConstants.Branch.Id, "BranchDDL" }
            };
            DDLData dDLData = new DDLData();
            var lstddlClass = await _s2SLogic.Admin.GetUsersBasedOnConfiguredGroup(FinanceConstants.DepositBook.DepositBookStatus.Id, FinanceConstants.DepositBook.DepositBookStatus.Created,
                FinanceConstants.CashierGroup.CashierGrp) ?? new List<DDLClass>();
            DDL ldDL = new DDL
            {
                Key = "CashierDDL",
                Value = lstddlClass
            };
            dDLData.data.Add(ldDL);
            List<DDL> task = await _financeUow.ConfigValueRepo.LoadConfigDDLs(keyValueMappings);
            dDLData.data.AddRange(task);
            return dDLData;
        }

        #endregion

        #region Search Deposit Book

        public async Task<DepositBookSearchDto> GetDepositBookSearch()
        {
            return new DepositBookSearchDto();
        }

        public async Task<SearchResult<DepositBookSearchResultDto>> SearchDepositBook(DepositBookSearchDto depositBookSearch)
        {
            ArgumentNullException.ThrowIfNull(depositBookSearch, nameof(depositBookSearch));
            if (string.IsNullOrEmpty(depositBookSearch.OrderByColumnName))
            {
                depositBookSearch.OrderByColumnName = nameof(DepositBookSearchResultDto.Id);
            }
            try
            {
                var result = await _financeUow.DepositBookSearchRepo.SearchAsync(depositBookSearch);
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
            return new SearchResult<DepositBookSearchResultDto>();
        }

        #endregion

        #region Generate Deposit Book Export File   

        public async Task<ByteResponse> GenerateDepositBookSearchResultAsExcel(DepositBookSearchDto depositBookSearch)
        {
            return await GenerateExportFileAsync(depositBookSearch, isExcel: true);
        }

        private async Task<ByteResponse> GenerateExportFileAsync(DepositBookSearchDto request, bool isExcel)
        {
            var items = await _financeUow.DepositBookSearchRepo.SearchAsync(request);
            var dataTable = FileWrapper.ConvertListObjectToDataTable(items.Items);
            var basePath = await GetAttachmentBasePathAsync();

            var exportRequest = new ExcelExportRequest
            {
                ScreenName = "DepositBook",
                FolderPath = "DepositBook",
                BasePath = basePath,
                ColumnMappings = GetDepositBookColumnMappings(),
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


        private Dictionary<string, string> GetDepositBookColumnMappings() => new()
        {
            { "DEPOSITBOOKNO", "Deposit Book No" },
            { "BRANCH", "Branch" },
            { "CASHCOUNTERNO", "Counter No" },
            { "EFFECTIVEDATE", "Effective Date" },
            { "CASHIER", "Cashier Name" },
            { "TOTALRECEIPTAMOUNT", "Total Transaction Amount" },
            { "STATUS", "Status" }
        };

        #endregion

        #region GetDepositBookInitialData
        public async Task<DDLData> GetDepositBookInitialData()
        {
            Dictionary<int, string> keyValueMappings = new Dictionary<int, string>
            {
                { FinanceConstants.DepositBook.DepositBookStatus.Id, "DDLDepositBookStatus" }
            };
            DDLData dDLData = new DDLData();
            dDLData.data.Add(await GetAllBranchByLoggedInUser() ?? new DDL { Key = "BranchDDL" });
            List<DDL> task = await _financeUow.ConfigValueRepo.LoadConfigDDLs(keyValueMappings);
            dDLData.data.AddRange(task);
            return dDLData;
        }

        #endregion

        #region GetAllBranchByLoggedInUser
        private async Task<DDL> GetAllBranchByLoggedInUser()
        {
            var entityUser = await _financeUow.DepositBookRepo.GetLoggedInUserInformation(_UserProfile.CurrentUser);
            List<DDLClass> lstddlClass = await _s2SLogic.Admin.LoadAllBranchesDDLByUserSerialID(entityUser.Id) ?? new List<DDLClass>();
            return new DDL
            {
                Key = "BranchDDL",
                Value = lstddlClass
            };
        }

        #endregion

        #region Deposit Book

        public async Task<DepositBookDto> CreateDepositBook()
        {
            DepositBookDto depositBookDto = new DepositBookDto();
            depositBookDto.branchDDL = await GetAllBranchByLoggedInUser();
            depositBookDto.StatusValue = FinanceConstants.DepositBook.DepositBookStatus.Created;
            depositBookDto.StatusId = FinanceConstants.DepositBook.DepositBookStatus.Id;
            depositBookDto.StatusDescription = FinanceConstants.DepositBook.DepositBookStatus.InitialStatusDescription;
            depositBookDto.CashierName = await GetUserFullNameByUserLoginId(_UserProfile.CurrentUser);
            depositBookDto.EffectiveDate = DateTime.UtcNow;

            return depositBookDto;
        }


        public async Task<DDL> GetAllCashCounterByBranchValue(string BranchValue)
        {
            if (string.IsNullOrEmpty(BranchValue) || string.IsNullOrEmpty(_UserProfile.CurrentUser))
                return new DDL { Key = "CashCounterDDL" };

            //var cashCounters = (from c in _financeUow.CashCounterRepo.Query(x => true, false)
            //                    join cac in _financeUow.CashCounterAssignedCashierRepo.Query(x => true, false)
            //                        on c.Id equals cac.CashCounterId into cashierGroup
            //                    from cashier in cashierGroup.DefaultIfEmpty()
            //                    where c.BranchValue == BranchValue && cashier != null && cashier.AssignedTo == _UserProfile.CurrentUser
            //                    select new DDLClass
            //                    {
            //                        Id = c.Id,
            //                        Constant = c.CashCounterNo,
            //                        Description = c.CashCounterName
            //                    }).ToList();

            var cashCounters = (from c in _financeUow.CashCounterRepo.Query(x => true, false)   ////
                                join cac in _financeUow.CashCounterAssignedCashierRepo.Query(x => true, false)
                                on c.Id equals cac.CashCounterId into cashierGroup
                                from cashier in cashierGroup
                                .Where(x => x.AssignedTo == _UserProfile.CurrentUser)
                                .DefaultIfEmpty()
                                where c.BranchValue == BranchValue
                                select new DDLClass
                                {
                                    Id = c.Id,
                                    Constant = c.CashCounterNo,
                                    Description = c.CashCounterName
                                }).ToList();

            return new DDL
            {
                Key = "CashCounterDDL",
                Value = cashCounters
            };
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


        public async Task<DepositBookDto> SaveDepositBook(DepositBookDto depositBookDto)
        {
            if (depositBookDto == null) return new DepositBookDto();

            var depositBook = _mapper.Map<DepositBook>(depositBookDto);
            await CheckIfValidUserSaveDepositBook(depositBook.StatusValue, depositBook.Id);
            await DepositBookMandatoryFieldValidation(depositBook);
            await _financeUow.DepositBookRepo.DepositBookStatusValidation(depositBook, _UserProfile.CurrentUser);
            await SetAssignedCashier(depositBook);

            await _financeUow.BeginTransactionAsync();

            depositBook = depositBook.Id > 0
                ? await _financeUow.DepositBookRepo.UpdateDepositBook(depositBookDto)
                : await _financeUow.DepositBookRepo.InsertDepositBook(depositBook);
            if (depositBookDto.Id == 0)
            {
                await SaveDepositBookSummaryInitial(depositBook);
                await SaveDepositBookChequeOpeningBalanceAndChequeDetail(depositBook);
            }
            var CashCounter = await _financeUow.CashCounterRepo.Query(x => x.Id == depositBook.CashCounterId).AsNoTracking().Include(x => x.Branch).FirstOrDefaultAsync();
            var CashCounterAssignedCashier = await _financeUow.CashCounterAssignedCashierRepo.Query(x => x.Id == depositBook.CashCounterAssignedCashierId).AsNoTracking().FirstOrDefaultAsync();
            await _financeUow.SaveChangesAsync();
            await _financeUow.CommitTransactionAsync();

            depositBookDto = _mapper.Map<DepositBookDto>(depositBook);
            depositBookDto.CashierName = await GetUserFullNameByUserLoginId(CashCounterAssignedCashier.AssignedTo);
            depositBookDto.CashCounterName = CashCounter.CashCounterName;
            depositBookDto.CashCounterNo = CashCounter.CashCounterNo;
            depositBookDto.BranchValue = CashCounter.BranchValue;
            depositBookDto.BranchName = CashCounter.Branch.Description;
            return depositBookDto;
        }

        public async Task CheckIfValidUserSaveDepositBook(string StatusValue, long depositBookId)
        {
            if (depositBookId == 0)
            {
                if (StatusValue == FinanceConstants.DepositBook.DepositBookStatus.Created)
                {
                    var entityUser = await _financeUow.DepositBookRepo.GetLoggedInUserInformation(_UserProfile.CurrentUser);
                    if (!await _s2SLogic.Admin.ValidateUserInConfiguredGroup(FinanceConstants.DepositBook.DepositBookStatus.Id, StatusValue, FinanceConstants.CashierGroup.CashierGrp, entityUser.Id))
                        throw new BusinessException(await _financeUow.MessageRepo.GetMessageByNo(48), HttpStatusCode.BadRequest);
                }
            }
            else
            {
                var exsitsDepositBook = await _financeUow.DepositBookRepo.Query(x => x.Id == depositBookId).FirstOrDefaultAsync();
                if (exsitsDepositBook != null && exsitsDepositBook.CreatedBy != _UserProfile.CurrentUser)
                    throw new BusinessException("Only the user who created the deposit book can edit it.", HttpStatusCode.BadRequest);
                else
                {
                    if (await _financeUow.ReceiptRepo.Query(x => x.CashCounterDepositBookId == depositBookId && x.ReceiptStatusValue != FinanceConstants.Receipt.Status.Cancelled).AnyAsync())
                        throw new BusinessException("Since a receipt has been issued against the deposit book, it cannot be edited.", HttpStatusCode.BadRequest);
                }
            }
        }

        private async Task DepositBookMandatoryFieldValidation(DepositBook depositBook)
        {
            if (depositBook.CashCounterId == 0)
                throw new BusinessException(await _financeUow.MessageRepo.GetMessageByNo(2, "Cash Counter"), HttpStatusCode.BadRequest);
        }

        private async Task SetAssignedCashier(DepositBook depositBook)
        {
            if (depositBook.Id == 0)
            {
                var assignedCashier = await _financeUow.CashCounterAssignedCashierRepo.Query(x => x.CashCounterId == depositBook.CashCounterId && x.StatusValue == CommonConstants.Status.Active && x.AssignedTo == _UserProfile.CurrentUser && ((x.EndDate != null && x.EndDate.Value.Date >= DateTime.Now.Date) || x.StartDate.Date <= DateTime.Now.Date)).FirstOrDefaultAsync();

                if (assignedCashier != null && assignedCashier.Id > 0)
                    depositBook.CashCounterAssignedCashierId = assignedCashier.Id;
                else
                    throw new BusinessException(await _financeUow.MessageRepo.GetMessageByNo(3556), HttpStatusCode.BadRequest);
            }
        }

        #region SaveDepositBookSummaryInitial
        private async Task<DepositBook> SaveDepositBookSummaryInitial(DepositBook depositBook)
        {
            var cashCounter = await _financeUow.CashCounterRepo.Query(x => x.Id == depositBook.CashCounterId).FirstOrDefaultAsync();

            if (cashCounter == null)
                throw new BusinessException(await _financeUow.MessageRepo.GetMessageByNo(3557), HttpStatusCode.BadRequest);

            var depositBookSummaryCash = await _financeUow.DepositBookSummaryRepo.GetDepositBookSummaryByReceiptMode(FinanceConstants.ReceiptDetail.ReceiptMode.Cash, _UserProfile.CurrentUser, cashCounter.BranchValue, string.Empty);

            depositBook.depositBookSummaries ??= new Collection<DepositBookSummary>();

            foreach (var summary in depositBookSummaryCash)
            {
                if (Math.Abs(summary.ClosingAmount - summary.CollectedByFinance) != 0)
                {
                    var depositBookSummary = new DepositBookSummary
                    {
                        ReceiptModeValue = summary.ReceiptModeValue,
                        //receiptMode = receiptModeTask.Result,
                        CurrencyValue = summary.CurrencyValue,
                        //currency = currencyTask.Result,
                        OpeningAmount = Math.Abs(summary.ClosingAmount - summary.CollectedByFinance),
                        ComputedAmount = Math.Abs(summary.ClosingAmount - summary.CollectedByFinance)
                    };

                    await ValidToSaveDepositBookSummary(depositBook, depositBookSummary);

                    //var combinedList = (await _FinanceUow.DepositBookSummaryDenominationRepo.CreateDepositBookSummaryNomination(CommonConstants.Yes, depositBookSummary)).Concat(await _FinanceUow.DepositBookSummaryDenominationRepo.CreateDepositBookSummaryNomination(CommonConstants.No, depositBookSummary)).ToList();
                    depositBook.depositBookSummaries.Add(depositBookSummary);
                }
            }
            return depositBook;
        }

        #endregion

        #region validToSaveDepositBookSummary
        public async Task ValidToSaveDepositBookSummary(DepositBook depositBook, Domain.DepositBookSummary depositBookSummary)
        {
            if (depositBook.StatusValue == FinanceConstants.DepositBook.DepositBookStatus.Open)
                await CheckIfTheSummaryAmountIsChanged(depositBookSummary, depositBook.StatusValue);
            else if (depositBook.StatusValue == FinanceConstants.DepositBook.DepositBookStatus.Closed)
                await CheckIfTheSummaryAmountIsChanged(depositBookSummary, depositBook.StatusValue);
            else if (depositBook.StatusValue == FinanceConstants.DepositBook.DepositBookStatus.Created)
                await CheckIfTheSummaryAmountIsChanged(depositBookSummary, depositBook.StatusValue);
            else if (depositBook.StatusValue == FinanceConstants.DepositBook.DepositBookStatus.FullyReconciled || depositBook.StatusValue == FinanceConstants.DepositBook.DepositBookStatus.PartlyReconciled)
                throw new BusinessException(await _financeUow.MessageRepo.GetMessageByNo(3558), HttpStatusCode.BadRequest);
        }
        #endregion

        #region CheckIfTheSummaryAmountIsChanged
        private async Task CheckIfTheSummaryAmountIsChanged(DepositBookSummary depositBookSummary, string StatusValue)
        {
            var PreSummary = await _financeUow.DepositBookSummaryRepo.Query(x => x.Id == depositBookSummary.Id).FirstOrDefaultAsync();
            if (PreSummary != null && PreSummary.Id > 0)
            {
                if (depositBookSummary.OpeningAmount != PreSummary.OpeningAmount)
                {
                    var entityUser = await _financeUow.DepositBookRepo.GetLoggedInUserInformation(_UserProfile.CurrentUser);
                    if (!await _s2SLogic.Admin.ValidateUserInConfiguredGroup(FinanceConstants.DepositBook.DepositBookStatus.Id, FinanceConstants.DepositBook.DepositBookStatus.Open, FinanceConstants.CashierGroup.CashierGrp, entityUser.Id))
                        throw new BusinessException(await _financeUow.MessageRepo.GetMessageByNo(3559), HttpStatusCode.BadRequest);
                }
                else if (depositBookSummary.CollectedByFinance != PreSummary.CollectedByFinance)
                {
                    var entityUser = await _financeUow.DepositBookRepo.GetLoggedInUserInformation(_UserProfile.CurrentUser);
                    if (!await _s2SLogic.Admin.ValidateUserInConfiguredGroup(FinanceConstants.DepositBook.DepositBookStatus.Id, FinanceConstants.DepositBook.DepositBookStatus.Open, FinanceConstants.CashierGroup.CashierGrp, entityUser.Id))
                        throw new BusinessException(await _financeUow.MessageRepo.GetMessageByNo(3560), HttpStatusCode.BadRequest);
                }
                else if (depositBookSummary.ClosingAmount != PreSummary.ClosingAmount)
                {
                    var entityUser = await _financeUow.DepositBookRepo.GetLoggedInUserInformation(_UserProfile.CurrentUser);
                    if (!await _s2SLogic.Admin.ValidateUserInConfiguredGroup(FinanceConstants.DepositBook.DepositBookStatus.Id, FinanceConstants.DepositBook.DepositBookStatus.Created, FinanceConstants.CashierGroup.CashierGrp, entityUser.Id))
                        throw new BusinessException(await _financeUow.MessageRepo.GetMessageByNo(3561), HttpStatusCode.BadRequest);
                }
            }
        }
        #endregion

        #region SaveDepositBookChequeOpeningBalanceAndChequeDetail
        public async Task SaveDepositBookChequeOpeningBalanceAndChequeDetail(DepositBook depositBook)
        {
            var lstChequeDetail = await _financeUow.DepositBookChequeDetailRepo.GetAllDepositBookChequeDetailByLoggerInUser(_UserProfile.CurrentUser, depositBook.Id);

            if (lstChequeDetail != null && lstChequeDetail.Count > 0)
            {
                foreach (var chequeDetail in lstChequeDetail)
                {
                    decimal totalChequeAmount = lstChequeDetail.Where(x => x.currencyValue == chequeDetail.currencyValue).GroupBy(x => x.currencyValue).Sum(g => g.Sum(x => x.ChequeAmount));
                    var depositBookChequeDetail = new DepositBookChequeDetail
                    {
                        ChequeAmount = chequeDetail.ChequeAmount,
                        ChequeNo = chequeDetail.ChequeNo,
                        IssuedDate = chequeDetail.IssuedDate,
                        IssuedBankName = chequeDetail.IssuedBankName,
                        IsOpeningCheque = CommonConstants.Yes,
                        CollectedByFinance = CommonConstants.No,
                        LocationValue = chequeDetail.LocationValue,
                        BranchCode = chequeDetail.BranchCode,
                        ReceiptDetailId = chequeDetail.ReceiptDetailId
                    };
                    if (depositBook.depositBookSummaries != null && depositBook.depositBookSummaries.Any(x => x.ReceiptModeValue == FinanceConstants.ReceiptDetail.ReceiptMode.Cheque && x.CurrencyValue == chequeDetail.currencyValue))
                    {
                        foreach (var summary in depositBook.depositBookSummaries.Where(x => x.ReceiptModeValue == FinanceConstants.ReceiptDetail.ReceiptMode.Cheque))
                        {
                            summary.OpeningAmount = totalChequeAmount;
                        }
                    }
                    else
                    {
                        if (depositBook.depositBookSummaries == null)
                            depositBook.depositBookSummaries = new Collection<DepositBookSummary>();
                        var depositBookSummary = new DepositBookSummary
                        {
                            ReceiptModeValue = FinanceConstants.ReceiptDetail.ReceiptMode.Cheque,
                            OpeningAmount = totalChequeAmount,
                            ChequeReconciled = CommonConstants.No,
                            CurrencyValue = chequeDetail.currencyValue,
                        };
                        depositBookSummary.ComputedAmount = depositBookSummary.OpeningAmount;
                        depositBookSummary.MismatchAmount = Math.Abs(depositBookSummary.ClosingAmount - depositBookSummary.CollectedByFinance);
                        if (depositBookSummary.depositBookChequeDetails == null)
                            depositBookSummary.depositBookChequeDetails = new Collection<DepositBookChequeDetail>();
                        depositBookSummary.depositBookChequeDetails.Add(depositBookChequeDetail);
                        depositBook.depositBookSummaries.Add(depositBookSummary);
                    }
                }
            }
        }
        #endregion


        #region GetDepositBookByDepositBookId
        public async Task<DepositBookDto> GetDepositBookByDepositBookId(long DepositBookId)
        {
            if (DepositBookId == 0)
            {
                var message = await _financeUow.MessageRepo.GetMessageByNo(2, "Deposit Book Id");
                throw new BusinessException(message.Msg, HttpStatusCode.BadRequest);
            }

            var depositBook = await _financeUow.DepositBookRepo.GetDepositBookByDepositBookId(DepositBookId) ?? new DepositBook();
            if (depositBook == null)
            {
                var message = await _financeUow.MessageRepo.GetMessageByNo(70);
                throw new BusinessException(message.Msg, HttpStatusCode.BadRequest);
            }

            depositBook.infoMessge = await _financeUow.MessageRepo.GetMessageByNo(71);

            var response = _mapper.Map<DepositBookDto>(depositBook);
            response.branchDDL = await GetAllBranchByLoggedInUser();


            await GetNotesFlagAccess(response);
            return response;
        }

        private async Task GetNotesFlagAccess(DepositBookDto depositBookDto)
        {
            var entityUser = await _financeUow.DepositBookRepo.GetLoggedInUserInformation(_UserProfile.CurrentUser);
            if (await _s2SLogic.Admin.ValidateUserInConfiguredGroup(FinanceConstants.DepositBook.DepositBookStatus.Id, FinanceConstants.DepositBook.DepositBookStatus.Open, FinanceConstants.CashierGroup.CashierGrp, entityUser.Id))
                depositBookDto.isShowNotesBtn = true;
        }
        #endregion

        #region CheckIfValidUserChangeTheStatus
        public async Task CheckIfValidUserChangeTheStatus(string StatusValue, long depositBookId)
        {
            if (depositBookId != 0)
            {
                if (StatusValue == FinanceConstants.DepositBook.DepositBookStatus.Open)
                {
                    var entityUser = await _financeUow.DepositBookRepo.GetLoggedInUserInformation(_UserProfile.CurrentUser);
                    if (!await _s2SLogic.Admin.ValidateUserInConfiguredGroup(FinanceConstants.DepositBook.DepositBookStatus.Id, StatusValue, FinanceConstants.CashierGroup.CashierGrp, entityUser.Id))
                        throw new BusinessException(await _financeUow.MessageRepo.GetMessageByNo(3552), HttpStatusCode.BadRequest);
                }
                else if (StatusValue == FinanceConstants.DepositBook.DepositBookStatus.Closed)
                {
                    var depositBook = await _financeUow.DepositBookRepo.Query(x => x.Id == depositBookId).FirstOrDefaultAsync();
                    if (depositBook.CreatedBy != _UserProfile.CurrentUser)
                        throw new BusinessException(await _financeUow.MessageRepo.GetMessageByNo(3553), HttpStatusCode.BadRequest);

                    var depositBookSummary = await _financeUow.DepositBookSummaryRepo.Query(x => x.DepositBookId == depositBookId).ToListAsync();
                    if (depositBookSummary != null && depositBookSummary.Count > 0)
                    {
                        if (depositBookSummary.Where(x => x.ComputedAmount != x.ClosingAmount).Any())
                            throw new BusinessException(await _financeUow.MessageRepo.GetMessageByNo(3554), HttpStatusCode.BadRequest);
                    }
                    if (await _financeUow.ReceiptRepo.Query(x => x.CashCounterDepositBookId == depositBookId && (x.ReceiptStatusValue != FinanceConstants.Receipt.Status.Cancelled && x.ReceiptStatusValue != FinanceConstants.Receipt.Status.Completed && x.ReceiptStatusValue != FinanceConstants.Receipt.Status.Reversed)).AnyAsync())
                        throw new BusinessException(await _financeUow.MessageRepo.GetMessageByNo(3576), HttpStatusCode.BadRequest);
                }
                else if (StatusValue == FinanceConstants.DepositBook.DepositBookStatus.FullyReconciled || StatusValue == FinanceConstants.DepositBook.DepositBookStatus.PartlyReconciled)
                {
                    var entityUser = await _financeUow.DepositBookRepo.GetLoggedInUserInformation(_UserProfile.CurrentUser);
                    if (!await _s2SLogic.Admin.ValidateUserInConfiguredGroup(FinanceConstants.DepositBook.DepositBookStatus.Id, StatusValue, FinanceConstants.CashierGroup.CashierGrp, entityUser.Id))
                        throw new BusinessException(await _financeUow.MessageRepo.GetMessageByNo(3555), HttpStatusCode.BadRequest);
                }
            }
        }
        #endregion



        #endregion


        #region Receipt Search

        #region GetDepositBookReceiptSearchInitialData
        public virtual async Task<DDLData> GetDepositBookReceiptSearchInitialData()
        {
            Dictionary<int, string> keyValuePairs = new Dictionary<int, string>
            {
                { FinanceConstants.Receipt.Status.Id, "DDLReceiptStatus" },
                { LoanApplicationConstants.LoanApplicationConst.CurrencyTypeId, "DDLCurrency" }
            };

            return new DDLData { data = await _financeUow.ConfigValueRepo.LoadConfigDDLs(keyValuePairs) };
        }
        #endregion

        #region CreateDepositBookReceiptSearch
        public virtual async Task<DepositBookReceiptSearchDto> CreateDepositBookReceiptSearch() => new DepositBookReceiptSearchDto();

        #endregion

        #region DepositBookReceiptSearch
        public virtual async Task<SearchResult<DepositBookReceiptSearchResultDto>> DepositBookReceiptSearch(DepositBookReceiptSearchDto depositBookSearch)
        {
            ArgumentNullException.ThrowIfNull(depositBookSearch);

            depositBookSearch.OrderByColumnName = string.IsNullOrEmpty(depositBookSearch.OrderByColumnName)
            ? nameof(DepositBookReceiptSearchResultDto.ReceiptId)
            : depositBookSearch.OrderByColumnName;

            var result = await _financeUow.DepositBookReceiptSearchRepo.SearchAsync(depositBookSearch);

            var messageNo = result.TotalCount > 0 ? 4 : 3;
            var message = await _financeUow.MessageRepo.GetMessageByNo(messageNo, result.TotalCount);

            result.Msg.InfoMessage = _mapper.Map(message, result.Msg.InfoMessage);
            return result;
        }
        #endregion

        #region GetAllDepositBookStatusHistoryByDepositBookId
        public async Task<StatusHistorySection> GetAllDepositBookStatusHistoryByDepositBookId(long DepositBookId)
        {
            if (DepositBookId == 0)
                throw new BusinessException(await _financeUow.MessageRepo.GetMessageByNo(2, "Deposit Book Id"), HttpStatusCode.BadRequest);

            var statusHistorySection = await _financeUow.DepositBookStatusHistoryRepo.GetAllDepositBookStatusHistoryByDepositBookId(DepositBookId) ?? new StatusHistorySection();
            bool hasData = statusHistorySection.Items?.Any() == true;
            int messageNo = hasData ? FinanceConstants.MessageNo.No_1023 : FinanceConstants.MessageNo.No_1024;

            statusHistorySection.Msg ??= new AppMessage();
            statusHistorySection.Msg.InfoMessage = _mapper.Map<uMessageDto>(await _financeUow.MessageRepo.GetMessageByNo(messageNo, "Deposit book status history"));
            return statusHistorySection;
        }
        #endregion

        #region GetOpenedDepositBook
        public async Task<DepositBookDto> GetOpenedDepositBook(string currentUser, string open)
        {
            var depositBook = await _financeUow.DepositBookRepo
                 .Query(x => x.StatusValue == FinanceConstants.DepositBook.DepositBookStatus.Open && x.cashCounterAssignedCashier.AssignedTo == currentUser)
                 .OrderByDescending(x => x.CreatedOn)
                 .FirstOrDefaultAsync();

            return _mapper.Map<DepositBookDto>(depositBook);
        }
        #endregion
        #endregion
    }
}
