using Microsoft.Extensions.DependencyInjection;

namespace Master.Application {
    public static class RegisterMasterIOC {
        public static void RegisterMasterServices(this IServiceCollection services) {
            services.AddScoped<IAddressService, AddressService>();
            services.AddScoped<IPhotoFileService, PhotoFileService>();
            services.AddScoped<IDocumentFileService, DocumentFileService>();
            services.AddScoped<ICustomerService, CustomerService>();
            services.AddScoped<IBankService, BankService>();
            services.AddScoped<IVendorService, VendorService>();
        }
    }
}