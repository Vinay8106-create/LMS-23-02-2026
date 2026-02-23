using Master.Domain;
using Microsoft.EntityFrameworkCore;

namespace LMS.Persistence
{
    public static class MasterModelRegistrar
    {
        public static void RegisterEntityForModelCreation(ModelBuilder modelBuilder)
        {
            RegisterAddressEntityForModelCreation(modelBuilder);
            RegisterViewsForSearch(modelBuilder);
        }

        private static void RegisterAddressEntityForModelCreation(ModelBuilder modelBuilder)
        {
            new AddressConfiguration().Configure(modelBuilder.Entity<Address>());
            new PhotoFileConfiguration().Configure(modelBuilder.Entity<PhotoFile>());
            new DocumentFileConfiguration().Configure(modelBuilder.Entity<DocumentFile>());
            new CustomerConfiguration().Configure(modelBuilder.Entity<Customer>());
            new BankConfiguration().Configure(modelBuilder.Entity<Bank>());
            new CustomerBankDetailConfiguration().Configure(modelBuilder.Entity<CustomerBankDetail>());
            new VendorConfiguration().Configure(modelBuilder.Entity<Vendor>());
            new VendorBankDetailConfiguration().Configure(modelBuilder.Entity<VendorBankDetail>());
            new VendorContactConfiguration().Configure(modelBuilder.Entity<VendorContact>());
        }

        private static void RegisterViewsForSearch(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<CustomerSearchViewModel>(entity => {
                entity.HasNoKey();
                entity.ToView("vw_CustomerSearch");
            });

            modelBuilder.Entity<VendorSearchViewModel>(entity => {
                entity.HasNoKey();
                entity.ToView("vw_VendorSearch");
            });
        }
    }
}
