using AutoMapper;
using Finance.Domain;
using Finance.Interfaces;
using Galaxy.Domain.Exceptions;
using Galaxy.Infra;
using LMS.Dto;
using LMS.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Finance.Infra
{
    public class CashCounterTimingRepo : Repository<CashCounterTiming>, ICashCounterTimingRepo
    {
        private readonly LmsDbContext _context;
        private readonly IServiceProvider _serviceProvider;
        public CashCounterTimingRepo(LmsDbContext context, IServiceProvider serviceProvider) : base(context)
        {
            _context = context;
            _serviceProvider = serviceProvider;
        }

        public virtual async Task<CashCounterTiming> InsertOperationHourAsync(CashCounterTiming operationHour)
        {
            await AddAsync(operationHour);
            return operationHour;
        }

        public virtual async Task<CashCounterTiming> UpdateOperationHourAsync(CashCounterOperationHourDto request)
        {
            var existingOperationHour = await dbSet.Where(x => x.Id == request.Id).AsTracking().FirstOrDefaultAsync();

            if (existingOperationHour == null)
                throw new BusinessException("Existing Operation Hours Not found.Please Refresh and Try again Later");

            _serviceProvider.GetRequiredService<IMapper>().Map(request, existingOperationHour);

            return existingOperationHour;
        }

        public virtual async Task<CashCounteroperatonHoursDto> GetOperationHoursBasedOnCashCounterId(long cashCounterId)
        {
            var operationHours = await (from timing in _context.cashCounterTimings.AsNoTracking()
                                        where timing.CashCounterId == cashCounterId

                                        select new CashCounterOperationHourDto
                                        {
                                            Id = timing.Id,
                                            CashCounterId = cashCounterId,
                                            DayValue = timing.DayValue,
                                            DayDescription = timing.Day.Description,
                                            StartTime = timing.StartTime,
                                            EndTime = timing.EndTime,
                                            BreakStartTime = timing.BreakStartTime,
                                            BreakEndTime = timing.BreakEndTime,
                                            IsHoliday = timing.IsHoliday,
                                            Version = timing.Version
                                        }).ToListAsync();

            return new CashCounteroperatonHoursDto { CashCounterTimings = operationHours };
        }
    }
}
