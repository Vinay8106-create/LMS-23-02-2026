using Galaxy.Dto;
using LMS.Dto;

namespace Finance.Interfaces
{
    public interface IRefundRequestService
    {
        Task<DDLData> GetRefundRequestInitialData();
        Task<RefundRequestDto> CreateRefundRequest();
        //Task<RefundRequestDto> SaveRefundRequest(RefundRequestDto refundRequestDto);
    }
}
