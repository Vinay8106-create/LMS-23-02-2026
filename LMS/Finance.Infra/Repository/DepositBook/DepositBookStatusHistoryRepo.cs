using Finance.Domain;
using Finance.Interfaces;
using Galaxy.Domain.Models;
using Galaxy.Infra;
using LMS.Dto;
using LMS.Persistence;
using LMS.Utility;
using Microsoft.EntityFrameworkCore;
using StatusHistorySection = LMS.Dto.StatusHistorySection;

namespace Finance.Infra
{
    public class DepositBookStatusHistoryRepo : Repository<DepositBookStatusHistory>, IDepositBookStatusHistoryRepo
    {
        private readonly LmsDbContext _context;
        public DepositBookStatusHistoryRepo(LmsDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<StatusHistorySection> GetAllDepositBookStatusHistoryByDepositBookId(long depositBookId)
        {
            var result = await (from StatusHistory in _context.DepositBookStatusHistories
                                join Status in _context.ConfigValues on new { Id = StatusHistory.StatusId, Val = StatusHistory.StatusValue } equals new { Id = Status.ConfigId, Val = Status.ConfigConstant } into StatusJoin
                                from Status in StatusJoin.DefaultIfEmpty()
                                join ChangedBy in _context.Set<User>() on StatusHistory.ChangedBy equals ChangedBy.UserLoginId
                                into ChangedByJoin
                                from AssignedBy in ChangedByJoin.DefaultIfEmpty()
                                where StatusHistory.DepositBookId == depositBookId
                                orderby StatusHistory.Id descending
                                select new StatusHistoryDetails
                                {
                                    Id = StatusHistory.Id,
                                    ForeignKey = StatusHistory.DepositBookId,
                                    StatusCode = StatusHistory.StatusValue,
                                    StatusDescription = Status.Description ?? "_",
                                    ChangedBy = AssignedBy != null ? ConversionWrapper.GetFullName(AssignedBy) : "_",
                                    ChangeDate = StatusHistory.ChangedDate
                                }
                            ).ToListAsync();

            return new StatusHistorySection { Items = result };

        }


    }
}
