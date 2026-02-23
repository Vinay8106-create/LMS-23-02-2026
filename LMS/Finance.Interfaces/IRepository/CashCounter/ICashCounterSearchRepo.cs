
using Galaxy.Dto;
using LMS.Dto;

namespace Finance.Interfaces
{
    public interface ICashCounterSearchRepo
    {
        Task<SearchResult<CashCounterSearchResults>> SearchAsync(CashCounterSearch request);
    }
}
