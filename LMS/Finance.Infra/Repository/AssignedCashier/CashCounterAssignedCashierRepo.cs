using AutoMapper;
using Finance.Domain;
using Finance.Interfaces;
using Galaxy.Domain.Exceptions;
using Galaxy.Domain.Models;
using Galaxy.Infra;
using ITGAdmin.Constant.Constants;
using LMS.Constants;
using LMS.Dto;
using LMS.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System.Collections.ObjectModel;
using System.Net;

namespace Finance.Infra
{
    public class CashCounterAssignedCashierRepo : Repository<CashCounterAssignedCashier>, ICashCounterAssignedCashierRepo
    {
        private readonly LmsDbContext _context;
        private readonly IServiceProvider _serviceProvider;
        public CashCounterAssignedCashierRepo(LmsDbContext context, IServiceProvider serviceProvider) : base(context)
        {
            _context = context;
            _serviceProvider = serviceProvider;
        }

        public async Task<CashCounterAssignedCashier> ValidateIfTheCashCounterIsApproved(CashCounterAssignedCashier cashCounterAssignedCashier, IFinanceUow _FinanceUow)
        {
            var cashCounter = await _context.CashCounters.Where(c => c.Id == cashCounterAssignedCashier.CashCounterId).Include(x => x.Status).FirstOrDefaultAsync();
            if (cashCounter != null && cashCounter.StatusValue != FinanceConstants.CashCounters.Status.Approved)
            {
                throw new BusinessException(await _FinanceUow.MessageRepo.GetMessageByNo(3657, cashCounter.Status?.Description), HttpStatusCode.BadRequest);

            }
            return cashCounterAssignedCashier;
        }

        public async Task<CashCounterAssignedCashier> ValidateIfSelectedAssignedUserIsAlreadyExists(CashCounterAssignedCashier cashCounterAssignedCashier, IFinanceUow _FinanceUow)
        {
            var assignedTo = cashCounterAssignedCashier.AssignedTo;
            var cashCounterId = cashCounterAssignedCashier.CashCounterId;
            var currentId = cashCounterAssignedCashier.Id;
            var startDate = cashCounterAssignedCashier.StartDate;

            var existsAssignedCashier = _context.cashCounterAssignedCashiers.Where(x => x.AssignedTo == assignedTo).FirstOrDefault();

            // Check for same counter, same user, but with end date before or on start date
            bool exists = await _context.cashCounterAssignedCashiers.AnyAsync(c => c.Id != currentId && c.CashCounterId == cashCounterId && c.AssignedTo == assignedTo && c.EndDate != null && c.EndDate >= startDate && c.StatusValue == CommonConstants.Status.Active);

            if (exists)
            {
                throw new BusinessException((await _FinanceUow.MessageRepo.GetMessageByNo(3658)), HttpStatusCode.BadRequest);
            }

            // Check for different counter, same user, but with end date before or on start date
            exists = await _context.cashCounterAssignedCashiers.AnyAsync(c => c.Id != currentId && c.CashCounterId != cashCounterId && c.AssignedTo == assignedTo && c.EndDate != null && c.EndDate >= startDate && c.StatusValue == CommonConstants.Status.Active);
            if (exists)
            {
                throw new BusinessException((await _FinanceUow.MessageRepo.GetMessageByNo(3658)), HttpStatusCode.BadRequest);
            }

            // Check for same counter, same user, but with end date before or on start date
            exists = await _context.cashCounterAssignedCashiers.AnyAsync(c => c.Id != currentId && c.CashCounterId == cashCounterId && c.AssignedTo == assignedTo && c.EndDate == null && c.StartDate <= startDate && c.StatusValue == CommonConstants.Status.Active);

            if (exists)
            {
                throw new BusinessException((await _FinanceUow.MessageRepo.GetMessageByNo(3658)), HttpStatusCode.BadRequest);
            }

            // Check for different counter, same user, but with end date before or on start date
            exists = await _context.cashCounterAssignedCashiers.AnyAsync(c => c.Id != currentId && c.CashCounterId != cashCounterId && c.AssignedTo == assignedTo && c.EndDate == null && c.StartDate <= startDate && c.StatusValue == CommonConstants.Status.Active);

            if (exists)
            {
                throw new BusinessException((await _FinanceUow.MessageRepo.GetMessageByNo(3658)), HttpStatusCode.BadRequest);
            }

            return cashCounterAssignedCashier;
        }

