using Finance.Domain;
using Galaxy.Application;
using LMS.Dto;

namespace Finance.Interfaces
{
    public interface ICashCounterNotesRepo : IRepository<CashCounterNotes>
    {
        Task<NotesDetailSectionDto> GetAllCashCounterNotesById(long memberNomineeId);

    }
}
