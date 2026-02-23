using AutoMapper;
using Finance.Domain;
using Finance.Interfaces;
using Galaxy.Domain.Models;
using Galaxy.Dto;
using Galaxy.Infra;
using LMS.Constants;
using LMS.Dto;
using LMS.Persistence;
using LMS.Utility;
using Microsoft.EntityFrameworkCore;

namespace Finance.Infra
{
    public class CreditMemoRepo : Repository<CreditMemo>, ICreditMemoRepo
    {
        public readonly LmsDbContext _context;
        private readonly BaseRequestProfile _UserProfile;
        private readonly IMapper _mapper;
        public CreditMemoRepo(LmsDbContext context, IMapper mapper, BaseRequestProfile _userProfile) : base(context)
        {
            _context = context;
            _mapper = mapper;
            _UserProfile = _userProfile;
        }

        public virtual async Task<decimal> GetAllReceiptTotalAmountByCreditMemoId(long creditMemoId)
        {
            decimal? total = await (
        from credit in _context.CreditMemos.AsNoTracking()

        join reciptDet in _context.ReceiptDetails
        on credit.CreditMemoRefNo equals reciptDet.TransactionNumber
             into reciptDetJoin
        from reciptDet in reciptDetJoin.DefaultIfEmpty()

        join recipt in _context.Receipts
        on reciptDet.ReceiptId equals recipt.Id
             into reciptJoin
        from recipt in reciptJoin.DefaultIfEmpty()

        where credit.Id == creditMemoId && reciptDet.ReceiptModeValue == FinanceConstants.ReceiptDetail.ReceiptMode.CreditMemo && recipt.ReceiptStatusValue == FinanceConstants.Receipt.Status.Completed
        select (decimal?)reciptDet.ReceiptAmount
        ).SumAsync();

            return total ?? 0.0m;
        }

