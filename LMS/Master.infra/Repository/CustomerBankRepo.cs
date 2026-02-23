using AutoMapper;
using Galaxy.Domain.Exceptions;
using Galaxy.Infra;
using LMS.Dto;
using LMS.Persistence;
using Master.Application;
using Master.Domain;
using Microsoft.EntityFrameworkCore;
using System.Net;

namespace Master.Infra
{
    public class CustomerBankRepo : Repository<CustomerBankDetail>, ICustomerBankRepo
    {
        private readonly LmsDbContext _dbContext;
        private readonly IMapper _mapper;
        public CustomerBankRepo(LmsDbContext dbContext, IMapper mapper) : base(dbContext)
        {
            _dbContext = dbContext;
            _mapper = mapper;
        }

        public async Task<CustomerBankSectionDto> GetAllCustomerBankDetailById(long customerId)
        {
            var items = await _dbContext.CustomerBankDetails
                            .Where(x => x.CustomerId == customerId)
                            .OrderByDescending(x => x.Id)
                            .ToListAsync();

            return new CustomerBankSectionDto
            {
                Items = items.Select(x => _mapper.Map<CustomerBankDto>(x)).ToList()
            };
        }

        public async Task<CustomerBankDetail> GetCustomerBankDetailById(long customerBankDetailId, bool isTracking = false)
        {
            return await GetByIdAsync(customerBankDetailId, isTracking) ?? throw new BusinessException("Id not found", HttpStatusCode.NotFound);
        }

        public async Task<CustomerBankDetail> InsertCustomerBankDetailAsync(CustomerBankDetail request)
        {
            await AddAsync(request);
            return request;
        }

        public async Task<CustomerBankDetail> UpdateCustomerBankDetailAsync(CustomerBankDto request)
        {
            var customerBankDetail = await dbSet.FirstOrDefaultAsync(x => x.Id == request.Id);
            if (customerBankDetail == null)
                throw new BusinessException("Id not found.", HttpStatusCode.BadRequest);
            _mapper.Map(request, customerBankDetail);
            return customerBankDetail;
        }
    }
}
