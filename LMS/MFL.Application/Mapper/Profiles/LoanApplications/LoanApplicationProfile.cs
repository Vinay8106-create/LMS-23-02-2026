using AutoMapper;
using Galaxy.Application.Mapper;
using LMS.Dto;
using LMS.Dto.LoanApplications.Model.LoanApplication;
using LoanMasterModule.Domain;

namespace LoanMasterModule.Application
{
    public class LoanApplicationProfile : Profile
    {
        public LoanApplicationProfile()
        {

            #region Loan Application

            CreateMap<LoanApplication, LoanApplicationDto>()
                .ForMember(des => des.ApplicationType, opt => opt.MapFrom(src => src.ApplicationType != null ? src.ApplicationType.Description : string.Empty))
                .ForMember(des => des.ApplicationStatus, opt => opt.MapFrom(src => src.ApplicationStatus != null ? src.ApplicationStatus.Description : string.Empty))
                .ForMember(des => des.LoanApplicationCategory, opt => opt.MapFrom(src => src.LoanApplicationCategory != null ? src.LoanApplicationCategory.Description : string.Empty))
                .ForMember(des => des.ReceivedMode, opt => opt.MapFrom(src => src.ReceivedMode != null ? src.ReceivedMode.Description : string.Empty))
                .ForMember(des => des.InterestCalculationType, opt => opt.MapFrom(src => src.InterestCalculationType != null ? src.InterestCalculationType.Description : string.Empty))
                .ForMember(des => des.ApplicationSubType, opt => opt.MapFrom(src => src.ApplicationSubType != null ? src.ApplicationSubType.Description : string.Empty))
                .ForMember(des => des.MemberType, opt => opt.MapFrom(src => src.MemberType != null ? src.MemberType.Description : string.Empty))
                .ForMember(des => des.Message, opt => opt.MapFrom<AppMessageResolver>())
                .ReverseMap()
                .ForMember(src => src.ApplicationType, opt => opt.Ignore())
                .ForMember(src => src.ApplicationStatus, opt => opt.Ignore())
                .ForMember(src => src.LoanApplicationCategory, opt => opt.Ignore())
                .ForMember(src => src.ReceivedMode, opt => opt.Ignore())
                .ForMember(src => src.ApplicationSubType, opt => opt.Ignore())
                .ForMember(src => src.MemberType, opt => opt.Ignore())
                .ForMember(src => src.InterestCalculationType, opt => opt.Ignore());


            CreateMap<LoanApplicationNotes, ApplicationNotesDetail>()
                    .ForMember(des => des.Status, opt => opt.MapFrom(src => src.Status != null ? src.Status.Description : string.Empty))
                    .ForMember(d => d.Message, o => o.MapFrom<AppMessageResolver>())
                    .ReverseMap()
                    .ForMember(s => s.Status, o => o.Ignore());


            CreateMap<LoanApplicationDocuments, LoanApplicationDocumentsDto>()
            .ForMember(d => d.DocumentTypeDescription, o => o.MapFrom(s => s.DocumentType != null ? s.DocumentType.Description : string.Empty))
            .ForMember(d => d.Message, o => o.MapFrom<AppMessageResolver>())
            .ReverseMap()
            .ForMember(d => d.DocumentType, o => o.Ignore());

            CreateMap<LoanApplicationDocuments, UploadLoanApplicationDocumentDto>().ReverseMap();


            CreateMap<LoanApplication, LoanApplication>();
            CreateMap<LoanApplicationDocuments, LoanApplicationDocuments>();
            CreateMap<LoanApplicationCheckList, LoanApplicationCheckListDto>();
            CreateMap<LoanApplicationFees, LoanApplicationFeesDto>().ReverseMap();
            #endregion

            #region Loan Application Progressive Payment
            CreateMap<LoanApplicationProgressivePayment, LoanApplicationProgressivePaymentDto>()
                .ForMember(des => des.PaymentMode, opt => opt.MapFrom(src => src.PaymentMode != null ? src.PaymentMode.Description : string.Empty))
                .ForMember(des => des.AccountType, opt => opt.MapFrom(src => src.AccountType != null ? src.AccountType.Description : string.Empty))
                .ForMember(des => des.CurrencyType, opt => opt.MapFrom(src => src.CurrencyType != null ? src.CurrencyType.Description : string.Empty))
                .ForMember(des => des.Message, opt => opt.MapFrom<AppMessageResolver>())
                .ReverseMap()
                .ForMember(src => src.PaymentMode, opt => opt.Ignore())
                .ForMember(src => src.AccountType, opt => opt.Ignore())
                .ForMember(src => src.CurrencyType, opt => opt.Ignore());

            #endregion
        }
    }
}