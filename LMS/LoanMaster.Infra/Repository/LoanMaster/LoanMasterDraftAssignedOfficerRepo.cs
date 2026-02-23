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
    public class LoanMasterDraftAssignedOfficerRepo : Repository<LoanMasterDraftAssignedOfficer>, ILoanMasterDraftAssignedOfficerRepo
    {
        private readonly LmsDbContext _dbContext;
        private readonly IServiceProvider _serviceProvider;
        private readonly IMapper _mapper;
        public LoanMasterDraftAssignedOfficerRepo(LmsDbContext context, IServiceProvider serviceProvider, IMapper mapper) : base(context)
        {
            _dbContext = context;
            _serviceProvider = serviceProvider;
            _mapper = mapper;
        }

        public async Task<AssignedOfficerSectionDto> GetAllLoanMasterDraftAssignedOfficerById(long loanMasterDraftId)
        {
            var items = await (from assignedOfficer in _dbContext.LoanMasterDraftAssignedOfficers
                               join assignedByUser in _dbContext.Set<User>()
                               on assignedOfficer.AssignedByTheOfficer equals assignedByUser.UserLoginId
                               into userByJoin
                               from assignedByUser in userByJoin.DefaultIfEmpty()
                               join assignedToUser in _dbContext.Set<User>()
                               on assignedOfficer.AssignedToTheOfficer equals assignedToUser.UserLoginId
                               into userToJoin
                               from assignedToUser in userToJoin.DefaultIfEmpty()
                               join status in _dbContext.ConfigValues
                               on new {
                                   ConfigId = assignedOfficer.StatusId,
                                   ConfigConstant = assignedOfficer.StatusValue
                               }
                               equals new {
                                   ConfigId = status.ConfigId,
                                   ConfigConstant = status.ConfigConstant
                               }
                               into statusJoin
                               from status in statusJoin.DefaultIfEmpty()

                               join branch in _dbContext.ConfigValues
                               on new {
                                   ConfigId = assignedOfficer.BranchId ?? 0,
                                   ConfigConstant = assignedOfficer.BranchValue
                               }
                               equals new {
                                   ConfigId = branch.ConfigId,
                                   ConfigConstant = branch.ConfigConstant
                               }
                               into branchJoin
                               from branch in branchJoin.DefaultIfEmpty()
                               where assignedOfficer.LoanMasterDraftId == loanMasterDraftId
                               orderby assignedOfficer.Id descending
                               select new AssignedOfficer
                               {
                                   Id = assignedOfficer.Id,
                                   ForeignKey = assignedOfficer.LoanMasterDraftId,
                                   AssignedToTheOfficer = assignedOfficer.AssignedToTheOfficer,
                                   AssignedToFullName = ConstantWrapper.GetFullName(assignedToUser),
                                   AssignedByTheOfficer = assignedOfficer.AssignedByTheOfficer,
                                   AssignedByFullName = ConstantWrapper.GetFullName(assignedByUser),
                                   StatusId = assignedOfficer.StatusId,
                                   StatusValue = assignedOfficer.StatusValue,
                                   Status = status.Description,
                                   BranchId = assignedOfficer.BranchId,
                                   BranchValue = assignedOfficer.BranchValue,
                                   Branch = branch.Description,
                                   AssignedDate = assignedOfficer.AssignedDate
                               })
                               .ToListAsync();
            if (items.Count == 0) throw new BusinessException("No Result");
            return new AssignedOfficerSectionDto
            {
                Items = items
            };
        }
    }
}
