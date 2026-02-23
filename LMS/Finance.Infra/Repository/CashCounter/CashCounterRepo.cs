using AutoMapper;
using Finance.Domain;
using Finance.Interfaces;
using Galaxy.Domain.Exceptions;
using Galaxy.Domain.Models;
using Galaxy.Infra;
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
    public class CashCounterRepo : Repository<CashCounter>, ICashCounterRepo
    {

        private readonly LmsDbContext _context;
        private readonly IServiceProvider _serviceProvider;
        private readonly BaseRequestProfile _baseRequestProfile;


        public CashCounterRepo(LmsDbContext context, IServiceProvider serviceProvider, BaseRequestProfile baseRequestProfile) : base(context)
        {
            _context = context;
            _serviceProvider = serviceProvider;
            _baseRequestProfile = baseRequestProfile;
        }

        public async Task<CashCounter> GetCashCounterById(long cashCounter, bool isTracking)
        {
            return await GetByIdAsync(cashCounter, isTracking);
        }

        public async Task<User> GetLoggedInUserInformation(string loggedInUser)
        {
            try
            {
                return await _context
                    .Set<User>()
                    .Where(x => x.UserLoginId == loggedInUser)
                    .FirstOrDefaultAsync() ?? new User();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public virtual async Task<CashCounter> UpdateCashCounterAsync(CashCounterDto request)
        {
            var existingCashCounter = await dbSet.Where(x => x.Id == request.Id).Include(x => x.CashCounterStatusHistories).AsTracking().FirstOrDefaultAsync();
            string CurrentStatus = existingCashCounter.StatusValue;
            if (existingCashCounter == null)
                throw new BusinessException("Existing Cash Counter Not found.Please Refresh and Try again Later", HttpStatusCode.BadRequest);
            _serviceProvider.GetRequiredService<IMapper>().Map(request, existingCashCounter);
            if (CurrentStatus != request.StatusValue)
                await RecordStatusChange(existingCashCounter);
            return existingCashCounter;
        }

        public virtual async Task RecordStatusChange(CashCounter cashCounter)
        {
            cashCounter.CashCounterStatusHistories.Add(new CashCounterStatusHistory
            {
                ChangedDate = DateTime.UtcNow,
                CashCounterStatusValue = cashCounter.StatusValue,
                ChangedBy = _baseRequestProfile.CurrentUser,
            });
        }

        public virtual async Task<CashCounter> InsertCashCounterAsync(CashCounter cashCounter)
        {
            if (string.IsNullOrEmpty(cashCounter.CashCounterRefNo))
                cashCounter.CashCounterRefNo = await _serviceProvider.GetRequiredService<IRefNoWrapper>().GenerateRefNo(FinanceConstants.CashCounters.CashCounterReferenceNumber.Constant);

            if (cashCounter.Id == 0)
            {
                await SetDefaultOperationHoursValues(cashCounter);
            }

            await RecordStatusChange(cashCounter);
            await AddAsync(cashCounter);
            return cashCounter;
        }

        public virtual async Task SetDefaultOperationHoursValues(CashCounter cashCounter)
        {
            var configs = (from con in _context.ConfigValues.AsNoTracking()
                           where con.ConfigId == FinanceConstants.CashCounters.Day.Id
                           select con).ToList();

            cashCounter.CashCounterTimings = new Collection<CashCounterTiming>();

            foreach (var config in configs)
            {
                CashCounterTiming operationHours = new CashCounterTiming
                {
                    DayId = config.ConfigId,
                    DayValue = config.ConfigConstant
                };

                var configMetadatas = (from metadata in _context.ConfigMetaDatas.AsNoTracking()
                                       where metadata.ConfigValueSerialId == config.Id
                                       select metadata).ToList();

                foreach (var metadata in configMetadatas)
                {
                    SetOperationHours(operationHours, metadata);
                }

                cashCounter.CashCounterTimings.Add(operationHours);
            }
        }

        private static void SetOperationHours(CashCounterTiming operationHours, ConfigMetaData? metadata)
        {
            TimeSpan configTime = new TimeSpan();
            if (metadata.MetaDataName != FinanceConstants.CashCounters.Day.IsHoliday)
            {
                string timeFromConfig = metadata.MetaDataValue;
                configTime = TimeSpan.Parse(timeFromConfig);

            }
            switch (metadata.MetaDataName)
            {
                case FinanceConstants.CashCounters.Day.StartTime:
                    operationHours.StartTime = DateTime.UtcNow.Date.Add(configTime);
                    break;

                case FinanceConstants.CashCounters.Day.EndTime:
                    operationHours.EndTime = DateTime.UtcNow.Date.Add(configTime);
                    break;

                case FinanceConstants.CashCounters.Day.BreakStartTime:
                    operationHours.BreakStartTime = DateTime.UtcNow.Date.Add(configTime);
                    break;

                case FinanceConstants.CashCounters.Day.BreakEndTime:
                    operationHours.BreakEndTime = DateTime.UtcNow.Date.Add(configTime);
                    break;

                case FinanceConstants.CashCounters.Day.IsHoliday:
                    if (metadata.MetaDataValue?.ToUpper() == "Y")
                        operationHours.IsHoliday = true;
                    else if (metadata.MetaDataValue?.ToUpper() == "N")
                        operationHours.IsHoliday = false;
                    break;
            }
        }

        public virtual async Task<CashCounter?> FetchCashCounterWithOfficerHistory(object id, bool isTracking = false, CancellationToken token = default)
        {
            IQueryable<CashCounter> query = dbSet
                .Where(x => x.Id == (long)id)
                .Include(x => x.CashCounterAssignedOfficerHistories);

            if (!isTracking)
            {
                query = query.AsNoTracking();
            }

            return await query.FirstOrDefaultAsync(token);
        }

    }
}
