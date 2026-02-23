using Finance.Domain;
using Galaxy.Application.Repo;
using LMS.Dto;

namespace Finance.Interfaces
{
    public interface IDepositBookReceiptSearchRepo : ISearchRepo<Receipt, DepositBookReceiptSearchDto, DepositBookReceiptSearchResultDto, DepositBookReceiptSearchCombined>
    {
    }
}
