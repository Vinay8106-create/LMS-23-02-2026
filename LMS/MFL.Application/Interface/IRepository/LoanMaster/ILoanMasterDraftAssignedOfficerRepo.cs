using Galaxy.Application;
using LMS.Dto;
using LoanMasterModule.Domain;
using System.Threading.Tasks;

namespace LoanMasterModule.Application
{
    public interface ILoanMasterDraftAssignedOfficerRepo : IRepository<LoanMasterDraftAssignedOfficer>
    {
        Task<AssignedOfficerSectionDto> GetAllLoanMasterDraftAssignedOfficerById(long loanMasterDraftId);
    }
}
