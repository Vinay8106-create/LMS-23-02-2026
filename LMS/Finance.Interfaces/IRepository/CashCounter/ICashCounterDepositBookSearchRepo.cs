
using Galaxy.Dto;
using LMS.Dto;

namespace Finance.Interfaces
{
    public interface ICashCounterDepositBookSearchRepo
    {
        Task<SearchResult<CashCounterDepositBookSearchResults>> SearchAsync(CashCounterDepositBookSearch request);

    }
}
