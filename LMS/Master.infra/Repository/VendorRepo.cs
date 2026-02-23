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
    public class VendorRepo : Repository<Vendor>, IVendorRepo
    {
        private readonly LmsDbContext _dbContext;
        private readonly IMapper _mapper;
        public VendorRepo(LmsDbContext dbContext, IMapper mapper) : base(dbContext)
        {
            _dbContext = dbContext;
            _mapper = mapper;
        }
        static SemaphoreSlim _applicationRefNoLock = new SemaphoreSlim(1, 1);
        public async Task<Vendor> InsertVendorAsync(Vendor request)
        {
            request.VendorRefNo = await GenerateCustomerReferenceNo();
            await AddAsync(request);
            return request;
        }

        private async Task<string?> GenerateCustomerReferenceNo()
        {
            try
            {
                await _applicationRefNoLock.WaitAsync();
                using var reader = await _dbContext.ExecuteSpAsync(MasterConstants.CustomerReferenceNumber.GenerateApplicationRefNo,
                new {
                    ConfigId = MasterConstants.VendorReferenceNumber.Id,
                    ConfigConstant = MasterConstants.VendorReferenceNumber.Constant,
                    RefMetaDataName = MasterConstants.VendorReferenceNumber.MetadataName,
                    PrefixAliceName = MasterConstants.VendorReferenceNumber.Prefix,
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

        public async Task<Vendor> UpdateVendorAsync(VendorDto request)
        {
            var vendor = await dbSet.FirstOrDefaultAsync(x => x.Id == request.Id);
            if (vendor == null)
                throw new BusinessException("Id not found.", HttpStatusCode.BadRequest);
            _mapper.Map(request, vendor);
            return vendor;

        }

        public async Task<Vendor> GetVendorByIdAsync(long vendorId, bool isTracking = false)
        {
            return await GetByIdAsync(vendorId, isTracking) ?? throw new BusinessException("Id not found", HttpStatusCode.NotFound);
        }

        public async Task<Vendor> GetAlreadyExist(string contactNo, string? emailId, string? website, string tinNumber)
        {
            return await dbSet.Where(v =>
                    (!string.IsNullOrWhiteSpace(contactNo) && v.ContactNo == contactNo) ||
                    (!string.IsNullOrWhiteSpace(emailId) && v.EmailId == emailId) ||
                    (!string.IsNullOrWhiteSpace(website) && v.Website == website) ||
                    (!string.IsNullOrWhiteSpace(tinNumber) && v.TinNumber == tinNumber)).FirstOrDefaultAsync() ?? new Vendor();
        }
    }
}
