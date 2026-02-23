using Galaxy.Application;
using LMS.Dto;
using LoanMasterModule.Domain;
using System.Threading.Tasks;

namespace LoanMasterModule.Application
{
    public interface ILoanApplicationNotesRepo : IRepository<LoanApplicationNotes>
    {
        Task<ApplicationNotesDetailSectionDto> GetAllLoanApplicationNotesById(long loanApplicationId);
    }
}
