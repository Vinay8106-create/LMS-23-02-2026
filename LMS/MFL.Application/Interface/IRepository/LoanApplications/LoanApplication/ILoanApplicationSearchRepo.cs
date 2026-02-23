using Galaxy.Application.Repo;
using LMS.Dto;
using LoanMasterModule.Domain;

namespace LoanMasterModule.Application
{
    public interface ILoanApplicationSearchRepo : ISearchRepo<LoanApplication, LoanApplicationSearch, LoanApplicationSearchResults, LoanApplicationSearchCombined>
    {

    }
}