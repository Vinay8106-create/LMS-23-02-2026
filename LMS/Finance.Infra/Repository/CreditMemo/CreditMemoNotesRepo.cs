using Finance.Domain;
using Finance.Interfaces;
using Galaxy.Domain.Models;
using Galaxy.Infra;
using LMS.Dto;
using LMS.Persistence;
using LMS.Utility;
using Microsoft.EntityFrameworkCore;

namespace Finance.Infra
{
    public class CreditMemoNotesRepo : Repository<CreditMemoNotes>, ICreditMemoNotesRepo
    {
        private readonly LmsDbContext _context;
        public CreditMemoNotesRepo(LmsDbContext context) : base(context)
        {
            _context = context;
        }

        public virtual async Task<NotesSection> GetAllCreditMemoNotesById(long creditMemoId)
        {

            var response = await (from Notes in _context.CreditMemoNotes.AsNoTracking()


                                  join status in _context.ConfigValues
                                   on new { Notes.CreditMemoStatusId, Notes.CreditMemoStatusValue }
                                     equals new { CreditMemoStatusId = status.ConfigId, CreditMemoStatusValue = status.ConfigConstant }
                                       into statusJoin
                                  from status in statusJoin.DefaultIfEmpty()

                                  join EnteredByuser in _context.Set<User>()
                                   on Notes.EnteredBy equals EnteredByuser.UserLoginId
                                   into ChangedByJoin
                                  from EnteredByuser in ChangedByJoin.DefaultIfEmpty()

                                  where Notes.CreditMemoId == creditMemoId
                                  orderby Notes.Id descending
                                  select new NoteDetails
                                  {
                                      Id = Notes.Id,
                                      ForeignKey = Notes.CreditMemoId,
                                      StatusCode = Notes.CreditMemoStatusValue,
                                      StatusDescription = status.Description,
                                      Content = Notes.Notes,
                                      EnteredBy = ConversionWrapper.GetFullName(EnteredByuser),
                                      EnteredByUserLoginId = Notes.EnteredBy,
                                      EntryDate = Notes.EnteredDate

                                  }).ToListAsync();


            NotesSection NotesSection = new NotesSection();
            NotesSection.Items = new List<NoteDetails>();
            NotesSection.Items = response;

            return NotesSection;

        }
    }
}