        public virtual async Task<CreditMemoReceiptsDto> GetAllReciptByCreditMemoId(long creditMemoId)
        {
            var response = await (from credit in _context.CreditMemos.AsNoTracking()

                                  join reciptDet in _context.ReceiptDetails
                                  on credit.CreditMemoRefNo equals reciptDet.TransactionNumber
                                       into reciptDetJoin
                                  from reciptDet in reciptDetJoin.DefaultIfEmpty()

                                  join recipt in _context.Receipts
                                  on reciptDet.ReceiptId equals recipt.Id
                                       into reciptJoin
                                  from recipt in reciptJoin.DefaultIfEmpty()

                                  join currency in _context.ConfigValues
                                  on new { recipt.ReceiptCurrencyId, recipt.ReceiptCurrencyValue }
                                  equals new { ReceiptCurrencyId = currency.ConfigId, ReceiptCurrencyValue = currency.ConfigConstant }
                                       into currencyJoin
                                  from currency in currencyJoin.DefaultIfEmpty()

                                  join status in _context.ConfigValues
                                  on new { recipt.ReceiptStatusId, recipt.ReceiptStatusValue }
                                  equals new { ReceiptStatusId = status.ConfigId, ReceiptStatusValue = status.ConfigConstant }
                                       into statusJoin
                                  from status in statusJoin.DefaultIfEmpty()
                                  where credit.Id == creditMemoId && reciptDet.ReceiptModeValue == FinanceConstants.ReceiptDetail.ReceiptMode.CreditMemo && recipt.ReceiptStatusValue == FinanceConstants.Receipt.Status.Completed
                                  orderby recipt.Id descending
                                  select new CreditMemoReceiptDto
                                  {
                                      CreditMemoId = credit.Id,
                                      ReceiptId = recipt.Id,
                                      ReceiptRefNo = recipt.ReceiptRefNo,
                                      ReceiptDate = recipt.ReceiptDate ?? DateOnly.FromDateTime(DateTime.MinValue),
                                      ReceiptAmount = recipt.TotalReceiptAmount,
                                      CurrencyValue = recipt.ReceiptCurrencyValue,
                                      CurrencyDescription = currency.Description,
                                      ReceiptStatusValue = recipt.ReceiptStatusValue,
                                      ReceiptStatusDescription = status.Description
                                  }).ToListAsync();

            CreditMemoReceiptsDto CreditMemoReciptsDto = new CreditMemoReceiptsDto();
            CreditMemoReciptsDto.Recipts = new List<CreditMemoReceiptDto>();
            if (response != null && response.Any())
            {
                CreditMemoReciptsDto.Recipts = response;
            }

            return CreditMemoReciptsDto;
        }
        public virtual async Task<CreditMemoRefundRequestsDto> GetAllRefundRequestByCreditMemoId(long creditMemoId)
        {
            var response = await (from credit in _context.CreditMemos.AsNoTracking()


                                  join RefundReqDetail in _context.RefundRequestDetails
                                  on credit.Id equals RefundReqDetail.CreditMemoId
                                       into RefundReqDetailJoin
                                  from RefundReqDetail in RefundReqDetailJoin.DefaultIfEmpty()

                                  join RefundReq in _context.RefundRequests
                                  on RefundReqDetail.RefundRequestId equals RefundReq.Id
                                       into RefundReqJoin
                                  from RefundReq in RefundReqJoin.DefaultIfEmpty()

                                  join currency in _context.ConfigValues
                              on new { RefundReq.RefundCurrencyId, RefundReq.RefundCurrencyValue }
                                   equals new { RefundCurrencyId = currency.ConfigId, RefundCurrencyValue = currency.ConfigConstant }
                                   into currencyJoin
                                  from currency in currencyJoin.DefaultIfEmpty()

                                  join status in _context.ConfigValues
                                  on new { RefundReq.RefundRequestStatusId, RefundReq.RefundRequestStatusValue }
                                   equals new { RefundRequestStatusId = status.ConfigId, RefundRequestStatusValue = status.ConfigConstant }
                                   into statusJoin
                                  from status in statusJoin.DefaultIfEmpty()
                                  where credit.Id == creditMemoId && (RefundReq.RefundRequestStatusValue == FinanceConstants.RefundRequest.RefundRequestStatus.Approved || RefundReq.RefundRequestStatusValue == FinanceConstants.RefundRequest.RefundRequestStatus.Payment_Completed || RefundReq.RefundRequestStatusValue == FinanceConstants.RefundRequest.RefundRequestStatus.Payment_In_Progress)
                                  orderby RefundReq.Id descending
                                  select new CreditMemoRefundRequestDto
                                  {
                                      CreditMemoId = credit.Id,
                                      RefundRequestId = RefundReq.Id,
                                      RefundRequestRefNo = RefundReq.RefundRequestRefNo,
                                      RefundDate = RefundReq.RequestedDate,
                                      RefundAmount = RefundReq.TotalRefundAmount,
                                      CurrencyId = RefundReq.RefundCurrencyId,
                                      CurrencyValue = RefundReq.RefundCurrencyValue,
                                      CurrencyDescription = currency.Description,
                                      RefundStatusId = RefundReq.RefundRequestStatusId,
                                      RefundStatusValue = RefundReq.RefundRequestStatusValue,
                                      RefundStatusDescription = status.Description

                                  }).ToListAsync();


            CreditMemoRefundRequestsDto CreditMemoRefundRequestsDto = new CreditMemoRefundRequestsDto();
            CreditMemoRefundRequestsDto.RefundRequests = new List<CreditMemoRefundRequestDto>();
            if (response != null && response.Any())
            {
                CreditMemoRefundRequestsDto.RefundRequests = response;
            }
            return CreditMemoRefundRequestsDto;
        }

        public async Task<decimal> GetAllRefundRequestTotalAmountByCreditMemoId(long creditMemoId)
        {
            decimal? total = await (
                from detail in _context.RefundRequestDetails

                join RefundReq in _context.RefundRequests
                                  on detail.RefundRequestId equals RefundReq.Id
                                       into RefundReqJoin
                from RefundReq in RefundReqJoin.DefaultIfEmpty()

                where detail.CreditMemoId == creditMemoId && (RefundReq.RefundRequestStatusValue == FinanceConstants.RefundRequest.RefundRequestStatus.Approved || RefundReq.RefundRequestStatusValue == FinanceConstants.RefundRequest.RefundRequestStatus.Payment_Completed || RefundReq.RefundRequestStatusValue == FinanceConstants.RefundRequest.RefundRequestStatus.Payment_In_Progress)
                select (decimal?)detail.RefundAmount
            ).SumAsync();

            return total ?? 0.0m;
        }


        public virtual async Task<CreditMemo> GetCreditMemoById(long creditMemoId, bool istracking = false)
        {
            return await GetByIdAsync(creditMemoId, istracking);
        }

