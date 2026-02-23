using AutoMapper;
using Finance.Domain;
using Finance.Interfaces;
using Galaxy.Domain.Models;
using Galaxy.Infra;
using LMS.Constants;
using LMS.Dto;
using LMS.Persistence;
using LMS.Utility;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System.Collections.ObjectModel;

namespace Finance.Infra
{
    public class ReceiptRepo : Repository<Receipt>, IReceiptRepo
    {
        private readonly LmsDbContext _context;
        private readonly IMapper _mapper;
        private readonly IServiceProvider _serviceProvider;
        private readonly BaseRequestProfile _UserProfile;
        public ReceiptRepo(LmsDbContext context, IMapper mapper, IServiceProvider serviceProvider, BaseRequestProfile requestProfile) : base(context)
        {
            _context = context;
            _mapper = mapper;
            _serviceProvider = serviceProvider;
            _UserProfile = requestProfile;
        }

        protected IRefNoWrapper _refNoWrapper => _serviceProvider.GetRequiredService<IRefNoWrapper>();

        public virtual async Task<User> GetUserByUserLoginId(string userLoginId) =>
            await _context.Set<User>().FirstOrDefaultAsync(x => x.UserLoginId == userLoginId) ?? new User();

        public async Task<string> ValidateLoginUser(Receipt receipt)
        {
            var cashier = await (from assignedCashier in _context.cashCounterAssignedCashiers.AsNoTracking()
                                 join depositBook in _context.DepositBooks
                                 on assignedCashier.Id equals depositBook.CashCounterAssignedCashierId
                                 where depositBook.Id == receipt.CashCounterDepositBookId
                                 select assignedCashier)
                          .FirstOrDefaultAsync();

            return cashier?.AssignedTo ?? string.Empty;

        }

        public async Task<Receipt> InsertAsync(Receipt receipt)
        {
            receipt.ReceiptRefNo ??= await _refNoWrapper.GenerateRefNo(LmsCommonConstants.InformationRefNo.Receipt);
            receipt.ReceiptStatusValue ??= FinanceConstants.Receipt.Status.Created;

            await InsertReceiptStatusHistory(receipt);
            await AddAsync(receipt);

            return receipt;
        }

        public async Task<Receipt> UpdateAsync(ReceiptDto request)
        {
            var existingRecord = await dbSet
               .Where(x => x.Id == request.Id)
               .AsTracking()
               .FirstOrDefaultAsync();

            if (existingRecord is not null && existingRecord.Id > 0)
            {
                _mapper.Map(request, existingRecord);
            }

            await InsertReceiptStatusHistory(existingRecord);

            return existingRecord ?? new Receipt();
        }

        public async Task InsertReceiptStatusHistory(Receipt entity)
        {
            bool shouldAddStatusHistory = false;

            if (entity.Id > 0)
            {
                var existingRecord = await _context.Receipts.Where(x => x.Id == entity.Id).AsNoTracking().FirstOrDefaultAsync();

                if (existingRecord == null || !string.Equals(existingRecord.ReceiptStatusValue, entity.ReceiptStatusValue))
                    shouldAddStatusHistory = true;
            }
            else
            {
                shouldAddStatusHistory = true;
            }

            if (shouldAddStatusHistory)
            {

                var statusHistory = new ReceiptStatusHistory();
                statusHistory.ChangedDate = DateTime.UtcNow;
                statusHistory.ReceiptStatusValue = entity.ReceiptStatusValue ?? string.Empty;
                statusHistory.ChangedBy = _UserProfile.CurrentUser;

                entity.ReceiptStatusHistories ??= new Collection<ReceiptStatusHistory>();
                entity.ReceiptStatusHistories.Add(statusHistory);
            }
        }
    }
}
