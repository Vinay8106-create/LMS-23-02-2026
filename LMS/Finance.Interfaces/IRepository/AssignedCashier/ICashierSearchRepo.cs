using Finance.Domain;
using Galaxy.Application.Repo;
using LMS.Dto;

namespace Finance.Interfaces
{
    public interface ICashierSearchRepo : ISearchRepo<CashCounterAssignedCashier, CashierSearchDto, CashierSearchResultsDto, CashierSearchCombined>
    {
    }
}
