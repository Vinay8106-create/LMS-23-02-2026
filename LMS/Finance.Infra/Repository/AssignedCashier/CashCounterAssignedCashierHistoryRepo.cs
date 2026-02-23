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
    public class CashCounterAssignedCashierHistoryRepo : Repository<CashCounterAssignedCashierHistory>, ICashCounterAssignedCashierHistoryRepo
    {
        private readonly LmsDbContext _context;
        public CashCounterAssignedCashierHistoryRepo(LmsDbContext context) : base(context)
        {
            _context = context;
        }

        public virtual async Task<CashCounterCashierHistorySectionDto> GetCashierHistoryByCashierId(long cashierId)
        {
            var result = await (from cashCounterAssignedCashierHistory in _context.cashCounterAssignedCashierHistories
                                join user in _context.Set<User>().AsNoTracking()
                                on cashCounterAssignedCashierHistory.AssignedTo equals user.UserLoginId into userJoin
                                from user in userJoin.DefaultIfEmpty()
                                join Cahngeduser in _context.Set<User>().AsNoTracking()
                                on cashCounterAssignedCashierHistory.ChangedBy equals Cahngeduser.UserLoginId into CahngeduserJoin
                                from Cahngeduser in CahngeduserJoin.DefaultIfEmpty()
                                join status in _context.ConfigValues.AsNoTracking()
                                on new { cashCounterAssignedCashierHistory.StatusId, cashCounterAssignedCashierHistory.StatusValue }
                                equals new { StatusId = status.ConfigId, StatusValue = status.ConfigConstant }
                                into statusJoin
                                from Status in statusJoin.DefaultIfEmpty()
                                where cashCounterAssignedCashierHistory.CashCounterAssignedCashierId == cashierId
                                select new CashCounterAssignedCashierHistoryDto
                                {
                                    Id = cashCounterAssignedCashierHistory.Id,
                                    CashCounterAssignedCashierId = cashCounterAssignedCashierHistory.CashCounterAssignedCashierId,
                                    StatusValue = cashCounterAssignedCashierHistory.StatusValue,
                                    Status = Status.Description,
                                    Notes = cashCounterAssignedCashierHistory.Notes,
                                    StartDate = cashCounterAssignedCashierHistory.StartDate,
                                    EndDate = cashCounterAssignedCashierHistory.EndDate,
                                    AssignedTo = cashCounterAssignedCashierHistory.AssignedTo,
                                    AssignedToFullName = string.Concat(user.FirstName ?? "", " ", user.MiddleName ?? "", " ", user.LastName ?? ""),
                                    ChangedDate = cashCounterAssignedCashierHistory.ChangedDate,
                                    ChangedBy = string.Concat(Cahngeduser.FirstName ?? "", " ", Cahngeduser.MiddleName ?? "", " ", Cahngeduser.LastName ?? ""),
                                }).OrderByDescending(x => x.Id).ToListAsync();

            return new CashCounterCashierHistorySectionDto { Items = result };
        }

        public async Task<CashCounterAssignedCashiers> GetCashCounterAssignedCashierByCashCounterId(long cashCounterId)
        {
            var assignedCashiers = await (from assCashier in _context.cashCounterAssignedCashiers
                                          join CashierName in _context.Set<User>() on assCashier.AssignedTo equals CashierName.UserLoginId into CashierNameJoin
                                          from CashierName in CashierNameJoin.DefaultIfEmpty()
                                          where assCashier.CashCounterId == cashCounterId

                                          select new AssignedCashiresDto
                                          {
                                              Id = assCashier.Id,
                                              CashCounterId = cashCounterId,
                                              CashierName = ConstantWrapper.GetFullName(CashierName),
                                              StartDate = assCashier.StartDate,
                                              EndDate = assCashier.EndDate,
                                              StatusValue = assCashier.StatusValue,
                                              StatusDescription = assCashier.Status.Description,
                                          }).ToListAsync();

            return new CashCounterAssignedCashiers { Items = assignedCashiers };
        }
    }
}
