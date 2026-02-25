using AutoMapper;
using Finance.Interfaces;
using Galaxy.Domain.Exceptions;
using Galaxy.Domain.Models;
using Galaxy.Dto;
using ITGAdmin.Constant.Constants;
using LMS.Constants;
using LMS.Dto;
using LMS.S2SLogic;
using System.Net;

namespace Finance.Application
{
    public class CreditMemoQueryService : ICreditMemoQueryService
    {
        protected readonly IFinanceUow _financeUow;
        protected readonly IS2SLogic _s2SLogic;
        protected readonly IMapper _mapper;
        protected readonly IReceiptService _receiptService;
        protected readonly BaseRequestProfile _userProfile;

        public CreditMemoQueryService(IFinanceUow financeUow, IS2SLogic s2SLogic, IMapper mapper,
            IReceiptService receiptService, BaseRequestProfile userProfile)
        {
            _financeUow = financeUow;
            _s2SLogic = s2SLogic;
            _mapper = mapper;
            _receiptService = receiptService;
            _userProfile = userProfile;
        }

        public async Task<DDLData> GetCreditMemoSearchInitialData()
        {
            DDLData ddlData = new DDLData();
            Dictionary<int, string> _keyValueMappings = new Dictionary<int, string>
                        {
                            { FinanceConstants.CreditMemoConstant.Status.Id,"StatusDDL"}
                        };
            try
            {
                ddlData.data.AddRange(await _financeUow.ConfigValueRepo.LoadConfigDDLs(_keyValueMappings));
            }
            catch (Exception ex)
            {
                throw ex;
            }

            DDL dDL = new DDL
            {
                Key = "CurrencyDDL",
                Value = await _s2SLogic.Admin.GetCurrencyDDL() ?? new List<DDLClass>()
            };
            ddlData.data.Add(dDL);

            return ddlData;
        }

