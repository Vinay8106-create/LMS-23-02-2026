using Galaxy.Dto;
using LMS.Dto;

namespace Master.Application
{
    public interface IVendorService
    {
        Task<DDLData> GetVendorInitialDataAsync();
        Task<VendorSearch> GetVendorSearch();
        Task<SearchResult<VendorSearchResults>> SearchVendor(VendorSearch request);
        Task<VendorDto> GetVendorById(long vendorId);
        Task<VendorDto> CreateVendor();
        Task<VendorDto> SaveVendorAsync(VendorDto request);
        Task<VendorContactDto> GetVendorContactById(long vendorContactId);
        Task<VendorContactSectionDto> GetAllVendorContactByIdAsync(long vendorId);
        Task<VendorContactDto> CreateVendorContact();
        Task<VendorContactDto> SaveVendorContactAsync(VendorContactDto request);
        Task<SuccessResponse> DeleteVendorContactAsync(long vendorContactId);
        Task<VendorBankDetailDto> GetVendorBankDetailById(long vendorBankId);
        Task<VendorBankDetailSectionDto> GetAllVendorBankDetailByIdAsync(long vendorId);
        Task<VendorBankDetailDto> CreateVendorBankDetail();
        Task<VendorBankDetailDto> SaveVendorBankDetailAsync(VendorBankDetailDto request);
        Task<SuccessResponse> DeleteVendorBankDetailAsync(long vendorBankId);
    }
}