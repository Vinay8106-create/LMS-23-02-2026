using AutoMapper;
using Galaxy.Application.Mapper;
using LMS.Dto;
using Master.Domain;

namespace Master.Application
{
    public class MasterProfile : Profile
    {
        public MasterProfile()
        {
            CreateMap<Address, AddressDto>()
                .ForMember(d => d.ProvinceDescription, o => o.MapFrom(s => s.Province != null ? s.Province.Description : string.Empty))
                .ForMember(d => d.IsLandDescription, o => o.MapFrom(s => s.IsLand != null ? s.IsLand.Description : string.Empty))
                .ForMember(d => d.VillageDescription, o => o.MapFrom(s => s.Village != null ? s.Village.Description : string.Empty))
                .ForMember(d => d.LocationDescription, o => o.MapFrom(s => s.Location != null ? s.Location.Description : string.Empty))
                .ForMember(d => d.AreaDescription, o => o.MapFrom(s => s.Area != null ? s.Area.Description : string.Empty))
                .ForMember(d => d.Msg, o => o.MapFrom<AppMessageResolver>())
                .ReverseMap()
                .ForMember(d => d.Province, o => o.Ignore())
                .ForMember(d => d.IsLand, o => o.Ignore())
                .ForMember(d => d.Village, o => o.Ignore())
                .ForMember(d => d.Location, o => o.Ignore())
                .ForMember(d => d.Area, o => o.Ignore());

            CreateMap<PhotoFileDto, PhotoFileDto>()
                .ForMember(d => d.Id, o => o.Ignore())
                .ForMember(d => d.Version, o => o.Ignore());

            CreateMap<PhotoFile, PhotoFile>()
                .ForMember(d => d.Version, o => o.Ignore());

            CreateMap<PhotoFile, PhotoFileDto>()
                .ForMember(d => d.Version, o => o.Ignore())
                .ForMember(d => d.Msg, o => o.MapFrom<AppMessageResolver>())
                .ReverseMap()
                .ForMember(d => d.Version, o => o.Ignore());

            CreateMap<DocumentFile, DocumentFileDto>()
                .ForMember(d => d.Version, o => o.Ignore())
                .ForMember(d => d.Msg, o => o.MapFrom<AppMessageResolver>())
                .ReverseMap()
                .ForMember(d => d.Version, o => o.Ignore());

            CreateMap<Customer, CustomerDto>()
                .ForMember(d => d.GenderDescription, o => o.MapFrom(s => s.Gender != null ? s.Gender.Description : string.Empty))
                .ForMember(d => d.MaritalStatusDescription, o => o.MapFrom(s => s.MaritalStatus != null ? s.MaritalStatus.Description : string.Empty))
                .ForMember(d => d.StatusDescription, o => o.MapFrom(s => s.Status != null ? s.Status.Description : string.Empty))
                .ForMember(d => d.Message, o => o.MapFrom<AppMessageResolver>())
                .ReverseMap()
                .ForMember(d => d.Gender, o => o.Ignore())
                .ForMember(d => d.MaritalStatus, o => o.Ignore())
                .ForMember(d => d.Status, o => o.Ignore());

            CreateMap<Bank, BankDto>()
                .ForMember(d => d.StatusDescription, o => o.MapFrom(s => s.Status != null ? s.Status.Description : string.Empty))
                .ForMember(d => d.Msg, o => o.MapFrom<AppMessageResolver>())
                .ReverseMap()
                .ForMember(d => d.Status, o => o.Ignore());

            CreateMap<CustomerBankDetail, CustomerBankDto>()

                .ForMember(d => d.AccountDescription, o => o.MapFrom(s => s.Account != null ? s.Account.Description : string.Empty))
                .ForMember(d => d.Bank, o => o.MapFrom(s => s.Bank))
                .ForMember(d => d.Msg, o => o.MapFrom<AppMessageResolver>())
                .ReverseMap()
                .ForMember(d => d.Account, o => o.Ignore())
                .ForMember(d => d.Bank, o => o.Ignore());

            CreateMap<Vendor, VendorDto>()
                .ForMember(d => d.VendorTypeDescription, o => o.MapFrom(s => s.VendorType != null ? s.VendorType.Description : string.Empty))
                .ForMember(d => d.VendorSubTypeDescription, o => o.MapFrom(s => s.VendorSubType != null ? s.VendorSubType.Description : string.Empty))
                .ForMember(d => d.StatusDescription, o => o.MapFrom(s => s.Status != null ? s.Status.Description : string.Empty))
                .ForMember(d => d.Address, o => o.MapFrom(s => s.Address))
                .ForMember(d => d.Msg, o => o.MapFrom<AppMessageResolver>())
                .ReverseMap()
                .ForMember(d => d.VendorType, o => o.Ignore())
                .ForMember(d => d.VendorSubType, o => o.Ignore())
                .ForMember(d => d.Status, o => o.Ignore())
                .ForMember(d => d.Address, o => o.Ignore());

            CreateMap<VendorContact, VendorContactDto>()
                .ForMember(d => d.DesignationDescription, o => o.MapFrom(s => s.Designation != null ? s.Designation.Description : string.Empty))
                .ForMember(d => d.StatusDescription, o => o.MapFrom(s => s.Status != null ? s.Status.Description : string.Empty))
                .ForMember(d => d.Msg, o => o.MapFrom<AppMessageResolver>())
                .ReverseMap()
                .ForMember(d => d.Designation, o => o.Ignore())
                .ForMember(d => d.Status, o => o.Ignore());

            CreateMap<VendorBankDetail, VendorBankDetailDto>()
                .ForMember(d => d.AccountDescription, o => o.MapFrom(s => s.Account != null ? s.Account.Description : string.Empty))
                .ForMember(d => d.Bank, o => o.MapFrom(s => s.Bank))
                .ForMember(d => d.Msg, o => o.MapFrom<AppMessageResolver>())
                .ReverseMap()
                .ForMember(d => d.Account, o => o.Ignore())
                .ForMember(d => d.Bank, o => o.Ignore());
        }
    }
}

