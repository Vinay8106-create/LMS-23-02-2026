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
    public class LoanApplicationCheckListRepo : Repository<LoanApplicationCheckList>, ILoanApplicationCheckListRepo
    {
        private readonly LmsDbContext _loanMasterDbContext;
        private readonly IServiceProvider _serviceProvider;
        private readonly IMapper _mapper;

        public LoanApplicationCheckListRepo(LmsDbContext loanMasterDbContext, IServiceProvider serviceProvider, IMapper mapper) : base(loanMasterDbContext)
        {
            _loanMasterDbContext = loanMasterDbContext;
            _serviceProvider = serviceProvider;
            _mapper = mapper;
        }
        public async Task<LoanApplicationCheckList> GetLoanApplicationCheckListByIdAsync(long loanApplicationCheckListId, bool isTracking)
        {
            return await GetByIdAsync(loanApplicationCheckListId, isTracking);
        }

        public async Task<LoanApplicationCheckListSectionDto> GetAllLoanApplicationCheckListByIdAsync(long loanApplicationId)
        {
            var result = await
                (from checkList in _loanMasterDbContext.LoanApplicationCheckLists
                 join user in _loanMasterDbContext.Set<User>()
                     on checkList.CheckedBy equals user.UserLoginId
                     into userJoin
                 from user in userJoin.DefaultIfEmpty()
                 where checkList.LoanApplicationId == loanApplicationId
                 orderby checkList.Id descending
                 select new LoanApplicationCheckListDto
                 {
                     Id = checkList.Id,
                     LoanApplicationId = checkList.LoanApplicationId,
                     LoanApplicantId = checkList.LoanApplicantId,
                     CheckListId = checkList.CheckListId,
                     CheckListValue = checkList.CheckListValue,
                     IsMandatory = checkList.IsMandatory,
                     CheckedValue = checkList.CheckedValue,
                     CheckedBy = checkList.CheckedBy,
                     CheckedDate = checkList.CheckedDate,
                     CheckedByFullName = ConstantWrapper.GetFullName(user)
                 })
                .ToListAsync();


            //        var result = await
            //(from checkList in _loanMasterDbContext.LoanApplicationCheckLists
            //     .AsNoTracking()
            // join user in _loanMasterDbContext.Set<User>()
            //     on checkList.CheckedBy equals user.UserLoginId
            //     into userJoin
            // from user in userJoin.DefaultIfEmpty()
            // where checkList.LoanApplicationId == loanApplicationId
            // orderby checkList.Id descending
            // select new LoanApplicationCheckListDto
            // {
            //     Id = checkList.Id,
            //     LoanApplicationId = checkList.LoanApplicationId,
            //     LoanApplicantId = checkList.LoanApplicantId,
            //     CheckListId = checkList.CheckListId,
            //     CheckListValue = checkList.CheckListValue,
            //     IsMandatory = checkList.IsMandatory,
            //     CheckedValue = checkList.CheckedValue,
            //     CheckedBy = checkList.CheckedBy,
            //     CheckedDate = checkList.CheckedDate,

            //     CheckedByFullName = user != null
            //         ? (user.FirstName ?? "") + " " + (user.LastName ?? "")
            //         : null
            // })
            //.ToListAsync();


            if (result.Count == 0)
                throw new BusinessException("Invalid Loan Application Id");
            return new LoanApplicationCheckListSectionDto
            {
                Items = result
            };
        }

    }
}
