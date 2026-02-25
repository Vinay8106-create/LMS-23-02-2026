using AutoMapper;
using Finance.Domain;
using Finance.Interfaces;
using Galaxy.Domain.Exceptions;
using Galaxy.Infra;
using LMS.Constants;
using LMS.Dto;
using LMS.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System.Net;

namespace Finance.Infra
{
    public class RefundRequestDetailRepo : Repository<RefundRequestDetail>, IRefundRequestDetailRepo
    {
        private readonly LmsDbContext _context;
        private readonly IServiceProvider _serviceProvider;

        public RefundRequestDetailRepo(LmsDbContext context, IServiceProvider serviceProvider) : base(context)
        {
            _context = context;
            _serviceProvider = serviceProvider;
        }

        public async Task<decimal> GetCrediMemoAvailableAmount(long creditMemoId)
        {
            var creditMemo = await _context.CreditMemos.Where(c => c.Id == creditMemoId).FirstOrDefaultAsync();

            if (creditMemo == null)
                throw new BusinessException("Credit Memo not found");

            var creditMemoRefNo = creditMemo.CreditMemoRefNo;

            // Calculate refund used amount
            var refundUsedAmount = await (from detail in _context.RefundRequestDetails.AsNoTracking()
                                          join request in _context.RefundRequests.AsNoTracking() on detail.RefundRequestId equals request.Id
                                          where detail.CreditMemoId == creditMemoId && request.RefundRequestStatusValue == FinanceConstants.RefundRequest.RefundRequestStatus.Approved
                                          select detail.RefundAmount).SumAsync();

            // Calculate receipt used amount
            var receiptUsedAmount = await (
                from detail in _context.ReceiptDetails.AsNoTracking()
                join receipt in _context.Receipts.AsNoTracking() on detail.ReceiptId equals receipt.Id
                where detail.TransactionNumber == creditMemoRefNo &&
                      detail.ReceiptModeValue == FinanceConstants.ReceiptDetail.ReceiptMode.CreditMemo &&
                      receipt.ReceiptStatusValue == FinanceConstants.Receipt.Status.Completed
                select detail.ReceiptAmount ?? 0
            ).SumAsync();


            var totalUsedAmount = refundUsedAmount + receiptUsedAmount;

            return Math.Abs(creditMemo.CreditMemoAmount - totalUsedAmount);
        }

        public async Task<RefundRequestDetail> UpdateRefundRequestDetail(RefundRequestDetailDto refundRequestDetailDto)
        {
            var existingRefundRequestDetail = await dbSet.Where(x => x.Id == refundRequestDetailDto.Id).FirstOrDefaultAsync();

            if (existingRefundRequestDetail == null)
                throw new BusinessException("Existing Receipt Detail Not found.Please Refresh and Try again Later", HttpStatusCode.BadRequest);

            _serviceProvider.GetRequiredService<IMapper>().Map(refundRequestDetailDto, existingRefundRequestDetail);

            return existingRefundRequestDetail;
        }
    }
}
