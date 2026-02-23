
using Finance.Domain;
using Galaxy.Application.Repo;
using LMS.Dto;

namespace Finance.Interfaces
{
    public interface ICreditMemoSearchRepo : ISearchRepo<CreditMemo, CreditMemoSearchDto, CreditMemoSearchResultsDto, CashCounterSearchCombined>
    {


    }
}
