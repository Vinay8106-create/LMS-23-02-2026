using AutoMapper;
using Galaxy.Application.Mapper;
using LMS.Dto;
using LoanMasterModule.Domain;

namespace LoanMasterModule.Application
{
    public class LoanMasterDraftProfile : Profile
    {
        public LoanMasterDraftProfile()
        {
            #region Loan Master Draft Mapper

            CreateMap<LoanMasterDraft, LoanMasterDraftDto>()
                    .ForMember(des => des.LoanType, opt => opt.MapFrom(src => src.LoanType != null ? src.LoanType.Description : string.Empty))
                    .ForMember(des => des.LoanMasterStatus, opt => opt.MapFrom(src => src.LoanMasterStatus != null ? src.LoanMasterStatus.Description : string.Empty))
                    .ForMember(des => des.DraftStatus, opt => opt.MapFrom(src => src.DraftStatus != null ? src.DraftStatus.Description : string.Empty))
                    .ForMember(d => d.Message, o => o.MapFrom<AppMessageResolver>())
                    .ReverseMap()
                    .ForMember(s => s.LoanMasterStatus, o => o.Ignore())
                    .ForMember(s => s.DraftStatus, o => o.Ignore())
                    .ForMember(s => s.LoanType, o => o.Ignore());

            CreateMap<LoanMasterDraftDetail, LoanMasterDraftDetailDto>()
                    .ForMember(des => des.ApplicationType, opt => opt.MapFrom(src => src.ApplicationType != null ? src.ApplicationType.Description : string.Empty))
                    .ForMember(des => des.ApplicationSubType, opt => opt.MapFrom(src => src.ApplicationSubType != null ? src.ApplicationSubType.Description : string.Empty))
                    .ForMember(des => des.InterestCalculationType, opt => opt.MapFrom(src => src.InterestCalculationType != null ? src.InterestCalculationType.Description : string.Empty))
                    .ForMember(des => des.MemberType, opt => opt.MapFrom(src => src.MemberType != null ? src.MemberType.Description : string.Empty))
                    .ForMember(d => d.Message, o => o.MapFrom<AppMessageResolver>())
                    .ReverseMap()
                    .ForMember(s => s.ApplicationType, o => o.Ignore())
                    .ForMember(s => s.ApplicationSubType, o => o.Ignore())
                    .ForMember(s => s.InterestCalculationType, o => o.Ignore())
                    .ForMember(s => s.MemberType, o => o.Ignore());

            CreateMap<LoanMasterFeeDraft, LoanMasterFeeDraftDto>()
                    .ForMember(des => des.LoanApplicationType, opt => opt.MapFrom(src => src.LoanApplicationType != null ? src.LoanApplicationType.Description : string.Empty))
                    .ForMember(des => des.FeeCategory, opt => opt.MapFrom(src => src.FeeCategory != null ? src.FeeCategory.Description : string.Empty))
                    .ForMember(des => des.FrequencyType, opt => opt.MapFrom(src => src.FrequencyType != null ? src.FrequencyType.Description : string.Empty))
                    .ForMember(des => des.LoanApplicationSubType, opt => opt.MapFrom(src => src.LoanApplicationSubType != null ? src.LoanApplicationSubType.Description : string.Empty))
                    .ForMember(des => des.MemberType, opt => opt.MapFrom(src => src.MemberType != null ? src.MemberType.Description : string.Empty))
                    .ForMember(d => d.Message, o => o.MapFrom<AppMessageResolver>())
                    .ReverseMap()
                    .ForMember(s => s.LoanApplicationType, o => o.Ignore())
                    .ForMember(s => s.FeeCategory, o => o.Ignore())
                    .ForMember(s => s.FrequencyType, o => o.Ignore())
                    .ForMember(s => s.LoanApplicationSubType, o => o.Ignore())
                    .ForMember(s => s.MemberType, o => o.Ignore());

            CreateMap<LoanMasterDocumentDraft, LoanMasterDocumentDraftDto>()
                    .ForMember(des => des.LoanApplicationType, opt => opt.MapFrom(src => src.LoanApplicationType != null ? src.LoanApplicationType.Description : string.Empty))
                    .ForMember(des => des.DocumentType, opt => opt.MapFrom(src => src.DocumentType != null ? src.DocumentType.Description : string.Empty))
                    .ForMember(des => des.StatusType, opt => opt.MapFrom(src => src.StatusType != null ? src.StatusType.Description : string.Empty))
                    .ForMember(des => des.LoanApplicationSubType, opt => opt.MapFrom(src => src.LoanApplicationSubType != null ? src.LoanApplicationSubType.Description : string.Empty))
                    .ForMember(des => des.MemberType, opt => opt.MapFrom(src => src.MemberType != null ? src.MemberType.Description : string.Empty))
                    .ForMember(d => d.Message, o => o.MapFrom<AppMessageResolver>())
                    .ReverseMap()
                    .ForMember(s => s.LoanApplicationType, o => o.Ignore())
                    .ForMember(s => s.DocumentType, o => o.Ignore())
                    .ForMember(s => s.StatusType, o => o.Ignore())
                    .ForMember(s => s.LoanApplicationSubType, o => o.Ignore())
                    .ForMember(s => s.MemberType, o => o.Ignore());


            CreateMap<LoanMasterCheckListDraft, LoanMasterCheckListDraftDto>()
                    .ForMember(des => des.LoanApplicationType, opt => opt.MapFrom(src => src.LoanApplicationType != null ? src.LoanApplicationType.Description : string.Empty))
                    .ForMember(des => des.CheckListType, opt => opt.MapFrom(src => src.CheckListType != null ? src.CheckListType.Description : string.Empty))
                    .ForMember(des => des.StatusType, opt => opt.MapFrom(src => src.StatusType != null ? src.StatusType.Description : string.Empty))
                    .ForMember(des => des.LoanApplicationSubType, opt => opt.MapFrom(src => src.LoanApplicationSubType != null ? src.LoanApplicationSubType.Description : string.Empty))
                    .ForMember(des => des.MemberType, opt => opt.MapFrom(src => src.MemberType != null ? src.MemberType.Description : string.Empty))
                    .ForMember(d => d.Message, o => o.MapFrom<AppMessageResolver>())
                    .ReverseMap()
                    .ForMember(s => s.LoanApplicationType, o => o.Ignore())
                    .ForMember(s => s.CheckListType, o => o.Ignore())
                    .ForMember(s => s.StatusType, o => o.Ignore())
                    .ForMember(s => s.LoanApplicationSubType, o => o.Ignore())
                    .ForMember(s => s.MemberType, o => o.Ignore());

            CreateMap<LoanMasterAmountTypeDraft, LoanMasterAmountTypeDraftDto>()
                    .ForMember(des => des.LoanApplicationType, opt => opt.MapFrom(src => src.LoanApplicationType != null ? src.LoanApplicationType.Description : string.Empty))
                    .ForMember(des => des.LoanAmountRefType, opt => opt.MapFrom(src => src.LoanAmountRefType != null ? src.LoanAmountRefType.Description : string.Empty))
                    .ForMember(des => des.LoanApplicationSubType, opt => opt.MapFrom(src => src.LoanApplicationSubType != null ? src.LoanApplicationSubType.Description : string.Empty))
                    .ForMember(des => des.MemberType, opt => opt.MapFrom(src => src.MemberType != null ? src.MemberType.Description : string.Empty))
                    .ForMember(d => d.Message, o => o.MapFrom<AppMessageResolver>())
                    .ReverseMap()
                    .ForMember(s => s.LoanApplicationType, o => o.Ignore())
                    .ForMember(s => s.LoanAmountRefType, o => o.Ignore())
                    .ForMember(s => s.LoanApplicationSubType, o => o.Ignore())
                    .ForMember(s => s.MemberType, o => o.Ignore())
                    .ForMember(s => s.MemberType, o => o.Ignore());

            CreateMap<LoanMasterDraftNotes, NotesDetail>()
                    .ForMember(des => des.Status, opt => opt.MapFrom(src => src.Status != null ? src.Status.Description : string.Empty))
                    .ForMember(des => des.ForeignKey, opt => opt.MapFrom(src => src.LoanMasterDraftId))
                    .ForMember(d => d.Message, o => o.MapFrom<AppMessageResolver>())
                    .ReverseMap()
                    .ForMember(s => s.Status, o => o.Ignore());

            CreateMap<LoanMasterDraftAssignedOfficer, AssignedOfficer>()
                    .ForMember(des => des.Status, opt => opt.MapFrom(src => src.Status != null ? src.Status.Description : string.Empty))
                    .ForMember(des => des.Branch, opt => opt.MapFrom(src => src.Branch != null ? src.Branch.Description : string.Empty))
                    .ForMember(d => d.Message, o => o.MapFrom<AppMessageResolver>())
                    .ReverseMap()
                    .ForMember(s => s.Status, o => o.Ignore())
                    .ForMember(s => s.Branch, o => o.Ignore());

            CreateMap<LoanMasterDraftStatusHistory, StatusHistory>()
                    .ForMember(des => des.Status, opt => opt.MapFrom(src => src.Status != null ? src.Status.Description : string.Empty))
                    .ForMember(d => d.Message, o => o.MapFrom<AppMessageResolver>())
                    .ReverseMap()
                    .ForMember(s => s.Status, o => o.Ignore());

            CreateMap<LoanMasterDraftAssignedOfficer, LoanMasterDraftAssignedOfficer>();
            CreateMap<LoanMasterDraft, LoanMasterDraft>();
            CreateMap<LoanMasterDraftDetail, LoanMasterDraftDetail>();
            CreateMap<LoanMasterFeeDraft, LoanMasterFeeDraft>();
            CreateMap<LoanMasterDocumentDraft, LoanMasterDocumentDraft>();
            CreateMap<LoanMasterCheckListDraft, LoanMasterCheckListDraft>();
            CreateMap<LoanMasterAmountTypeDraft, LoanMasterAmountTypeDraft>();
            CreateMap<LoanMasterDraftNotes, LoanMasterDraftNotes>();
            CreateMap<LoanMasterDraftStatusHistory, LoanMasterDraftStatusHistory>();
            CreateMap<LoanMasterDraftAssignedOfficer, LoanMasterDraftAssignedOfficer>();
            CreateMap<LoanMasterDraftEmailHistory, LoanMasterDraftEmailHistory>();

            #endregion

            #region Loan Master
            CreateMap<LoanMaster, LoanMasterDto>()
                    .ForMember(des => des.LoanType, opt => opt.MapFrom(src => src.LoanType != null ? src.LoanType.Description : string.Empty))
                    .ForMember(des => des.LoanMasterStatus, opt => opt.MapFrom(src => src.LoanMasterStatus != null ? src.LoanMasterStatus.Description : string.Empty))
                    .ForMember(d => d.Message, o => o.MapFrom<AppMessageResolver>())
                    .ReverseMap()
                    .ForMember(s => s.LoanMasterStatus, o => o.Ignore())
                    .ForMember(s => s.LoanType, o => o.Ignore());

            CreateMap<LoanMasterDetail, LoanMasterDetailDto>()
                    .ForMember(des => des.LoanApplicationType, opt => opt.MapFrom(src => src.LoanApplicationType != null ? src.LoanApplicationType.Description : string.Empty))
                    .ForMember(des => des.LoanApplicationSubType, opt => opt.MapFrom(src => src.LoanApplicationSubType != null ? src.LoanApplicationSubType.Description : string.Empty))
                    .ForMember(des => des.InterestCalculationType, opt => opt.MapFrom(src => src.InterestCalculationType != null ? src.InterestCalculationType.Description : string.Empty))
                    .ForMember(des => des.MemberType, opt => opt.MapFrom(src => src.MemberType != null ? src.MemberType.Description : string.Empty))
                    .ForMember(d => d.Message, o => o.MapFrom<AppMessageResolver>())
                    .ReverseMap()
                    .ForMember(s => s.LoanApplicationType, o => o.Ignore())
                    .ForMember(s => s.LoanApplicationSubType, o => o.Ignore())
                    .ForMember(s => s.InterestCalculationType, o => o.Ignore())
                    .ForMember(s => s.MemberType, o => o.Ignore());

            CreateMap<LoanMasterFee, LoanMasterFeeDto>()
                   .ForMember(des => des.LoanApplicationType, opt => opt.MapFrom(src => src.LoanApplicationType != null ? src.LoanApplicationType.Description : string.Empty))
                   .ForMember(des => des.FeeCategory, opt => opt.MapFrom(src => src.FeeCategory != null ? src.FeeCategory.Description : string.Empty))
                   .ForMember(des => des.FrequencyType, opt => opt.MapFrom(src => src.FrequencyType != null ? src.FrequencyType.Description : string.Empty))
                   .ForMember(des => des.LoanApplicationSubType, opt => opt.MapFrom(src => src.LoanApplicationSubType != null ? src.LoanApplicationSubType.Description : string.Empty))
                   .ForMember(des => des.MemberType, opt => opt.MapFrom(src => src.MemberType != null ? src.MemberType.Description : string.Empty))
                   .ForMember(d => d.Message, o => o.MapFrom<AppMessageResolver>())
                   .ReverseMap()
                   .ForMember(s => s.LoanApplicationType, o => o.Ignore())
                   .ForMember(s => s.FeeCategory, o => o.Ignore())
                   .ForMember(s => s.FrequencyType, o => o.Ignore())
                   .ForMember(s => s.LoanApplicationSubType, o => o.Ignore())
                   .ForMember(s => s.MemberType, o => o.Ignore());

            CreateMap<LoanMasterDocument, LoanMasterDocumentDto>()
                   .ForMember(des => des.LoanApplicationType, opt => opt.MapFrom(src => src.LoanApplicationType != null ? src.LoanApplicationType.Description : string.Empty))
                   .ForMember(des => des.DocumentType, opt => opt.MapFrom(src => src.DocumentType != null ? src.DocumentType.Description : string.Empty))
                   .ForMember(des => des.StatusType, opt => opt.MapFrom(src => src.StatusType != null ? src.StatusType.Description : string.Empty))
                   .ForMember(des => des.LoanApplicationSubType, opt => opt.MapFrom(src => src.LoanApplicationSubType != null ? src.LoanApplicationSubType.Description : string.Empty))
                   .ForMember(des => des.MemberType, opt => opt.MapFrom(src => src.MemberType != null ? src.MemberType.Description : string.Empty))
                   .ForMember(d => d.Message, o => o.MapFrom<AppMessageResolver>())
                   .ReverseMap()
                   .ForMember(s => s.LoanApplicationType, o => o.Ignore())
                   .ForMember(s => s.DocumentType, o => o.Ignore())
                   .ForMember(s => s.StatusType, o => o.Ignore())
                   .ForMember(s => s.LoanApplicationSubType, o => o.Ignore())
                   .ForMember(s => s.MemberType, o => o.Ignore());

            CreateMap<LoanMasterCheckList, LoanMasterCheckListDto>()
                    .ForMember(des => des.LoanApplicationType, opt => opt.MapFrom(src => src.LoanApplicationType != null ? src.LoanApplicationType.Description : string.Empty))
                    .ForMember(des => des.CheckListType, opt => opt.MapFrom(src => src.CheckListType != null ? src.CheckListType.Description : string.Empty))
                    .ForMember(des => des.StatusType, opt => opt.MapFrom(src => src.StatusType != null ? src.StatusType.Description : string.Empty))
                    .ForMember(des => des.LoanApplicationSubType, opt => opt.MapFrom(src => src.LoanApplicationSubType != null ? src.LoanApplicationSubType.Description : string.Empty))
                    .ForMember(des => des.MemberType, opt => opt.MapFrom(src => src.MemberType != null ? src.MemberType.Description : string.Empty))
                    .ForMember(d => d.Message, o => o.MapFrom<AppMessageResolver>())
                    .ReverseMap()
                    .ForMember(s => s.LoanApplicationType, o => o.Ignore())
                    .ForMember(s => s.CheckListType, o => o.Ignore())
                    .ForMember(s => s.StatusType, o => o.Ignore())
                    .ForMember(s => s.LoanApplicationSubType, o => o.Ignore())
                    .ForMember(s => s.MemberType, o => o.Ignore());

            CreateMap<LoanMasterAmountType, LoanMasterAmountTypeDto>()
                   .ForMember(des => des.LoanApplicationType, opt => opt.MapFrom(src => src.LoanApplicationType != null ? src.LoanApplicationType.Description : string.Empty))
                   .ForMember(des => des.LoanAmountRefType, opt => opt.MapFrom(src => src.LoanAmountRefType != null ? src.LoanAmountRefType.Description : string.Empty))
                   .ForMember(des => des.LoanApplicationSubType, opt => opt.MapFrom(src => src.LoanApplicationSubType != null ? src.LoanApplicationSubType.Description : string.Empty))
                   .ForMember(des => des.MemberType, opt => opt.MapFrom(src => src.MemberType != null ? src.MemberType.Description : string.Empty))
                   .ForMember(d => d.Message, o => o.MapFrom<AppMessageResolver>())
                   .ReverseMap()
                   .ForMember(s => s.LoanApplicationType, o => o.Ignore())
                   .ForMember(s => s.LoanAmountRefType, o => o.Ignore())
                   .ForMember(s => s.LoanApplicationSubType, o => o.Ignore())
                   .ForMember(s => s.MemberType, o => o.Ignore())
                   .ForMember(s => s.MemberType, o => o.Ignore());

            CreateMap<LoanMaster, LoanMaster>();
            CreateMap<LoanMasterDetail, LoanMasterDetail>();
            CreateMap<LoanMasterFee, LoanMasterFee>();
            CreateMap<LoanMasterDocument, LoanMasterDocument>();
            CreateMap<LoanMasterCheckList, LoanMasterCheckList>();
            CreateMap<LoanMasterAmountType, LoanMasterAmountType>();
            #endregion
        }
    }
}
