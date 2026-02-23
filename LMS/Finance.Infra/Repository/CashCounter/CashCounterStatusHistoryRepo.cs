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
    public class CashCounterStatusHistoryRepo : Repository<CashCounterStatusHistory>, ICashCounterStatusHistoryRepo
    {
        private readonly LmsDbContext _context;
        public CashCounterStatusHistoryRepo(LmsDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<StatusHistorySectionDto> GetAllCashCounterStatusHistoryById(long cashCounterId)
        {
            var items = await (from statusHistory in _context.cashCounterStatusHistories
                               join user in _context.Set<User>()
                               on statusHistory.ChangedBy equals user.UserLoginId
                               into userJoin
                               from user in userJoin.DefaultIfEmpty()
                               join status in _context.ConfigValues
                               on new {
                                   ConfigId = statusHistory.CashCounterStatusId,
                                   ConfigConstant = statusHistory.CashCounterStatusValue
                               }
                               equals new {
                                   ConfigId = status.ConfigId,
                                   ConfigConstant = status.ConfigConstant
                               }
                               into statusJoin
                               from status in statusJoin.DefaultIfEmpty()
                               where statusHistory.CashCounterId == cashCounterId
                               orderby statusHistory.Id descending
                               select new StatusHistory
                               {
                                   Id = statusHistory.Id,
                                   ForeignKey = statusHistory.CashCounterId,
                                   StatusId = statusHistory.CashCounterStatusId,
                                   StatusValue = statusHistory.CashCounterStatusValue,
                                   Status = status.Description,
                                   ChangedBy = statusHistory.ChangedBy,
                                   ChangedByFullName = ConstantWrapper.GetFullName(user),
                                   ChangedDate = statusHistory.ChangedDate,
                               })
                               .ToListAsync();

            if (items.Count == 0) throw new BusinessException("No records");

            return new StatusHistorySectionDto
            {
                Items = items
            };
        }

    }
}
