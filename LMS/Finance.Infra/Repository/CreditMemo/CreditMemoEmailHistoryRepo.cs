using Finance.Domain;
using Finance.Interfaces;
using Galaxy.Infra;
using LMS.Dto;
using LMS.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Finance.Infra
{
    public class CreditMemoEmailHistoryRepo : Repository<CreditMemoEmailHistory>, ICreditMemoEmailHistoryRepo
    {
        public readonly LmsDbContext _context;
        public CreditMemoEmailHistoryRepo(LmsDbContext context) : base(context)
        {
            _context = context;
        }

        public virtual async Task<EmailHistorySection> GetAllCreditMemoEmailHistoryById(long creditMemoId)
        {
            var response = await (from Email in _context.CreditMemoEmailHistories.AsNoTracking()

                                  join Communi in _context.CommunicationTrackings
                                   on Email.CommunicationTrackingId equals Communi.Id
                                    into CommuniJoin
                                  from Communi in CommuniJoin.DefaultIfEmpty()

                                  join status in _context.ConfigValues
                                   on new { Communi.SentStatusId, Communi.SentStatusValue }
                                     equals new { SentStatusId = status.ConfigId, SentStatusValue = status.ConfigConstant }
                                       into statusJoin
                                  from status in statusJoin.DefaultIfEmpty()

                                  where Email.CreditMemoId == creditMemoId
                                  orderby Email.Id descending
                                  select new EmailHistoryDetails
                                  {
                                      Id = Email.Id,
                                      CommunicationTrackingId = Email.CommunicationTrackingId.Value,
                                      ForeignKey = Email.CreditMemoId,
                                      SentDate = Email.SentDate,
                                      StatusCode = Communi.SentStatusValue,
                                      StatusDescription = status.Description,
                                      SenderEmail = Communi.FromEmailId,
                                      RecipientEmail = Communi.ToEmailId
                                  }).ToListAsync();

            EmailHistorySection EmailHistorySection = new EmailHistorySection();
            EmailHistorySection.Items = new List<EmailHistoryDetails>();
            EmailHistorySection.Items = response;

            return EmailHistorySection;
        }
    }
}
