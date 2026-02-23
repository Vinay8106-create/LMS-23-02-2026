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
    public class CashCounterAssignedOfficerHistoryRepo : Repository<CashCounterAssignedOfficerHistory>, ICashCounterAssignedOfficerHistoryRepo
    {
        private readonly LmsDbContext _context;
        public CashCounterAssignedOfficerHistoryRepo(LmsDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<AssignedOfficerSectionDto> GetCashCounterAssignedOfficerHistoryByCashCounterId(long cashCounterId)
        {
            var items = await (from assignedOfficer in _context.cashCounterAssignedOfficerHistories
                               join AssignedBy in _context.Set<User>() on assignedOfficer.AssignedBy equals AssignedBy.UserLoginId into AssignedByJoin
                               from AssignedBy in AssignedByJoin.DefaultIfEmpty()
                               join AssignedTo in _context.Set<User>() on assignedOfficer.AssignedOfficer equals AssignedTo.UserLoginId into AssignedOffJoin
                               from AssignedTo in AssignedOffJoin.DefaultIfEmpty()
                               where assignedOfficer.CashCounterId == cashCounterId
                               orderby assignedOfficer.Id descending

                               select new AssignedOfficer
                               {
                                   Id = assignedOfficer.Id,
                                   ForeignKey = assignedOfficer.CashCounterId,
                                   AssignedToTheOfficer = assignedOfficer.AssignedOfficer,
                                   AssignedToFullName = ConstantWrapper.GetFullName(AssignedTo),
                                   AssignedByTheOfficer = assignedOfficer.AssignedBy,
                                   AssignedByFullName = ConstantWrapper.GetFullName(AssignedBy),
                                   StatusId = assignedOfficer.StatusId,
                                   StatusValue = assignedOfficer.StatusValue,
                                   Status = assignedOfficer.Status.Description,
                                   BranchId = assignedOfficer.BranchId,
                                   BranchValue = assignedOfficer.BranchValue,
                                   Branch = assignedOfficer.Branch.Description,
                                   AssignedDate = assignedOfficer.AssignedDate
                               })
                               .ToListAsync();

            return new AssignedOfficerSectionDto
            {
                Items = items
            };
        }
    }
}
