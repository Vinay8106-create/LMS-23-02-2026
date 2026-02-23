using Galaxy.Application;
using LMS.Dto;
using Master.Domain;

namespace Master.Application
{
    public interface IVendorContactRepo : IRepository<VendorContact>
    {
        Task<VendorContact> InsertVendorContactAsync(VendorContact request);
        Task<VendorContact> UpdateVendorContactAsync(VendorContactDto request);
        Task<VendorContact> GetVendorContactByIdAsync(long vendorContactId, bool isTracking = false);
        Task<VendorContactSectionDto> GetAllVendorContactByIdAsync(long vendorId);
    }
}
