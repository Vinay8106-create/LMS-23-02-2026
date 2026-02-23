using AutoMapper;
using Finance.Domain;
using Galaxy.Application.Mapper;
using ITGAccounts.Utility;
using LMS.Dto;
using LMS.Utility;

namespace Finance.Application
{
    public class CashCounterProfile : Profile
    {
        public CashCounterProfile() 
        {
            CreateMap<CashCounter, CashCounterDto>()
                .ForMember(dest => dest.BranchDescription, opt => opt.MapFrom(src => ConstantWrapper.GetDescription(src.Branch)))
                .ForMember(dest => dest.StatusDescription, opt => opt.MapFrom(src => ConstantWrapper.GetDescription(src.Status)))
                .ForMember(dest => dest.Msg, opt => opt.MapFrom<AppMessageResolver>())
                .ReverseMap()
                .ForMember(x => x.BranchId, opt => opt.Ignore())
                .ForMember(x => x.Branch, opt => opt.Ignore())
                .ForMember(x => x.StatusId, opt => opt.Ignore())
                .ForMember(x => x.Status, opt => opt.Ignore());

            CreateMap<CashCounterNotes, NotesDetail>()
                .ForMember(dest => dest.Status, opt => opt.Ignore())
                .ForMember(dest => dest.Message, opt => opt.MapFrom<AppMessageResolver>())
                .ReverseMap()
                .ForMember(x => x.StatusId, opt => opt.Ignore())
                .ForMember(x => x.Status, opt => opt.Ignore());

        }
    }
}
