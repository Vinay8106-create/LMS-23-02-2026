using AutoMapper;

using Galaxy.Application.Mapper;
using LMS.Dto.LoanApplications.Model.LoanApplicant;
using LoanMasterModule.Domain;

namespace LoanMasterModule.Application

{

    public class LoanApplicantProfile : Profile

    {

        public LoanApplicantProfile()

        {

            CreateMap<LoanApplicant, LoanApplicantWithAddressDto>()

                .ForMember(d => d.GenderDescription, o => o.MapFrom(s => s.Gender != null ? s.Gender.Description : string.Empty))

                .ForMember(d => d.MaritalStatusDescription, o => o.MapFrom(s => s.MaritalStatus != null ? s.MaritalStatus.Description : string.Empty))

                .ForMember(d => d.CurrentResidenceDescription, o => o.MapFrom(s => s.CurrentResidence != null ? s.CurrentResidence.Description : string.Empty))

                .ForMember(d => d.Address, o => o.MapFrom(s => s.PermanentAddress))

                .ForMember(d => d.Message, o => o.MapFrom<AppMessageResolver>())

                .ReverseMap()

                .ForMember(d => d.Gender, o => o.Ignore())

                .ForMember(d => d.MaritalStatus, o => o.Ignore())

                .ForMember(d => d.CurrentResidence, o => o.Ignore())

                .ForMember(d => d.PermanentAddress, o => o.Ignore());


            CreateMap<LoanApplicantEducation, LoanApplicantEducationDto>().ReverseMap();

            CreateMap<LoanApplicantEducation, LoanApplicantEducation>();

            CreateMap<LoanApplicantEmployment, LoanApplicantEmploymentDto>()

                .ForMember(d => d.DesignationDescription, o => o.MapFrom(s => s.Designation != null ? s.Designation.Description : string.Empty))

                .ForMember(d => d.OccupationDescription, o => o.MapFrom(s => s.Occupation != null ? s.Occupation.Description : string.Empty))

                .ForMember(d => d.Message, o => o.MapFrom<AppMessageResolver>())

                .ReverseMap()

                .ForMember(d => d.Designation, o => o.Ignore())

                .ForMember(d => d.Occupation, o => o.Ignore());

            CreateMap<LoanApplicantEmployment, LoanApplicantEmployment>();

        }

    }

}
