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
    public class RefundRequestRepo : Repository<RefundRequest>, IRefundRequestRepo
    {
        private readonly LmsDbContext _context;
        private readonly IServiceProvider _serviceProvider;
        public RefundRequestRepo(LmsDbContext context, IServiceProvider serviceProvider) : base(context)
        {
            _context = context;
            _serviceProvider = serviceProvider;
        }

        public async Task<User> GetLoggedInUserInformation(string LoggedInUser)
        {
            return await _context.Set<User>().Where(x => x.UserLoginId == LoggedInUser).FirstOrDefaultAsync() ?? new User();
        }

        public async Task<RefundRequest> InsertRefundRequest(RefundRequest refundRequest)
        {
            if (string.IsNullOrEmpty(refundRequest.RefundRequestRefNo))
                refundRequest.RefundRequestRefNo = await _serviceProvider.GetRequiredService<IRefNoWrapper>().GenerateRefNo(LmsCommonConstants.ApplicationRefNo.RefundRequest);
            await RecordStatusChange(refundRequest);
            await AddAsync(refundRequest);
            return refundRequest;
        }

        public async Task<RefundRequest> UpdateRefundRequest(RefundRequestDto refundRequestDto)
        {
            var existingRefundRequest = await dbSet.Where(x => x.Id == refundRequestDto.Id).Include(x => x.refundRequestStatusHistories).AsTracking().FirstOrDefaultAsync();

            string CurrentStatus = existingRefundRequest.RefundRequestStatusValue;
            if (existingRefundRequest == null)
                throw new BusinessException("Existing Deposit book Not found.Please Refresh and Try again Later", HttpStatusCode.BadRequest);

            _serviceProvider.GetRequiredService<IMapper>().Map(refundRequestDto, existingRefundRequest);

            if (CurrentStatus != refundRequestDto.RefundRequestStatusValue)
                await RecordStatusChange(existingRefundRequest);

            return existingRefundRequest;
        }

        public virtual async Task RecordStatusChange(RefundRequest refundRequest)
        {
            refundRequest.refundRequestStatusHistories ??= new Collection<RefundRequestStatusHistory>();
            refundRequest.refundRequestStatusHistories.Add(new RefundRequestStatusHistory
            {
                ChangedDate = DateTime.UtcNow,
                RefundRequestStatusValue = refundRequest.RefundRequestStatusValue,
                ChangedBy = _serviceProvider.GetRequiredService<BaseRequestProfile>().CurrentUser
            });
        }
    }
}
