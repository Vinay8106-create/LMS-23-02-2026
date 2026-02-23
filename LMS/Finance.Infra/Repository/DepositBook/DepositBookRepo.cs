using AutoMapper;
using Finance.Application;
using Finance.Domain;
using Finance.Interfaces;
using Galaxy.Domain.Exceptions;
using Galaxy.Domain.Models;
using Galaxy.Infra;
using ITGAdmin.Constant.Constants;
using LMS.Constants;
using LMS.Dto;
using LMS.Persistence;
using LMS.Utility;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System.Collections.ObjectModel;
using System.Net;

namespace Finance.Infra
{
    public class DepositBookRepo : Repository<DepositBook>, IDepositBookRepo
    {
        private readonly LmsDbContext _context;
        private readonly IServiceProvider _serviceProvider;
        public DepositBookRepo(LmsDbContext context, IServiceProvider serviceProvider) : base(context)
        {
            _context = context;
            _serviceProvider = serviceProvider;
        }

        public async Task<DepositBook> InsertDepositBook(DepositBook depositBook)
        {
            //var cashCounter = await _context.CashCounter.Where(x => x.Id == depositBook.CashCounterId).FirstOrDefaultAsync();
            if (string.IsNullOrEmpty(depositBook.DepositBookNo))
                depositBook.DepositBookNo = await _serviceProvider.GetRequiredService<IRefNoWrapper>().GenerateRefNo(FinanceConstants.DepositBook.DepositBookReferenceNumber.Constant);
            //depositBook.CashCounter = cashCounter;
            await RecordStatusChange(depositBook);
            //depositBook.CashCounter.Id = 1;
            await AddAsync(depositBook);
            return depositBook;
        }

        public async Task<DepositBook> UpdateDepositBook(DepositBookDto depositBookDto)
        {
            var existingDepositBook = await dbSet.Where(x => x.Id == depositBookDto.Id).Include(x => x.depositBookStatusHistories).AsTracking().FirstOrDefaultAsync();

            string CurrentStatus = existingDepositBook.StatusValue;
            if (existingDepositBook == null)
                throw new BusinessException("Existing Deposit book Not found.Please Refresh and Try again Later", HttpStatusCode.BadRequest);

            _serviceProvider.GetRequiredService<IMapper>().Map(depositBookDto, existingDepositBook);

            if (CurrentStatus != depositBookDto.StatusValue)
                await RecordStatusChange(existingDepositBook);
            return existingDepositBook;
        }

        public virtual async Task RecordStatusChange(DepositBook depositBook)
        {
            depositBook.depositBookStatusHistories ??= new Collection<DepositBookStatusHistory>();
            depositBook.depositBookStatusHistories.Add(new DepositBookStatusHistory
            {
                ChangedDate = DateTime.UtcNow,
                StatusValue = depositBook.StatusValue,
                ChangedBy = _serviceProvider.GetRequiredService<BaseRequestProfile>().CurrentUser
            });
        }

