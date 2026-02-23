using AutoMapper;
using Galaxy.Domain.Exceptions;
using Galaxy.Domain.Models;
using Galaxy.Infra;
using LMS.Dto;
using LMS.Persistence;
using LMS.Utility;
using LoanMasterModule.Application;
using LoanMasterModule.Domain;
using Microsoft.EntityFrameworkCore;


namespace LoanMasterModule.Infra
{
    public class LoanMasterDraftNotesRepo : Repository<LoanMasterDraftNotes>, ILoanMasterDraftNotesRepo
    {
        private readonly LmsDbContext _dbContext;
        private readonly IServiceProvider _serviceProvider;
        private readonly IMapper _mapper;
        public LoanMasterDraftNotesRepo(LmsDbContext context, IServiceProvider serviceProvider, IMapper mapper) : base(context)
        {
            _dbContext = context;
            _serviceProvider = serviceProvider;
            _mapper = mapper;
        }

        public async Task<NotesDetailSectionDto> GetAllLoanMasterDraftNotesById(long loanMasterDraftId)
        {
            var items = await (from draftNotes in _dbContext.LoanMasterDraftNotes
                               join user in _dbContext.Set<User>()
                               on draftNotes.EnteredBy equals user.UserLoginId
                               into userJoin
                               from user in userJoin.DefaultIfEmpty()
                               join configValue in _dbContext.ConfigValues
                               on new {
                                   ConfigId = draftNotes.StatusId,
                                   ConfigConstant = draftNotes.StatusValue
                               }
                               equals new {
                                   ConfigId = configValue.ConfigId,
                                   ConfigConstant = configValue.ConfigConstant
                               }
                               into matchingConfigValues
                               from configValue in matchingConfigValues.DefaultIfEmpty()
                               where draftNotes.LoanMasterDraftId == loanMasterDraftId
                               orderby draftNotes.Id descending
                               select new NotesDetail
                               {
                                   Id = draftNotes.Id,
                                   ForeignKey = draftNotes.LoanMasterDraftId,
                                   Notes = draftNotes.Notes,
                                   EnteredBy = draftNotes.EnteredBy,
                                   EnteredByFullName = ConstantWrapper.GetFullName(user),
                                   EnteredDate = draftNotes.EnteredDate,
                                   StatusId = draftNotes.StatusId,
                                   StatusValue = draftNotes.StatusValue,
                                   Status = configValue.Description
                               })
                               .ToListAsync();

            if (items.Count == 0)
                throw new BusinessException("Invalid Loan Application Id");
            return new NotesDetailSectionDto
            {
                Items = items
            };
        }
    }
}