        public virtual async Task<CreditMemo> GetCreditMemoIsAlreadyInProgress(CreditMemo creditMemo)
        {
            return await _context.CreditMemos.FirstOrDefaultAsync(x => x.CustomerId == creditMemo.CustomerId && x.RemittanceId == creditMemo.RemittanceId
            && x.CreditMemoStatusValue != FinanceConstants.CreditMemoConstant.Status.Approved
            && x.CreditMemoStatusValue != FinanceConstants.CreditMemoConstant.Status.FullyPaid
            && x.CreditMemoStatusValue != FinanceConstants.CreditMemoConstant.Status.PartiallyPaid
            && x.CreditMemoStatusValue != FinanceConstants.CreditMemoConstant.Status.Cancelled && x.Id != creditMemo.Id);
        }

        public async Task<DDL> GetCreditMemosByCustomerId(long CustomerId)
        {
            var creditMemos = await _context.CreditMemos
                 .Where(x => x.CustomerId == CustomerId && (
                        x.CreditMemoStatusValue == FinanceConstants.CreditMemoConstant.Status.Approved ||
                        x.CreditMemoStatusValue == FinanceConstants.CreditMemoConstant.Status.PartiallyPaid))
                 .ToListAsync();

            return new DDL
            {
                Key = "CreditMemosDDL",
                Value = creditMemos.Select(x => new DDLClass
                {
                    Id = x.Id,
                    Description = x.CreditMemoRefNo
                })
                .ToList()
            };
        }

        public virtual async Task<List<RemittanceCreditMemo>> GetRemittanceDetailBasedOnCustomer(long CustomerId, string CustomerRefNo)
        {
            var Remittance = await (from Remi in _context.Remittances.AsNoTracking()

                                    join rec in _context.Receipts
                                  on Remi.ReceiptId equals rec.Id
                                       into recReqJoin
                                    from rec in recReqJoin.DefaultIfEmpty()

                                    join deposite in _context.DepositBooks
                                    on rec.CashCounterDepositBookId equals deposite.Id into depositeJoin
                                    from deposite in depositeJoin.DefaultIfEmpty()


                                    where Remi.CustomerId == CustomerId && Remi.CustomerNo == CustomerRefNo
                                                 && (Remi.AllocationStatusValue == FinanceConstants.Remittance.RemittanceAllocation.PartiallyAllocated
                                                     || Remi.AllocationStatusValue == FinanceConstants.Remittance.RemittanceAllocation.UnAllocated)

                                                     && Remi.RemittanceStatusValue != FinanceConstants.Remittance.RemittanceStatus.Cancelled
                                                     &&
                                                     (deposite != null &&
                                                     (deposite.StatusValue == FinanceConstants.DepositBook.DepositBookStatus.PartlyReconciled
                                                     || deposite.StatusValue == FinanceConstants.DepositBook.DepositBookStatus.FullyReconciled))

                                                     && (rec != null && rec.ReceiptStatusValue == FinanceConstants.Receipt.Status.Completed)

                                    select new RemittanceCreditMemo
                                    {
                                        RemittanceId = Remi.Id,
                                        CurrencyId = Remi.RemittanceCurrencyId,
                                        CurrencyValue = Remi.RemittanceCurrencyValue,
                                        CurrencyDescription = Remi.RemittanceCurrency.Description ?? string.Empty,
                                        RemittanceAmount = Remi.RemittanceAmount,
                                        RemittanceDate = rec.ReceiptDate.HasValue ? rec.ReceiptDate.Value : DateOnly.FromDateTime(DateTime.UtcNow),
                                        RemittanceNo = Remi.Id,
                                        RemittanceRefNo = Remi.RemittanceRefNo,
                                    }).ToListAsync();

            return Remittance;
        }

        public virtual async Task<string> GetUserNameByLoginId(string currentUser)
        {
            var user = await _context.Set<User>().FirstOrDefaultAsync(x => x.UserLoginId == currentUser);

            if (user == null) return string.Empty;

            return ConversionWrapper.GetFullName(user);
        }


        public virtual async Task<CreditMemo> InsertCreditMemo(CreditMemo creditMemo)
        {
            await AddAsync(creditMemo);
            return creditMemo;
        }
        public virtual async Task<CreditMemo> UpdateCreditMemo(CreditMemoHeaderInformationDto creditMemo)
        {
            var exsistingCreditMemo = await GetByIdAsync(creditMemo.Id, true);
            if (exsistingCreditMemo != null)
            {
                _mapper.Map(creditMemo, exsistingCreditMemo);
            }
            return exsistingCreditMemo;
        }
    }
}
