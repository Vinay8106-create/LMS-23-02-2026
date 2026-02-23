using Galaxy.Application;
using LMS.Dto;
using Master.Domain;

namespace Master.Application
{
    public interface IVendorBankDetailRepo : IRepository<VendorBankDetail>
    {
        Task<VendorBankDetail> InsertVendorBankDetailAsync(VendorBankDetail request);
        Task<VendorBankDetail> UpdateVendorBankDetailAsync(VendorBankDetailDto request);
        Task<VendorBankDetail> GetVendorBankDetailByIdAsync(long vendorBankId, bool isTracking = false);
        Task<VendorBankDetailSectionDto> GetAllVendorBankDetailByIdAsync(long vendorId);
    }
}
