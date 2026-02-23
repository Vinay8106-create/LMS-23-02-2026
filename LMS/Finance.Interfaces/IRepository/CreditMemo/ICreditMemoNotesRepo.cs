using Finance.Domain;
using Galaxy.Application;
using LMS.Dto;

namespace Finance.Interfaces
{
    public interface ICreditMemoNotesRepo : IRepository<CreditMemoNotes>
    {
        Task<NotesSection> GetAllCreditMemoNotesById(long creditMemoId);
    }
}
