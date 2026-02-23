using Galaxy.Application;

namespace Master.Application {
    public interface IMasterUow : IUow {
        IAddressRepo AddressRepo { get; }
        IPhotoFileRepo PhotoFileRepo { get; }
        IDocumentFileRepo DocumentFileRepo { get; }
        ICustomerRepo CustomerRepo { get; }
        ICustomerBankRepo CustomerBankRepo { get; }
        ICustomerSearchRepo CustomerSearchRepo { get; }
        IBankRepo BankRepo { get; }
        IVendorRepo VendorRepo { get; }
        IVendorContactRepo VendorContactRepo { get; }
        IVendorBankDetailRepo VendorBankDetailRepo { get; }
        IVendorSearchRepo VendorSearchRepo { get; }

    }
}