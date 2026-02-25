using Finance.Domain;
using Galaxy.Application;
using LMS.Dto;

namespace Finance.Interfaces
{
    public interface IRefundRequestDetailRepo : IRepository<RefundRequestDetail>
    {
        Task<RefundRequestDetail> UpdateRefundRequestDetail(RefundRequestDetailDto refundRequestDetailDto);
        Task<decimal> GetCrediMemoAvailableAmount(long creditMemoId);
    }
}
