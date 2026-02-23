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
    public class VendorContactRepo(LmsDbContext dbContext, IMapper mapper) : Repository<VendorContact>(dbContext), IVendorContactRepo
    {
        private readonly LmsDbContext _dbContext = dbContext;
        private readonly IMapper _mapper = mapper;

        public async Task<VendorContactSectionDto> GetAllVendorContactByIdAsync(long vendorId)
        {
            var items = await _dbContext.VendorContacts
                        .Where(x => x.VendorId == vendorId)
                        .OrderByDescending(x => x.Id)
                        .ToListAsync();

            return new VendorContactSectionDto
            {
                Items = items.Select(x => _mapper.Map<VendorContactDto>(x)).ToList()
            };
        }

        public async Task<VendorContact> GetVendorContactByIdAsync(long vendorContactId, bool isTracking = false)
        {
            return await GetByIdAsync(vendorContactId, isTracking) ?? throw new BusinessException("Id not found", HttpStatusCode.NotFound);
        }

        public async Task<VendorContact> InsertVendorContactAsync(VendorContact request)
        {
            await AddAsync(request);
            return request;
        }

        public async Task<VendorContact> UpdateVendorContactAsync(VendorContactDto request)
        {
            var vendorContact = await dbSet.FirstOrDefaultAsync(x => x.Id == request.Id);
            if (vendorContact == null)
                throw new BusinessException("Id not found", HttpStatusCode.BadRequest);
            _mapper.Map(request, vendorContact);
            return vendorContact;
        }
    }
}