        #region DepositBookStatusValidation
        public async Task DepositBookStatusValidation(DepositBook depositBook, string currentUser)
        {
            if (depositBook.StatusValue == FinanceConstants.DepositBook.DepositBookStatus.Created)
            {
                var lstDepositBook = dbSet.Where(x => new[] { FinanceConstants.DepositBook.DepositBookStatus.Created, FinanceConstants.DepositBook.DepositBookStatus.Open }.Contains(x.StatusValue) && x.Id != depositBook.Id && x.CashCounterId == depositBook.CashCounterId).ToList();
                if (lstDepositBook.Count > 0)
                {
                    var msg = _context.Set<Message>().Where(x => x.MessageNo == 1018).Select(x => x.MessageContent).FirstOrDefault();
                    throw new BusinessException(msg, HttpStatusCode.BadRequest);
                }

                var cashCounter = _context.CashCounters.Where(x => x.Id == depositBook.CashCounterId).FirstOrDefault();
                if (cashCounter == null)
                {
                    var msg = _context.Set<Message>().Where(x => x.MessageNo == 1019).Select(x => x.MessageContent).FirstOrDefault();
                    throw new BusinessException(msg, HttpStatusCode.BadRequest);
                }

                var unreconciledBooks = _context.DepositBooks.Where(bk => bk.CreatedBy == currentUser && bk.CashCounter.BranchValue == cashCounter.BranchValue && bk.StatusValue != FinanceConstants.DepositBook.DepositBookStatus.FullyReconciled && bk.StatusValue != FinanceConstants.DepositBook.DepositBookStatus.PartlyReconciled && bk.Id != depositBook.Id && bk.CashCounterId == depositBook.CashCounterId).ToList();
                if (unreconciledBooks.Any())
                {
                    var msg = _context.Set<Message>().Where(x => x.MessageNo == 1020).Select(x => x.MessageContent).FirstOrDefault();
                    throw new BusinessException(msg, HttpStatusCode.BadRequest);
                }

                var existingDepositBook = _context.DepositBooks.Where(x => new[] { FinanceConstants.DepositBook.DepositBookStatus.Created }.Contains(x.StatusValue) && x.CreatedBy != currentUser && x.Id != depositBook.Id && x.CashCounterId == depositBook.CashCounterId).FirstOrDefault();
                if (existingDepositBook != null)
                {
                    var cc = _context.CashCounters.Where(x => x.Id == existingDepositBook.CashCounterId).FirstOrDefault();
                    var msg = _context.Set<Message>().Where(x => x.MessageNo == 1021).Select(x => x.MessageContent).FirstOrDefault();
                    throw new BusinessException(string.Format(msg, cc.CashCounterRefNo, cc.Branch.Description));
                }

                existingDepositBook = _context.DepositBooks.Where(x => new[] { FinanceConstants.DepositBook.DepositBookStatus.Open }.Contains(x.StatusValue) && x.CreatedBy != currentUser && x.Id != depositBook.Id && x.CashCounterId == depositBook.CashCounterId).FirstOrDefault();
                if (existingDepositBook != null)
                {
                    var cc = _context.CashCounters.Where(x => x.Id == existingDepositBook.CashCounterId).FirstOrDefault();
                    var msg = _context.Set<Message>().Where(x => x.MessageNo == 1022).Select(x => x.MessageContent).FirstOrDefault();
                    throw new BusinessException(string.Format(msg, cc.CashCounterRefNo, cc.Branch.Description));
                }
                try
                {
                    var cashier = await (from cashCounterAssignedCashier in _context.cashCounterAssignedCashiers
                                         join user in _context.Set<User>().AsNoTracking()
                                         on cashCounterAssignedCashier.AssignedTo equals user.UserLoginId into userJoin
                                         from user in userJoin.DefaultIfEmpty()
                                         join Counter in _context.CashCounters.AsNoTracking()
                                         on cashCounterAssignedCashier.CashCounterId equals Counter.Id into cashCounterJoin
                                         from Counter in cashCounterJoin.DefaultIfEmpty()
                                         where cashCounterAssignedCashier.AssignedTo == currentUser && cashCounterAssignedCashier.CashCounterId == depositBook.CashCounterId && user.StatusValue == CommonConstants.Status.Active
                                         select cashCounterAssignedCashier).FirstOrDefaultAsync();

                    if (cashier == null)
                    {
                        var msg = _context.Set<Message>().Where(x => x.MessageNo == 3573).Select(x => x.MessageContent).FirstOrDefault();
                        throw new BusinessException(msg, HttpStatusCode.BadRequest);
                    }

                    else
                    {
                        if (cashier.StatusValue == CommonConstants.Status.Active && cashier.EndDate != null && cashier.EndDate.Value.Date < DateTime.Now.Date)
                        {
                            var msg = _context.Set<Message>().Where(x => x.MessageNo == 3574).Select(x => x.MessageContent).FirstOrDefault();
                            throw new BusinessException(msg, HttpStatusCode.BadRequest);
                        }
                    }

                    cashCounter = _context.CashCounters.Where(x => x.Id == depositBook.CashCounterId && x.StatusValue == FinanceConstants.CashCounters.Status.Approved).FirstOrDefault();
                    if (cashCounter == null)
                    {
                        var msg = _context.Set<Message>().Where(x => x.MessageNo == 3575).Select(x => x.MessageContent).FirstOrDefault();
                        throw new BusinessException(msg, HttpStatusCode.BadRequest);
                    }
                }
                catch (Exception EX)
                {
                    throw EX;
                }
            }
            else if (depositBook.StatusValue == FinanceConstants.DepositBook.DepositBookStatus.Closed)
            {
                var receiptDetail = await (from book in _context.DepositBooks
                                           join receipt in _context.Receipts.AsNoTracking()
                                           on book.Id equals receipt.CashCounterDepositBookId into receiptJoin
                                           from receipt in receiptJoin.DefaultIfEmpty()
                                           where book.Id == depositBook.Id && (receipt.ReceiptStatusValue != FinanceConstants.Receipt.Status.Cancelled && receipt.ReceiptStatusValue != FinanceConstants.Receipt.Status.Completed && receipt.ReceiptStatusValue != FinanceConstants.Receipt.Status.Reversed)
                                           select receipt).ToListAsync();
                if (receiptDetail != null && receiptDetail.Count > 0)
                {
                    var msg = _context.Set<Message>().Where(x => x.MessageNo == 3576).Select(x => x.MessageContent).FirstOrDefault();
                    throw new BusinessException(msg, HttpStatusCode.BadRequest);
                }
            }

        }
        #endregion

