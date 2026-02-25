using Finance.Domain;
using Galaxy.Dto;
using LMS.Dto;

namespace Finance.Interfaces
{
    public interface ICreditMemoCommandService
    {
        Task<SearchResult<CreditMemoSearchResultsDto>> SearchCreditMemosAsync(CreditMemoSearchDto creditMemoSearch);
        Task<CreditMemoHeaderInformationDto> CreateCreditMemo();
        Task<CreditMemoHeaderInformationDto> SaveCreditMemo(CreditMemoHeaderInformationDto creditMemoHeaderInformationDto);
        Task<CreditMemoHeaderInformationDto> GetCreditMemoById(long creditMemoId);
        Task DeleteCreditMemoById(long CreditMemoId);
        Task<decimal> CalculateCustomerAvailableAmount(CreditMemo creditMemo);
        Task<NoteDetails> SaveCreditMemoNotes(NoteDetails noteDetails);
    }
}
