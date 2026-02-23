using Galaxy.Application;
using LMS.Dto;
using LoanMasterModule.Domain;
using System.Threading.Tasks;

namespace LoanMasterModule.Application
{
    public interface ILoanMasterDraftNotesRepo : IRepository<LoanMasterDraftNotes>
    {
        Task<NotesDetailSectionDto> GetAllLoanMasterDraftNotesById(long loanMasterDraftId);
    }
}
