using AutoMapper;
using LMS.Dto;
using LoanMasterModule.Domain;

namespace LoanMasterModule.Application.Mapper.Profiles.LoanApplications
{
    public class LoanEligibilityProfile : Profile
    {
        public LoanEligibilityProfile()
        {
            CreateMap<LoanEligibilityCustomer, LoanEligibilityCustomerDto>().ReverseMap();
            CreateMap<LoanEligibilityCheck, LoanEligibilityCheckDto>().ReverseMap();
        }
    }
}
