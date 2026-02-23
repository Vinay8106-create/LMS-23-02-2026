using Finance.Domain;
using Finance.Interfaces;
using Galaxy.Domain.Models;
using Galaxy.Infra;
using LMS.Dto;
using LMS.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Finance.Infra
{
    public class CashCounterEmailHistoryRepo : Repository<CashCounterEmailHistory>, ICashCounterEmailHistoryRepo
    {
        private readonly LmsDbContext _context;
        public CashCounterEmailHistoryRepo(LmsDbContext context) : base(context)
        {
            _context = context;
        }

        public virtual async Task<EmailHistorySectionDto> GetAllCashCounterEmailHistoryById(long cashCounterId)
        {
            var rawResult = await (from EmailHistories in _context.cashCounterEmailHistories.AsNoTracking()
                                   join CommunicationTracking in _context.Set<CommunicationTracking>()
                                   on EmailHistories.CommunicationTrackingId equals CommunicationTracking.Id into CommunicationTrackingJoin
                                   from CommunicationTracking in CommunicationTrackingJoin.DefaultIfEmpty()
                                   join Status in _context.ConfigValues
                                       on new { CommunicationTracking.SentStatusId, CommunicationTracking.SentStatusValue }
                                       equals new { SentStatusId = Status.ConfigId, SentStatusValue = Status.ConfigConstant } into StatusJoin
                                   from Status in StatusJoin.DefaultIfEmpty()
                                   where EmailHistories.CashCounterId == cashCounterId
                                   orderby EmailHistories.Id descending
                                   select new {
                                       EmailHistoryId = EmailHistories.Id,
                                       ForeignKey = EmailHistories.CashCounterId,
                                       Status = CommunicationTracking.SentStatusValue,
                                       SentBy = EmailHistories.SentBy,
                                       StatusDescription = Status.Description,
                                       Sender = CommunicationTracking.FromEmailId,
                                       recipient = CommunicationTracking.ToEmailId,
                                       EmailHistories.SentDate,
                                       CommunicationTracking.Id,

                                   }).ToListAsync();

            var res = rawResult.Select(x => new EmailHistory
            {
                Id = x.EmailHistoryId,
                ForeignKey = x.ForeignKey,
                StatusCode = x.Status,
                SentBy = x.SentBy,
                StatusDescription = x.StatusDescription ?? "_",
                SenderEmail = x.Sender,
                RecipientEmail = x.recipient,
                SentDate = x.SentDate,
                CommunicationTrackingId = x.Id
            }).ToList();

            return new EmailHistorySectionDto { Items = res };
        }
    }
}
