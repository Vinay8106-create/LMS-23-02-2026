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
    public class VendorBankDetailRepo : Repository<VendorBankDetail>, IVendorBankDetailRepo
    {
        private readonly LmsDbContext _dbContext;
        private readonly IMapper _mapper;
        public VendorBankDetailRepo(LmsDbContext dbContext, IMapper mapper) : base(dbContext)
        {
            _dbContext = dbContext;
            _mapper = mapper;
        }

        public async Task<VendorBankDetailSectionDto> GetAllVendorBankDetailByIdAsync(long vendorId)
        {
            var items = await _dbContext.VendorBankDetails
                        .Where(x => x.VendorId == vendorId)
                        .OrderByDescending(x => x.Id)
                        .ToListAsync();

            return new VendorBankDetailSectionDto
            {
                Items = items.Select(x => _mapper.Map<VendorBankDetailDto>(x)).ToList()
            };
        }

        public async Task<VendorBankDetail> GetVendorBankDetailByIdAsync(long vendorBankId, bool isTracking = false)
        {
            return await GetByIdAsync(vendorBankId, isTracking) ?? throw new BusinessException("Id not found", HttpStatusCode.NotFound);
        }

        public async Task<VendorBankDetail> InsertVendorBankDetailAsync(VendorBankDetail request)
        {
            await AddAsync(request);
            return request;
        }

        public async Task<VendorBankDetail> UpdateVendorBankDetailAsync(VendorBankDetailDto request)
        {
            var vendorBankDetail = await dbSet.FirstOrDefaultAsync(x => x.Id == request.Id);
            if (vendorBankDetail == null)
                throw new BusinessException("Id not found", HttpStatusCode.BadRequest);
            _mapper.Map(request, vendorBankDetail);
            return vendorBankDetail;
        }
    }
}
