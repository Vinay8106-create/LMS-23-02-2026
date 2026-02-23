using Galaxy.Application;
using LMS.Dto;
using Master.Domain;

namespace Master.Application
{
    public interface IVendorRepo : IRepository<Vendor>
    {
        Task<Vendor> GetVendorByIdAsync(long vendorId, bool isTracking = false);
        Task<Vendor> InsertVendorAsync(Vendor request);
        Task<Vendor> UpdateVendorAsync(VendorDto request);
        Task<Vendor> GetAlreadyExist(string contactNo, string emailId, string website, string tinNumber);
    }
}
