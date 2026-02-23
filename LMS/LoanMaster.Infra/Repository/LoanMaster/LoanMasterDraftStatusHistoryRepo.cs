using AutoMapper;
using Galaxy.Domain.Models;
using Galaxy.Dto;
using Galaxy.Infra;
using LMS.Dto;
using LMS.Persistence;
using LMS.Utility;
using LoanMasterModule.Application;
using LoanMasterModule.Domain;
using Microsoft.EntityFrameworkCore;

namespace LoanMasterModule.Infra
{
    public class LoanMasterDraftStatusHistoryRepo : Repository<LoanMasterDraftStatusHistory>, ILoanMasterDraftStatusHistoryRepo
    {
        private readonly LmsDbContext _dbContext;
        private readonly IServiceProvider _serviceProvider;
        private readonly IMapper _mapper;
        public LoanMasterDraftStatusHistoryRepo(LmsDbContext context, IServiceProvider serviceProvider, IMapper mapper) : base(context)
        {
            _dbContext = context;
            _serviceProvider = serviceProvider;
            _mapper = mapper;
        }

        public async Task<StatusHistorySectionDto> GetAllLoanMasterDraftStatusHistoryById(long loanMasterDraftId)
        {
            var items = await (from statusHistory in _dbContext.LoanMasterDraftStatusHistories
                               join user in _dbContext.Set<User>()
                               on statusHistory.ChangedBy equals user.UserLoginId
                               into userJoin
                               from user in userJoin.DefaultIfEmpty()
                               join status in _dbContext.ConfigValues
                               on new {
                                   ConfigId = statusHistory.StatusId,
                                   ConfigConstant = statusHistory.StatusValue
                               }
                               equals new {
                                   ConfigId = status.ConfigId,
                                   ConfigConstant = status.ConfigConstant
                               }
                               into statusJoin
                               from status in statusJoin.DefaultIfEmpty()
                               where statusHistory.LoanMasterDraftId == loanMasterDraftId
                               orderby statusHistory.Id descending
                               select new StatusHistory
                               {
                                   Id = statusHistory.Id,
                                   ForeignKey = statusHistory.LoanMasterDraftId,
                                   StatusId = statusHistory.StatusId,
                                   StatusValue = statusHistory.StatusValue,
                                   Status = status.Description,
                                   ChangedBy = statusHistory.ChangedBy,
                                   ChangedByFullName = ConstantWrapper.GetFullName(user),
                                   ChangedDate = statusHistory.ChangedDate,
                               })
                               .ToListAsync();

            var result = new StatusHistorySectionDto
            {
                Items = items
            };

            if (!items.Any())
            {
                result.Message!.InfoMessage = new uMessageDto
                {
                    MsgType = MessageTypeDescription.Information,
                    Msg = "No records found."
                };
            }

            return result;
        }
    }
}
