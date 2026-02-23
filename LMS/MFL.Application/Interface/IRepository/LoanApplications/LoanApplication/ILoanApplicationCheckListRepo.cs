using Galaxy.Application;
using LMS.Dto;
using LoanMasterModule.Domain;
using System.Threading.Tasks;

namespace LoanMasterModule.Application
{
    public interface ILoanApplicationCheckListRepo : IRepository<LoanApplicationCheckList>
    {
        Task<LoanApplicationCheckListSectionDto> GetAllLoanApplicationCheckListByIdAsync(long LoanApplicationId);
        Task<LoanApplicationCheckList> GetLoanApplicationCheckListByIdAsync(long loanApplicationCheckListId, bool isTracking);
    }
}
