using AutoMapper;
using Finance.Domain;
using Galaxy.Application.Mapper;
using LMS.Dto;
using LMS.Utility;

namespace Finance.Application
{
    public class CreditMemoProfile : Profile
    {
        public CreditMemoProfile()
        {
            CreateMap<CreditMemo, CreditMemoHeaderInformationDto>()
                .ForMember(dest => dest.CreditMemoStatusDescription, opt => opt.MapFrom(s => s.Status != null ? s.Status.Description : string.Empty))
                .ForMember(dest => dest.RemittanceId, opt => opt.MapFrom(src => src.RemittanceId))
                .ForMember(dest => dest.Msg, opt => opt.MapFrom<AppMessageResolver>())
                .ReverseMap()
                .ForMember(x => x.CreditMemoStatusId, opt => opt.Ignore())
                .ForMember(x => x.Status, opt => opt.Ignore())
                .ForMember(x => x.CurrencyId, opt => opt.Ignore())
                .ForMember(x => x.Currency, opt => opt.Ignore());


            CreateMap<CreditMemoNotes, NoteDetails>()
               .ForMember(dest => dest.ForeignKey, opt => opt.MapFrom(src => src.CreditMemoId))
               .ForMember(dest => dest.Content, opt => opt.MapFrom(src => src.Notes))
               .ForMember(dest => dest.StatusCode, opt => opt.MapFrom(src => src.CreditMemoStatusValue))
               .ForMember(dest => dest.StatusDescription, opt => opt.MapFrom(src => src.CreditMemoStatus != null ? src.CreditMemoStatus.Description : string.Empty))
               .ForMember(dest => dest.EntryDate, opt => opt.MapFrom(src => src.EnteredDate))
               .ForMember(dest => dest.EnteredBy, opt => opt.MapFrom(src => ConversionWrapper.GetFullName(src.Entereduser)))
               .ForMember(dest => dest.Msg, opt => opt.MapFrom<AppMessageResolver>());


            CreateMap<NoteDetails, CreditMemoNotes>()
                .ForMember(dest => dest.CreditMemoId, opt => opt.MapFrom(src => src.ForeignKey))
                .ForMember(dest => dest.Notes, opt => opt.MapFrom(src => src.Content))
                .ForMember(dest => dest.CreditMemoStatusValue, opt => opt.MapFrom(src => src.StatusCode))
                .ForMember(dest => dest.EnteredDate, opt => opt.MapFrom(src => src.EntryDate))
                .ForMember(dest => dest.EnteredBy, opt => opt.MapFrom(src => src.EnteredBy))
                .ForMember(dest => dest.Entereduser, opt => opt.Ignore())
                .ForMember(dest => dest.Id, opt => opt.Ignore());

            CreateMap<CreditMemoAssignedOfficerHistory, AssignedOfficerDetails>()
                 .ForMember(dest => dest.ApplicationId, opt => opt.MapFrom(src => src.CreditMemoId))
                .ForMember(dest => dest.StatusCode, opt => opt.MapFrom(src => src.CreditMemoStatusValue))
                .ForMember(dest => dest.AssignmentDate, opt => opt.MapFrom(src => src.AssignedDate))
                .ForMember(dest => dest.StatusDescription, opt => opt.MapFrom(src => src.CreditMemoStatus != null ? src.CreditMemoStatus.Description : string.Empty));
        }
    }
}
