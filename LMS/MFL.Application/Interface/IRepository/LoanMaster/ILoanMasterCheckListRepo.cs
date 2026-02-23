using Galaxy.Application;
using LMS.Dto;
using LoanMasterModule.Domain;
using System.Threading.Tasks;

namespace LoanMasterModule.Application
{ 
    public interface ILoanMasterCheckListRepo : IRepository<LoanMasterCheckList>
    {
        Task<LoanMasterCheckList> GetLoanMasterCheckListById(long loanMasterId, bool isTracking = false);
        Task<LoanMasterCheckListSectionDto> GetAllLoanMasterCheckListById(long loanMasterId);
    }
}
