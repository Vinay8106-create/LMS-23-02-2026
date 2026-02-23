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
    public class LoanApplicationNotesRepo : Repository<LoanApplicationNotes>, ILoanApplicationNotesRepo
    {
        private readonly LmsDbContext _dbContext;
        private readonly IMapper _mapper;
        public LoanApplicationNotesRepo(LmsDbContext context, IMapper mapper) : base(context)
        {
            _dbContext = context;
            _mapper = mapper;
        }

        public async Task<ApplicationNotesDetailSectionDto> GetAllLoanApplicationNotesById(long loanApplicationId)
        {
            var items = await (from notes in _dbContext.LoanApplicationNotes
                               join user in _dbContext.Set<User>()
                               on notes.EnteredBy equals user.UserLoginId
                               into userJoin
                               from user in userJoin.DefaultIfEmpty()
                               join status in _dbContext.ConfigValues
                               on new { ConfigId = notes.StatusId, ConfigConstant = notes.StatusValue }
                               equals new { ConfigId = status.ConfigId, ConfigConstant = status.ConfigConstant }
                               into statusJoin
                               from status in statusJoin.DefaultIfEmpty()
                               where notes.LoanApplicationId == loanApplicationId
                               orderby notes.Id descending
                               select new ApplicationNotesDetail
                               {
                                   LoanApplicationId = notes.LoanApplicationId,
                                   Notes = notes.Notes,
                                   EnteredBy = notes.EnteredBy,
                                   EnteredByFullName = ConstantWrapper.GetFullName(user),
                                   EnteredDate = notes.EnteredDate,
                                   StatusId = notes.StatusId,
                                   StatusValue = notes.StatusValue,
                                   Status = status.Description
                               })
                               .ToListAsync();
            if (!items.Any()) throw new BusinessException("No matching records");
            return new ApplicationNotesDetailSectionDto
            {
                Items = items,
            };
        }
    }
}
