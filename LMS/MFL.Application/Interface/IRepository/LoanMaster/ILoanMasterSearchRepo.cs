using Galaxy.Application.Repo;
using LMS.Dto;
using LoanMasterModule.Domain;

namespace LoanMasterModule.Application
{
    public interface ILoanMasterSearchRepo : ISearchRepo<LoanMaster, LoanMasterSearch, LoanMasterSearchResults, LoanMasterSearchCombined>
    {

    }
}