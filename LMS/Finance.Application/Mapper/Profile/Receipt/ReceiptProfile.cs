using AutoMapper;
using Finance.Domain;
using Galaxy.Application.Mapper;
using LMS.Dto;
using LMS.Utility;

namespace Finance.Application
{
    public class ReceiptProfile : Profile
    {
        public ReceiptProfile()
        {
            CreateMap<Receipt, ReceiptDto>()
           .ForMember(dest => dest.ReceiptStatusDescription, options => options.MapFrom(src => ConstantWrapper.GetDescription(src.ReceiptStatus)))
           .ForMember(dest => dest.ReceiptCurrencyDescription, opt => opt.MapFrom(src => ConstantWrapper.GetDescription(src.ReceiptCurrency)))
           .ForMember(dest => dest.Msg, opt => opt.MapFrom<AppMessageResolver>())
           .ReverseMap()
           .ForMember(dest => dest.ReceiptCurrency, opt => opt.Ignore())
           .ForMember(dest => dest.ReceiptStatus, opt => opt.Ignore())
           .ForMember(dest => dest.ReceiptStatusId, opt => opt.Ignore())
           .ForMember(dest => dest.ReceiptCurrencyId, opt => opt.Ignore());

            CreateMap<Remittance, RemittanceDto>()
                .ForMember(dest => dest.RemittanceCodeDescription, opt => opt.MapFrom(src => ConstantWrapper.GetDescription(src.RemittanceCode)))
                .ForMember(dest => dest.RemittanceStatusDescription, opt => opt.MapFrom(src => ConstantWrapper.GetDescription(src.RemittanceStatus)))
                .ForMember(dest => dest.AllocationStatusDescription, opt => opt.MapFrom(src => ConstantWrapper.GetDescription(src.AllocationStatus)))
                .ForMember(dest => dest.RemittanceCurrencyDescription, opt => opt.MapFrom(src => ConstantWrapper.GetDescription(src.RemittanceCurrency)))
                .ForMember(dest => dest.Msg, opt => opt.MapFrom<AppMessageResolver>())
                .ReverseMap()
                .ForMember(dest => dest.RemittanceCode, opt => opt.Ignore())
                .ForMember(dest => dest.RemittanceStatus, opt => opt.Ignore())
                .ForMember(dest => dest.AllocationStatus, opt => opt.Ignore())
                .ForMember(dest => dest.RemittanceCurrency, opt => opt.Ignore());

            CreateMap<ReceiptDetail, ReceiptDetailDto>()
                .ForMember(dest => dest.ReceiptModeDescription, opt => opt.MapFrom(src => ConstantWrapper.GetDescription(src.ReceiptMode)))
                .ForMember(dest => dest.LocationDescription, opt => opt.MapFrom(src => ConstantWrapper.GetDescription(src.Location)))
                .ForMember(dest => dest.CardTypeDescription, opt => opt.MapFrom(src => ConstantWrapper.GetDescription(src.CardType)))
                .ForMember(dest => dest.ReceiptDetailStatusDescription, opt => opt.MapFrom(src => ConstantWrapper.GetDescription(src.ReceiptDetailStatus)))
                .ForMember(dest => dest.Msg, opt => opt.MapFrom<AppMessageResolver>())
                .ReverseMap()
                .ForMember(dest => dest.ReceiptModeId, opt => opt.Ignore())
                .ForMember(dest => dest.ReceiptMode, opt => opt.Ignore())
                .ForMember(dest => dest.LocationId, opt => opt.Ignore())
                .ForMember(dest => dest.Location, opt => opt.Ignore())
                .ForMember(dest => dest.CardTypeId, opt => opt.Ignore())
                .ForMember(dest => dest.CardType, opt => opt.Ignore())
                .ForMember(dest => dest.ReceiptDetailStatusId, opt => opt.Ignore())
                .ForMember(dest => dest.ReceiptDetailStatus, opt => opt.Ignore());

            //CreateMap<InvoiceHeaderDto, RemittanceDto>()
            //   .ForMember(dest => dest.Id, opt => opt.Ignore());
            //// .ForMember(dest => dest.RemittanceAmount, opt => opt.MapFrom(src => src.InvoiceAmount));

            CreateMap<RemittanceAllocation, RemittanceAllocationDto>()
                .ForMember(dest => dest.ToReferenceValueDescription, opt => opt.MapFrom(src => ConstantWrapper.GetDescription(src.ToReference)))
                .ReverseMap()
                .ForMember(dest => dest.ToReference, opt => opt.Ignore());
        }
    }
}
