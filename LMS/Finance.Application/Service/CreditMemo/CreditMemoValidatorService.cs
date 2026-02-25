using AutoMapper;
using Finance.Domain;
using Finance.Interfaces;
using Galaxy.Domain.Exceptions;
using Galaxy.Domain.Models;
using Galaxy.Dto;
using LMS.Constants;
using LMS.Dto;
using LMS.S2SLogic;
using System.Net;

namespace Finance.Application
{
    public class CreditMemoValidatorService : ICreditMemoValidatorService
    {
        private readonly IFinanceUow _financeUow;
        private readonly IS2SLogic _s2SLogic;
        private readonly BaseRequestProfile _userProfile;
        private readonly IMapper _mapper;

        public CreditMemoValidatorService(IFinanceUow financeUow, IS2SLogic s2SLogic,
            BaseRequestProfile userProfile, IMapper mapper)
        {
            _financeUow = financeUow;
            _s2SLogic = s2SLogic;
            _userProfile = userProfile;
            _mapper = mapper;
        }

        public virtual async Task ValidateCreditMemoNotes(CreditMemoNotes creditMemoNotes)
        {
            creditMemoNotes.errorMsgList = new List<uMessage>();

            if (string.IsNullOrEmpty(creditMemoNotes.CreditMemoStatusValue))
            {
                creditMemoNotes.errorMsgList.Add(await _financeUow.MessageRepo.GetMessageByNo(2, "Credit Memo Status Value"));
            }
            if (string.IsNullOrEmpty(creditMemoNotes.Notes))
            {
                creditMemoNotes.errorMsgList.Add(await _financeUow.MessageRepo.GetMessageByNo(2, "Notes"));
            }

            if (creditMemoNotes.errorMsgList.Count > 0)
            {
                throw new BusinessException(creditMemoNotes.errorMsgList.Select(x => x.Msg), HttpStatusCode.BadRequest);
            }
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
                throw new BusinessException(await _financeUow.MessageRepo.GetMessageByNo(1032), HttpStatusCode.BadRequest);
            }
        }

        public virtual async Task ValidateCreditMemoMandatoryField(CreditMemo creditMemo)
        {
            if (creditMemo.RemittanceAmount <= 0 || creditMemo.RemittanceAmount == null)
            {
                creditMemo.errorMsgList.Add(await _financeUow.MessageRepo.GetMessageByNo(1033, "Remittance Amount"));
            }
            if (creditMemo.CustomerId <= 0 || creditMemo.CustomerId == null)
            {
                creditMemo.errorMsgList.Add(await _financeUow.MessageRepo.GetMessageByNo(1033, "CustomerId Id"));
            }
            if (creditMemo.AvailableAmount <= 0 || creditMemo.AvailableAmount == null)
            {
                creditMemo.errorMsgList.Add(await _financeUow.MessageRepo.GetMessageByNo(1033, "Available Amount"));
            }
            if (creditMemo.RemittanceDate == null || creditMemo.RemittanceDate == DateOnly.MinValue)
            {
                creditMemo.errorMsgList.Add(await _financeUow.MessageRepo.GetMessageByNo(1033, "Remittance Date"));
            }

            if (creditMemo.CreditMemoDate == null || creditMemo.CreditMemoDate == DateOnly.MinValue)
            {
                creditMemo.errorMsgList.Add(await _financeUow.MessageRepo.GetMessageByNo(1033, "Credit Memo Date"));
            }
            if (creditMemo.CreditMemoAmount <= 0 || creditMemo.CreditMemoAmount == null)
            {
                creditMemo.errorMsgList.Add(await _financeUow.MessageRepo.GetMessageByNo(1033, "Credit Memo Amount"));
            }
            if (string.IsNullOrEmpty(creditMemo.CurrencyValue))
            {
                creditMemo.errorMsgList.Add(await _financeUow.MessageRepo.GetMessageByNo(1033, "Currency Value"));
            }
        }

        public virtual async Task ValidateCreditMemoAlreadyInProgress(CreditMemo creditMemo)
        {
            var ExsistingCreditMemo = await _financeUow.CreditMemoRepo.GetCreditMemoIsAlreadyInProgress(creditMemo);
            if (ExsistingCreditMemo != null && creditMemo.Id == 0)
            {
                creditMemo.errorMsgList.Add(await _financeUow.MessageRepo.GetMessageByNo(1034));
            }
        }

        public virtual async Task ValidateCreditMemoAmount(CreditMemo creditMemo)
        {
            if (creditMemo.CreditMemoAmount > creditMemo.AvailableAmount)
            {
                creditMemo.errorMsgList.Add(await _financeUow.MessageRepo.GetMessageByNo(1035));
            }
        }

        public async Task ValidateCreditMemostatus(CreditMemo creditMemo, CreditMemoNotes creditMemoNotes)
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
                var entityUser = await _s2SLogic.Admin.LoadUserInformationByUserLoginId(_userProfile.CurrentUser);
                if (entityUser == null) return;

                if (!await _s2SLogic.Admin.ValidateUserInConfiguredGroup(FinanceConstants.CreditMemoConstant.Status.Id, creditMemoNotes.CreditMemoStatusValue,
                     FinanceConstants.CreditMemoConstant.Status.StatusFlow, entityUser.Id))
                {
                    throw new BusinessException(await _financeUow.MessageRepo.GetMessageByNo(3610), HttpStatusCode.BadRequest);
                }
            }
        }

        public async Task ValidateIfCreditMemoStatusIsCancelled(long creditMemoId)
        {
            var RefundRequest = await GetAllRefundRequestByCreditMemoId(creditMemoId);
            if (RefundRequest?.RefundRequests?.Count > 0)
            {
                throw new BusinessException(await _financeUow.MessageRepo.GetMessageByNo(3516, "Refund request"), HttpStatusCode.BadRequest);

            }
            var Recipt = await GetAllReciptByCreditMemoId(creditMemoId);
            if (Recipt?.Recipts?.Count > 0)
            {
                throw new BusinessException(await _financeUow.MessageRepo.GetMessageByNo(3516, "Receipt"), HttpStatusCode.BadRequest);

            }
        }

        public async Task<CreditMemoRefundRequestsDto> GetAllRefundRequestByCreditMemoId(long creditMemoId)
        {
            var response = await _financeUow.CreditMemoRepo.GetAllRefundRequestByCreditMemoId(creditMemoId);
            response.Msg = new AppMessage();
            response.Msg.InfoMessage = _mapper.Map<uMessageDto>(await _financeUow.MessageRepo.GetMessageByNo(1030, "Refund Request"));
            return response;
        }

        public virtual async Task<CreditMemoReceiptsDto> GetAllReciptByCreditMemoId(long creditMemoId)
        {
            var response = await _financeUow.CreditMemoRepo.GetAllReciptByCreditMemoId(creditMemoId);
            response.Msg = new AppMessage();
            response.Msg.InfoMessage = _mapper.Map<uMessageDto>(await _financeUow.MessageRepo.GetMessageByNo(1030, "Receipt Detail"));

            return response;
        }
    }
}
