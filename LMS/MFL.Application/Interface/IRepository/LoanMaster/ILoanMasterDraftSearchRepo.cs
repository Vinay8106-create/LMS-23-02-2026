using Galaxy.Application.Repo;
using LMS.Dto;
using LoanMasterModule.Domain;

namespace LoanMasterModule.Application
{
    public interface ILoanMasterDraftSearchRepo : ISearchRepo<LoanMasterDraft, LoanMasterDraftSearch, LoanMasterDraftSearchResults, LoanMasterDraftSearchCombined>
    {

    }
}
