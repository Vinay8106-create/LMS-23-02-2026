
using Finance.Domain;
using Galaxy.Application.Repo;
using LMS.Dto;

namespace Finance.Interfaces
{
    public interface IDepositBookSearchRepo : ISearchRepo<DepositBook, DepositBookSearchDto, DepositBookSearchResultDto, DepositBookSearchCombined>
    {
    }
}
