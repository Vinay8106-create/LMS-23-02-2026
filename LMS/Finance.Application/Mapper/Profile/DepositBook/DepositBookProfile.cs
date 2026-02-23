using AutoMapper;
using Finance.Domain;
using Galaxy.Application.Mapper;
using LMS.Dto;
using LMS.Utility;

namespace Finance.Application
{
    public class DepositBookProfile : Profile
    {
        public DepositBookProfile()
        {
            CreateMap<DepositBook, DepositBookDto>()
               .ForMember(dest => dest.StatusDescription, opt => opt.MapFrom(s => s.Status != null ? s.Status.Description : string.Empty))
               .ForMember(dest => dest.CashierName, opt => opt.MapFrom(src => src.cashCounterAssignedCashier != null ? ConstantWrapper.GetFullName(src.cashCounterAssignedCashier.AssignedToUser) : string.Empty))
               .ForMember(dest => dest.ReconciledByUserFullName, opt => opt.MapFrom(src => ConstantWrapper.GetFullName(src.ReconciledByUser)))
               .ForMember(dest => dest.CashCounterName, opt => opt.MapFrom(src => src.CashCounter != null ? src.CashCounter.CashCounterName : string.Empty))
               .ForMember(dest => dest.assignedUser, opt => opt.MapFrom(src => src.CreatedBy))
               .ForMember(dest => dest.CashCounterNo, opt => opt.MapFrom(src => src.CashCounter != null ? src.CashCounter.CashCounterNo : string.Empty))

               .ForMember(dest => dest.BranchName, opt => opt.MapFrom(src => src.CashCounter != null ? (src.CashCounter.Branch != null ? src.CashCounter.Branch.Description : string.Empty) : string.Empty))
               .ForMember(dest => dest.BranchValue, opt => opt.MapFrom(src => src.CashCounter != null ? src.CashCounter.BranchValue : string.Empty))
               .ForMember(dest => dest.Msg, opt => opt.MapFrom<AppMessageResolver>())
               .ReverseMap()
               .ForMember(x => x.Status, opt => opt.Ignore())
               .ForMember(x => x.CashCounter, opt => opt.Ignore());


        }
    }
}
