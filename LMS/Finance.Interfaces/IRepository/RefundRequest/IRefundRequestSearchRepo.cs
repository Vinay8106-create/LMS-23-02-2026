using Finance.Domain;
using Galaxy.Application.Repo;
using LMS.Dto;

namespace Finance.Interfaces
{
    public interface IRefundRequestSearchRepo : ISearchRepo<RefundRequest, RefundRequestSearchDto, RefundRequestSearchResultDto, RefundRequestSearchCombined>
    {

    }
}
