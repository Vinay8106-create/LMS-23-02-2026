using AutoMapper;
using Galaxy.Domain.Models;
using Galaxy.Infra;
using LMS.Persistence;
using Master.Application;

namespace Master.Infra
{

    public class MasterUow(LmsDbContext dbContext, BaseRequestProfile requestProfile, IMapper mapper, IServiceProvider provider) : ITGUow(dbContext, requestProfile), IMasterUow
    {

        private IAddressRepo _addressRepo;
        private IPhotoFileRepo _photoFileRepo;
        private IDocumentFileRepo _DocumentFileRepo;
        private ICustomerRepo _CustomerRepo;
        private ICustomerBankRepo _CustomerBankRepo;
        private IBankRepo _BankRepo;
        private ICustomerSearchRepo _CustomerSearchRepo;
        private IVendorRepo _VendorRepo;
        private IVendorContactRepo _VendorContactRepo;
        private IVendorBankDetailRepo _VendorBankDetailRepo;
        private IVendorSearchRepo _VendorSearchRepo;


        public IAddressRepo AddressRepo => _addressRepo ?? new AddressRepo(dbContext, provider);
        public IPhotoFileRepo PhotoFileRepo => _photoFileRepo ?? new PhotoFileRepo(dbContext, provider);
        public IDocumentFileRepo DocumentFileRepo => _DocumentFileRepo ?? new DocumentFileRepo(dbContext, provider);
        public ICustomerRepo CustomerRepo => _CustomerRepo ??= new CustomerRepo(dbContext, mapper);
        public ICustomerBankRepo CustomerBankRepo => _CustomerBankRepo ??= new CustomerBankRepo(dbContext, mapper);
        public IBankRepo BankRepo => _BankRepo ??= new BankRepo(dbContext, mapper);
        public ICustomerSearchRepo CustomerSearchRepo => _CustomerSearchRepo ??= new CustomerSearchRepo(dbContext);
        public IVendorRepo VendorRepo => _VendorRepo ??= new VendorRepo(dbContext, mapper);
        public IVendorContactRepo VendorContactRepo => _VendorContactRepo ??= new VendorContactRepo(dbContext, mapper);
        public IVendorBankDetailRepo VendorBankDetailRepo => _VendorBankDetailRepo ??= new VendorBankDetailRepo(dbContext, mapper);
        public IVendorSearchRepo VendorSearchRepo => _VendorSearchRepo ??= new VendorSearchRepo(dbContext);

    }
}

