using AutoMapper;
using Finance.Domain;
using Galaxy.Application.Mapper;
using Galaxy.Domain.Models;
using Galaxy.Dto;
using LMS.Dto;
using LMS.Utility;

namespace Finance.Application
{
    public class AssignedCashierProfile : Profile
    {
        public AssignedCashierProfile()
        {

            CreateMap<CashCounterAssignedCashier, CashCounterCashierDto>()
               .ForMember(dest => dest.Status, opt => opt.MapFrom(s => s.Status != null ? s.Status.Description : string.Empty))
               .ForMember(dest => dest.AssignedToFullName, opt => opt.MapFrom(src => ConstantWrapper.GetFullName(src.AssignedToUser)))


               .ForMember(dest => dest.Msg, opt => opt.MapFrom<AppMessageResolver>())
               .ReverseMap()
               //.ForMember(x => x.StatusId, opt => opt.Ignore())
               .ForMember(x => x.Status, opt => opt.Ignore())
               .ForMember(x => x.CashCounter, opt => opt.Ignore());

            CreateMap<CashCounterAssignedCashierHistory, CashCounterAssignedCashierHistoryDto>()
              .ForMember(dest => dest.Status, opt => opt.MapFrom(s => s.Status != null ? s.Status.Description : string.Empty))
              .ForMember(dest => dest.AssignedToFullName, opt => opt.MapFrom(src => ConstantWrapper.GetFullName(src.AssignedToFullName)))

              .ForMember(dest => dest.Msg, opt => opt.MapFrom<AppMessageResolver>())
              .ReverseMap()
              //.ForMember(x => x.StatusId, opt => opt.Ignore())
              .ForMember(x => x.Status, opt => opt.Ignore());

            CreateMap<uMessageDto, uMessage>().ReverseMap();

            CreateMap<CashCounterAssignedCashier, CashierSearchResultsDto>();
        }
    }
}
