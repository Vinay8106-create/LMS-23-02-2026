using Finance.Domain;
using Finance.Interfaces;
using Galaxy.Domain.Exceptions;
using Galaxy.Domain.Models;
using Galaxy.Infra;
using LMS.Dto;
using LMS.Persistence;
using LMS.Utility;
using Microsoft.EntityFrameworkCore;

namespace Finance.Infra
{
    public class CashCounterNotesRepo : Repository<CashCounterNotes>, ICashCounterNotesRepo
    {
        private readonly LmsDbContext _context;
        public CashCounterNotesRepo(LmsDbContext context) : base(context)
        {
            _context = context;
        }
        public async Task<NotesDetailSectionDto> GetAllCashCounterNotesById(long cashCounterId)
        {
            var items = await (from notes in _context.CashCounterNotes
                               join user in _context.Set<User>()
                               on notes.EnteredBy equals user.UserLoginId
                               into userJoin
                               from user in userJoin.DefaultIfEmpty()
                               join configValue in _context.ConfigValues
                               on new {
                                   ConfigId = notes.StatusId,
                                   ConfigConstant = notes.StatusValue
                               }
                               equals new {
                                   ConfigId = configValue.ConfigId,
                                   ConfigConstant = configValue.ConfigConstant
                               }
                               into matchingConfigValues
                               from configValue in matchingConfigValues.DefaultIfEmpty()
                               where notes.CashCounterId == cashCounterId
                               orderby notes.Id descending
                               select new NotesDetail
                               {
                                   Id = notes.Id,
                                   ForeignKey = notes.CashCounterId,
                                   Notes = notes.Notes,
                                   EnteredBy = notes.EnteredBy,
                                   EnteredByFullName = ConstantWrapper.GetFullName(user),
                                   EnteredDate = notes.EnteredDate,
                                   StatusId = notes.StatusId,
                                   StatusValue = notes.StatusValue,
                                   Status = configValue.Description
                               })
                               .ToListAsync();

            if (items.Count == 0)
                throw new BusinessException("Invalid Loan Application Id");
            return new NotesDetailSectionDto
            {
                Items = items
            };
        }
    }
}
