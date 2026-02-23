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
    public class CreditMemoAssignedOfficerHistoryRepo : Repository<CreditMemoAssignedOfficerHistory>, ICreditMemoAssignedOfficerHistoryRepo
    {
        public readonly LmsDbContext _context;
        public CreditMemoAssignedOfficerHistoryRepo(LmsDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<AssignedOfficerSection> GetAllCreditMemoAssignedOfficerHistoryById(long creditMemoId)
        {
            var response = await (from Assign in _context.CreditMemoAssignedOfficerHistories.AsNoTracking()

                                  join status in _context.ConfigValues
                                   on new { Assign.CreditMemoStatusId, Assign.CreditMemoStatusValue }
                                     equals new { CreditMemoStatusId = status.ConfigId, CreditMemoStatusValue = status.ConfigConstant }
                                       into statusJoin
                                  from status in statusJoin.DefaultIfEmpty()


                                  join AssignedByuser in _context.Set<User>()
                                    on Assign.AssignedBy equals AssignedByuser.UserLoginId
                                    into AssignedByJoin
                                  from AssignedByuser in AssignedByJoin.DefaultIfEmpty()

                                  join AssignedTouser in _context.Set<User>()
                                    on Assign.AssignedTo equals AssignedTouser.UserLoginId
                                    into AssignedToJoin
                                  from AssignedTouser in AssignedToJoin.DefaultIfEmpty()

                                  where Assign.CreditMemoId == creditMemoId
                                  orderby Assign.Id descending
                                  select new AssignedOfficerDetails
                                  {
                                      Id = Assign.Id,
                                      ForeignKey = Assign.CreditMemoId,
                                      StatusCode = Assign.CreditMemoStatusValue,
                                      StatusDescription = status.Description,
                                      AssignedBy = ConversionWrapper.GetFullName(AssignedByuser),
                                      AssignedTo = ConversionWrapper.GetFullName(AssignedTouser),
                                      AssignmentDate = Assign.AssignedDate

                                  }).ToListAsync();

            AssignedOfficerSection AssignedOfficerSection = new AssignedOfficerSection();
            AssignedOfficerSection.Items = new List<AssignedOfficerDetails>();
            AssignedOfficerSection.Items = response;

            return AssignedOfficerSection;
        }
    }

}
