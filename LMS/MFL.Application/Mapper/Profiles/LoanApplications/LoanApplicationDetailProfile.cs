using AutoMapper;
using Galaxy.Application.Mapper;
using LMS.Dto;
using LoanMasterModule.Domain;

namespace LoanMasterModule.Application
{
    public class LoanApplicationDetailProfile : Profile
    {
        public LoanApplicationDetailProfile()
        {
            CreateMap<LoanEducationApplicationDetail, LoanEducationApplicationDetailDto>()
                .ForMember(d => d.ApplicantRelationshipDescription, o => o.MapFrom(s => s.ApplicantRelationship != null ? s.ApplicantRelationship.Description : string.Empty))
                .ForMember(d => d.EducationalInstitutionDescription, o => o.MapFrom(s => s.EducationalInstitution != null ? s.EducationalInstitution.Description : string.Empty))
                .ForMember(d => d.TermDescription, o => o.MapFrom(s => s.Term != null ? s.Term.Description : string.Empty))
                .ForMember(d => d.Message, o => o.MapFrom<AppMessageResolver>())
                .ReverseMap()
                .ForMember(d => d.ApplicantRelationship, o => o.Ignore())
                .ForMember(d => d.EducationalInstitution, o => o.Ignore())
                .ForMember(d => d.Term, o => o.Ignore());

            CreateMap<LoanHousingApplicationDetail, LoanHousingApplicationDetailDto>()
                .ForMember(d => d.AssistanceDescription, o => o.MapFrom(s => s.Assistance != null ? s.Assistance.Description : string.Empty))
                .ForMember(d => d.LoanPurposeDescription, o => o.MapFrom(s => s.LoanPurpose != null ? s.LoanPurpose.Description : string.Empty))
                .ForMember(d => d.Message, o => o.MapFrom<AppMessageResolver>())
                .ReverseMap()
                .ForMember(d => d.Assistance, o => o.Ignore())
                .ForMember(d => d.LoanPurpose, o => o.Ignore());

            CreateMap<LoanMedicalApplicationDetail, LoanMedicalApplicationDetailDto>()
                .ForMember(d => d.ApplicantRelationshipDescription, o => o.MapFrom(s => s.ApplicantRelationship != null ? s.ApplicantRelationship.Description : string.Empty))
                .ForMember(d => d.MedicalInstituteDescription, o => o.MapFrom(s => s.MedicalInstitute != null ? s.MedicalInstitute.Description : string.Empty))
                .ForMember(d => d.LoanPurposeDescription, o => o.MapFrom(s => s.LoanPurpose != null ? s.LoanPurpose.Description : string.Empty))
                .ForMember(d => d.Message, o => o.MapFrom<AppMessageResolver>())
                .ReverseMap()
                .ForMember(d => d.ApplicantRelationship, o => o.Ignore())
                .ForMember(d => d.MedicalInstitute, o => o.Ignore())
                .ForMember(d => d.LoanPurpose, o => o.Ignore());

            CreateMap<LoanPersonalApplicationDetail, LoanPersonalApplicationDetailDto>()
                .ForMember(d => d.RequiredForDescription, o => o.MapFrom(s => s.RequiredFor != null ? s.RequiredFor.Description : string.Empty))
                .ForMember(d => d.PurposeDescription, o => o.MapFrom(s => s.Purpose != null ? s.Purpose.Description : string.Empty))
                .ForMember(d => d.Message, o => o.MapFrom<AppMessageResolver>())
                .ReverseMap()
                .ForMember(d => d.RequiredFor, o => o.Ignore())
                .ForMember(d => d.Purpose, o => o.Ignore());

            CreateMap<LoanVehicleApplicationDetail, LoanVehicleApplicationDetailDto>()
                .ForMember(d => d.LoanPurposeDescription, o => o.MapFrom(s => s.LoanPurpose != null ? s.LoanPurpose.Description : string.Empty))
                .ForMember(d => d.VehicleDescription, o => o.MapFrom(s => s.Vehicle != null ? s.Vehicle.Description : string.Empty))
                .ForMember(d => d.VehicleCategoryDescription, o => o.MapFrom(s => s.VehicleCategory != null ? s.VehicleCategory.Description : string.Empty))
                .ForMember(d => d.Message, o => o.MapFrom<AppMessageResolver>())
                .ReverseMap()
                .ForMember(d => d.LoanPurpose, o => o.Ignore())
                .ForMember(d => d.Vehicle, o => o.Ignore())
                .ForMember(d => d.VehicleCategory, o => o.Ignore());

            CreateMap<LoanBusinessApplicationDetail, LoanBusinessApplicationDetailDto>()
                .ForMember(d => d.BusinessDescription, o => o.MapFrom(s => s.Business != null ? s.Business.Description : string.Empty))
                .ForMember(d => d.PurposeDescription, o => o.MapFrom(s => s.Purpose != null ? s.Purpose.Description : string.Empty))
                .ForMember(d => d.Message, o => o.MapFrom<AppMessageResolver>())
                .ReverseMap()
                .ForMember(d => d.Business, o => o.Ignore())
                .ForMember(d => d.Purpose, o => o.Ignore());

            CreateMap<LoanAgricultureApplicationDetail, LoanAgricultureApplicationDetailDto>()
                .ForMember(d => d.Message, o => o.MapFrom<AppMessageResolver>())
                .ReverseMap();

        }
    }
}
