using AutoMapper;
using Galaxy.Domain.Exceptions;
using Galaxy.Infra;
using Galaxy.Utility;
using LMS.Constants;
using LMS.Dto;
using LMS.Persistence;
using Master.Application;
using Master.Domain;
using Microsoft.EntityFrameworkCore;
using System.Net;

namespace Master.Infra
{
    public class CustomerRepo : Repository<Customer>, ICustomerRepo
    {
        private readonly LmsDbContext _dbContext;
        private readonly IMapper _mapper;
        public CustomerRepo(LmsDbContext dbContext, IMapper mapper) : base(dbContext)
        {
            _dbContext = dbContext;
            _mapper = mapper;
        }
        static SemaphoreSlim _applicationRefNoLock = new SemaphoreSlim(1, 1);

        public async Task<string> GenerateCustomerReferenceNo()
        {
            try
            {
                await _applicationRefNoLock.WaitAsync();
                using var reader = await _dbContext.ExecuteSpAsync(MasterConstants.CustomerReferenceNumber.GenerateApplicationRefNo,
                new {
                    ConfigId = MasterConstants.CustomerReferenceNumber.Id,
                    ConfigConstant = MasterConstants.CustomerReferenceNumber.Constant,
                    RefMetaDataName = MasterConstants.CustomerReferenceNumber.MetadataName,
                    PrefixAliceName = MasterConstants.CustomerReferenceNumber.Prefix,
                });

                var result = await reader.ReadAsync();
                string? refNo = result.SingleOrDefault()?.RefNo;
                return refNo ?? string.Empty;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw;
            }
            finally
            {
                _applicationRefNoLock.Release();
            }
        }

        public async Task<Customer> GetCustomerById(long customerId, bool isTracking = false)
        {
            return await GetByIdAsync(customerId, isTracking) ?? throw new BusinessException("Id not found", HttpStatusCode.NotFound);
        }

        public async Task<Customer> InsertCustomer(Customer request)
        {
            request.CustomerRefNo = await GenerateCustomerReferenceNo();
            await AddAsync(request);
            return request;
        }

        public async Task<Customer> UpdateCustomer(CustomerDto request)
        {
            var customer = await _dbContext.Customers.FirstOrDefaultAsync(x => x.Id == request.Id);
            if (customer == null)
                throw new BusinessException("Id not found", HttpStatusCode.BadRequest);
            _mapper.Map(request, customer);
            return customer;
        }

        public async Task<Customer> GetAlreadyExist(string contactNo, string emailId)
        {
            return await _dbContext.Customers
            .Where(x => x.ContactNo == contactNo || (!string.IsNullOrEmpty(emailId) && x.EmailId == emailId)).FirstOrDefaultAsync() ?? new Customer();
        }
    }
}