        #region GetCustomerInformationForCreditMemoByCustomerRefNo
        public virtual async Task<CreditMemoHeaderInformationDto> GetCustomerInformationForCreditMemoByCustomerRefNo(string CustomerNo)
        {
            if (string.IsNullOrEmpty(CustomerNo))
                throw new BusinessException(await _financeUow.MessageRepo.GetMessageByNo(2, "Member No"), HttpStatusCode.BadRequest);

            var response = await _s2SLogic.Customer.GetCustomerInfoByCustomerNo(CustomerNo);

            if (response == null)
            {
                throw new BusinessException(await _financeUow.MessageRepo.GetMessageByNo(1038), HttpStatusCode.BadRequest);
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

        #region GetCreditMemoStatusDDL
        public async Task<DDL> GetCreditMemoStatusDDL(long creditMemoId)
        {
            var Status = (await _financeUow.CreditMemoRepo.GetCreditMemoById(creditMemoId)).CreditMemoStatusValue;

            DDL DDL = new DDL();
            DDL.Key = "notesDDL";
            DDL.Value.AddRange(await _s2SLogic.Admin.GetConfigValueDDLByConfigID(FinanceConstants.CreditMemoConstant.Status.Id));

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

        #region GetCreditMemosByCustomerId
        public virtual async Task<DDL> GetCreditMemosByCustomerId(long CustomerId)
        {
            return await _financeUow.CreditMemoRepo.GetCreditMemosByCustomerId(CustomerId);
        }
        #endregion

        #region GetAllReciptByCreditMemoId
        public virtual async Task<CreditMemoReceiptsDto> GetAllReciptByCreditMemoId(long creditMemoId)
        {
            var response = await _financeUow.CreditMemoRepo.GetAllReciptByCreditMemoId(creditMemoId);
            response.Msg = new AppMessage();
            response.Msg.InfoMessage = _mapper.Map<uMessageDto>(await _financeUow.MessageRepo.GetMessageByNo(1030, "Receipt Detail"));

            return response;
        }
        #endregion

        #region GetAllRefundRequestByCreditMemoId
        public async Task<CreditMemoRefundRequestsDto> GetAllRefundRequestByCreditMemoId(long creditMemoId)
        {
            var response = await _financeUow.CreditMemoRepo.GetAllRefundRequestByCreditMemoId(creditMemoId);
            response.Msg = new AppMessage();
            response.Msg.InfoMessage = _mapper.Map<uMessageDto>(await _financeUow.MessageRepo.GetMessageByNo(1030, "Refund Request"));
            return response;
        }
        #endregion

        #region GetCreditMemoAssignedOfficerBranchInitialData
        public async Task<DDL> GetCreditMemoAssignedOfficerBranchInitialData()
        {
            return new DDL
            {
                Key = "AssignedOfficerReceivedBranch",
                Value = await _financeUow.ConfigValueRepo.ConvertConfigValuesToDDLClass(CommonConstants.Branch.Id) ?? new List<DDLClass>()
            };
        }
        #endregion

        #region GetCreditMemoAssignedOfficerInitialData
        public async Task<DDL> GetCreditMemoAssignedOfficerInitialData(string Branch, string statusValue)
        {
            DDL DDL = new DDL();
            var val = await _s2SLogic.Admin.LoadAllUserByBranchAndConfigValues(statusValue, FinanceConstants.CreditMemoConstant.Status.Id, "assignedTo", _userProfile.CurrentUser, Branch);

            if (val != null && val.Count > 0)
            {
                DDL.Value = new List<DDLClass>();
                DDL.Value.AddRange(val);
            }
            return DDL;
        }
        #endregion

        #region GetAllCreditMemoNotesById
        public async Task<NotesSection> GetAllCreditMemoNotesById(long creditMemoId)
        {
            var response = await _financeUow.CreditMemoNotesRepo.GetAllCreditMemoNotesById(creditMemoId);
            response.Msg = new AppMessage();
            response.Msg.InfoMessage = _mapper.Map<uMessageDto>(await _financeUow.MessageRepo.GetMessageByNo(3565, "Notes History"));
            return response;
        }
        #endregion

        #region Credit Memo Status History
        public async Task<StatusHistorySection> GetAllCreditMemoStatusHistoryById(long creditMemoId)
        {
            var response = await _financeUow.CreditMemoStatusHistoryRepo.GetAllCreditMemoStatusHistoryById(creditMemoId);
            response.Msg = new AppMessage();
            response.Msg.InfoMessage = _mapper.Map<uMessageDto>(await _financeUow.MessageRepo.GetMessageByNo(902, "Status History"));
            return response;
        }
        #endregion

        #region Credit Memo Email History
        public async Task<EmailHistorySection> GetAllCreditMemoEmailHistoryById(long creditMemoId)
        {
            var response = await _financeUow.CreditMemoEmailHistoryRepo.GetAllCreditMemoEmailHistoryById(creditMemoId);
            response.Msg = new AppMessage();
            response.Msg.InfoMessage = _mapper.Map<uMessageDto>(await _financeUow.MessageRepo.GetMessageByNo(902, "Email History"));
            return response;
        }
        #endregion

        #region GetAllRemittanceByCustomerRefNo
        public virtual async Task<List<RemittanceCreditMemo>> GetAllRemittanceByCustomerRefNo(string CustomerRefNo, long CustomerId)
        {
            if (string.IsNullOrEmpty(CustomerRefNo))
                throw new BusinessException(await _financeUow.MessageRepo.GetMessageByNo(2, "Customer No"), HttpStatusCode.BadRequest);

            if (CustomerId == 0)
                throw new BusinessException(await _financeUow.MessageRepo.GetMessageByNo(2, "Customer Id"), HttpStatusCode.BadRequest);

            var response = (await _financeUow.CreditMemoRepo.GetRemittanceDetailBasedOnCustomer(CustomerId, CustomerRefNo));
            if (response == null || response.Count == 0)
            {
                return new List<RemittanceCreditMemo>();
            }

            List<long> remittanceIds = response?.Select(x => x.RemittanceId ?? 0).ToList();

            var items = await _receiptService.GetRemittancesAvailableAmountsAsync(remittanceIds);

            foreach (var item in response)
            {
                var remittance = items.FirstOrDefault(x => x.Item1 == item.RemittanceId);
                item.RemittanceAvailableAmount = remittance.Item2;
            }
            return response.Where(x => x.RemittanceAvailableAmount > 0).ToList();
        }
        #endregion

        #region CreateCreditMemoAssignedOfficer
        public async Task<AssignedOfficerDetails> CreateCreditMemoAssignedOfficer(long creditMemoId)
        {
            var CreditMemo = await _financeUow.CreditMemoRepo.GetCreditMemoById(creditMemoId);
            if (CreditMemo == null || CreditMemo.Id == 0) return new AssignedOfficerDetails();

            return new AssignedOfficerDetails()
            {
                StatusCode = CreditMemo.CreditMemoStatusValue,
                StatusDescription = CreditMemo.Status != null ? CreditMemo.Status.Description : string.Empty,
            };
        }
        #endregion

        #region Credit Memo Notes
        public async Task<NoteDetails> CreateCreditMemoNotes(long creditMemoId)
        {
            NoteDetails noteDetails = new NoteDetails();
            var CreditMemo = await _financeUow.CreditMemoRepo.GetCreditMemoById(creditMemoId);

            if (CreditMemo == null) return new NoteDetails();

            noteDetails.ForeignKey = creditMemoId;
            noteDetails.EnteredByUserLoginId = _userProfile.CurrentUser;
            noteDetails.EntryDate = DateTime.UtcNow;
            noteDetails.Msg = new AppMessage
            {
                InfoMessage = new uMessageDto
                {
                    Msg = string.Empty,
                }
            };
            if (CreditMemo.CreditMemoStatusValue == FinanceConstants.CreditMemoConstant.Status.Approved)
            {
                noteDetails.StatusCode = FinanceConstants.CreditMemoConstant.Status.Cancelled;
            }
            else
            {
                noteDetails.StatusCode = CreditMemo.CreditMemoStatusValue;
            }
            noteDetails.EnteredBy = await _financeUow.CreditMemoRepo.GetUserNameByLoginId(_userProfile.CurrentUser);

            return noteDetails;
        }
        #endregion
    }
}
