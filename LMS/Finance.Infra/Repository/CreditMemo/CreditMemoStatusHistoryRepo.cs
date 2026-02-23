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
    public class CreditMemoStatusHistoryRepo : Repository<CreditMemoStatusHistory>, ICreditMemoStatusHistoryRepo
    {
        private readonly LmsDbContext _context;
        public CreditMemoStatusHistoryRepo(LmsDbContext context) : base(context)
        {
            _context = context;
        }

        public virtual async Task<StatusHistorySection> GetAllCreditMemoStatusHistoryById(long creditMemoId)
        {
            var response = await (from StatusHis in _context.CreditMemoStatusHistories.AsNoTracking()
                                  join status in _context.ConfigValues
                                   on new { StatusHis.CreditMemoStatusId, StatusHis.CreditMemoStatusValue }
                                     equals new { CreditMemoStatusId = status.ConfigId, CreditMemoStatusValue = status.ConfigConstant }
                                       into statusJoin
                                  from status in statusJoin.DefaultIfEmpty()
                                  join ChangedBy in _context.Set<User>()
                                   on StatusHis.ChangedBy equals ChangedBy.UserLoginId
                                   into ChangedByJoin
                                  from AssignedBy in ChangedByJoin.DefaultIfEmpty()

                                  where StatusHis.CreditMemoId == creditMemoId
                                  orderby StatusHis.Id descending
                                  select new StatusHistoryDetails
                                  {
                                      Id = StatusHis.Id,
                                      ForeignKey = StatusHis.CreditMemoId,
                                      StatusCode = StatusHis.CreditMemoStatusValue,
                                      StatusDescription = status.Description,
                                      ChangeDate = StatusHis.ChangedDate,
                                      ChangedBy = ConversionWrapper.GetFullName(AssignedBy),
                                  }).ToListAsync();

            StatusHistorySection StatusHistorySection = new StatusHistorySection();
            StatusHistorySection.Items = new List<StatusHistoryDetails>();
            StatusHistorySection.Items = response;

            return StatusHistorySection;
        }
    }
}
