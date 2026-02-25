using Galaxy.Dto;
using LMS.Dto;

namespace Finance.Interfaces
{
    public interface IRefundRequestSearchService
    {
        Task<DDLData> GetRefundRequestSearchInitialData();
        Task<RefundRequestSearchDto> GetRefundRequestSearch();
        Task<SearchResult<RefundRequestSearchResultDto>> SearchRefundRequest(RefundRequestSearchDto refundRequestSearchDto);
        Task<ByteResponse> GenarateRefundRequestSearchResultsAsExcel(RefundRequestSearchDto refundRequestSearch);
    }
}