        #region GetLoggedInUserInformation
        public async Task<User> GetLoggedInUserInformation(string LoggedInUser)
        {
            return await _context.Set<User>().Where(x => x.UserLoginId == LoggedInUser).FirstOrDefaultAsync() ?? new User();
        }
        #endregion


        #region GetDepositBookByDepositBookId
        public async virtual Task<DepositBook?> GetDepositBookByDepositBookId(long depositBookId, bool isTracking = false, CancellationToken token = default)
        {
            IQueryable<DepositBook> query = dbSet.Where(x => x.Id == (long)depositBookId);

            if (!isTracking)
            {
                query = query.AsNoTracking();
            }

            return await query.FirstOrDefaultAsync(token);
        }

        public virtual async Task<cashCounterDepositBookDto?> GetAllDepositBookByCashierId(long cashierId, long CashCounterId)
        {
            var depositBooks = await (from depositBook in _context.DepositBooks.Include(x => x.Status).AsNoTracking()
                                      where depositBook.CashCounterAssignedCashierId == cashierId && depositBook.CashCounterId == CashCounterId
                                      join receipt in _context.Receipts.AsNoTracking()
                                      on depositBook.Id equals receipt.CashCounterDepositBookId into receiptGroup
                                      select new CashCounterDepositBookDto
                                      {
                                          Id = depositBook.Id,
                                          CashCounterId = depositBook.CashCounterId,
                                          DepositBookNo = depositBook.DepositBookNo,
                                          EffectiveDate = depositBook.EffectiveDate,
                                          TotalTransactionAmount = receiptGroup.Sum(r => (decimal?)r.TotalReceiptAmount) ?? 0,
                                          TotalReceiptCount = receiptGroup.Count(),
                                          StatusValue = depositBook.StatusValue,
                                          Status = depositBook.Status.Description
                                      }).ToListAsync();


            if (depositBooks.Any()) return new cashCounterDepositBookDto { Items = depositBooks };

            return new cashCounterDepositBookDto();
        }

        public async Task<CashCounterDepositBookSectionDto> GetDepositBooksByCashCounterId(long cashCounterId)
        {
            var depositBooks = await (from depositBook in _context.DepositBooks
                                      where depositBook.CashCounterId == cashCounterId

                                      select new CashCounterDepositBook
                                      {
                                          Id = depositBook.Id,
                                          CashCounterId = cashCounterId,
                                          DepositBookNo = depositBook.DepositBookNo,
                                          EffectiveDate = depositBook.EffectiveDate,
                                          TotalTransactionAmount = 0,
                                          StatusValue = depositBook.StatusValue,
                                          Status = depositBook.Status.Description
                                      }).ToListAsync();

            return new CashCounterDepositBookSectionDto { Items = depositBooks };
        }
        #endregion
    }
}