        public async Task<CashCounterAssignedCashier> UpdateCashier(CashCounterCashierDto request)
        {
            var cashCounterAssignedCashier = await _context.cashCounterAssignedCashiers.Where(c => c.Id == request.Id).FirstOrDefaultAsync();
            if (cashCounterAssignedCashier != null && cashCounterAssignedCashier.Id > 0 && (cashCounterAssignedCashier.StatusValue != request.StatusValue || cashCounterAssignedCashier.AssignedTo != request.AssignedTo || cashCounterAssignedCashier.StartDate != request.StartDate || cashCounterAssignedCashier.EndDate != request.EndDate))

            {
                InsertCashierHistory(cashCounterAssignedCashier);
            }
            return _serviceProvider.GetRequiredService<IMapper>().Map(request, cashCounterAssignedCashier);
        }

        private void InsertCashierHistory(CashCounterAssignedCashier cashCounterAssignedCashier)
        {
            cashCounterAssignedCashier.CashCounterAssignedCashierHistories ??= new Collection<CashCounterAssignedCashierHistory>();
            cashCounterAssignedCashier.CashCounterAssignedCashierHistories.Add(new CashCounterAssignedCashierHistory
            {
                ChangedDate = DateTime.UtcNow,
                ChangedBy = _serviceProvider.GetRequiredService<BaseRequestProfile>().CurrentUser,
                StartDate = cashCounterAssignedCashier.StartDate,
                EndDate = cashCounterAssignedCashier.EndDate,
                AssignedTo = cashCounterAssignedCashier.AssignedTo,
                Notes = cashCounterAssignedCashier.Notes,
                CashCounterAssignedCashierId = cashCounterAssignedCashier.Id,
                StatusValue = cashCounterAssignedCashier.StatusValue,
                StatusId = cashCounterAssignedCashier.StatusId,
            });
        }

        public async Task<CashCounterAssignedCashier> InsertCashier(CashCounterAssignedCashier cashCounterAssignedCashier)
        {
            await AddAsync(cashCounterAssignedCashier);
            //InsertCashierHistory(cashCounterAssignedCashier);
            return cashCounterAssignedCashier;
        }

        public async Task<CashCounterAssignedCashier> GetCashierByCashierId(long cashierId, bool isTracking = false, CancellationToken token = default)
        {
            IQueryable<CashCounterAssignedCashier> query = dbSet
                .Where(x => x.Id == (long)cashierId);

            if (!isTracking)
            {
                query = query.AsNoTracking();
            }

            return await query.FirstOrDefaultAsync(token);
        }

        public async Task<CashCounter> GetCashierHeaderInformationByCashCounterId(long cashCounterId, bool isTracking = false, CancellationToken token = default)
        {
            IQueryable<CashCounter> query = _context.CashCounters
                .Where(x => x.Id == (long)cashCounterId);

            if (!isTracking)
            {
                query = query.AsNoTracking();
            }

            return await query.FirstOrDefaultAsync(token);
        }

        public async Task<CashCounterCashiers> GetAllCashiersByCashCounterId(long cashCounterId)
        {
            var result = await (from CashCounterAssignedCashier in _context.cashCounterAssignedCashiers
                                join user in _context.Set<User>().AsNoTracking()
                                on CashCounterAssignedCashier.AssignedTo equals user.UserLoginId into userJoin
                                from user in userJoin.DefaultIfEmpty()
                                join status in _context.ConfigValues.AsNoTracking()
                                on new { CashCounterAssignedCashier.StatusId, CashCounterAssignedCashier.StatusValue }
                                equals new { StatusId = status.ConfigId, StatusValue = status.ConfigConstant }
                                into statusJoin
                                from Status in statusJoin.DefaultIfEmpty()
                                where CashCounterAssignedCashier.CashCounterId == cashCounterId
                                select new CashCounterCashierDto
                                {
                                    Id = CashCounterAssignedCashier.Id,
                                    CashCounterId = CashCounterAssignedCashier.CashCounterId,
                                    StatusValue = CashCounterAssignedCashier.StatusValue,
                                    Status = Status.Description,
                                    Notes = CashCounterAssignedCashier.Notes,
                                    StartDate = CashCounterAssignedCashier.StartDate,
                                    EndDate = CashCounterAssignedCashier.EndDate,
                                    AssignedTo = CashCounterAssignedCashier.AssignedTo,
                                    AssignedToFullName = string.Concat(user.FirstName ?? "", user.MiddleName ?? "", user.LastName ?? ""),
                                }).ToListAsync();

            return new CashCounterCashiers { Items = result };
        }
    }
}
