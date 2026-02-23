using AutoMapper;
using Galaxy.Domain.Exceptions;
using Galaxy.Infra;
using LMS.Dto;
using LMS.Persistence;
using LoanMasterModule.Application;
using LoanMasterModule.Domain;
using Microsoft.EntityFrameworkCore;

namespace LoanMasterModule.Infra
{
    public class LoanApplicationFeesRepo : Repository<LoanApplicationFees>, ILoanApplicationFeesRepo
    {
        private readonly LmsDbContext _loanMasterDbContext;
        private readonly IMapper _mapper;

        public LoanApplicationFeesRepo(LmsDbContext loanMasterDbContext, IMapper mapper) : base(loanMasterDbContext)
        {
            _loanMasterDbContext = loanMasterDbContext;
            _mapper = mapper;
        }
        public async Task<LoanApplicationFees> GetLoanApplicationFeesByIdAsync(long loanApplicationFeeId, bool isTracking)
        {
            return await GetByIdAsync(loanApplicationFeeId, isTracking);
        }
        public async Task<LoanApplicationFeesSectionDto> GetAllLoanApplicationFeesByIdAsync(long loanApplicationId)
        {
            var result = await (from applicationFee in _loanMasterDbContext.LoanApplicationFees
                                join masterFee in _loanMasterDbContext.LoanMasterFees
                                on applicationFee.LoanFeeId equals masterFee.Id
                                join configValue in _loanMasterDbContext.ConfigValues
                                on new {
                                    ConfigId = masterFee.FeeCategoryId,
                                    ConfigConstant = masterFee.FeeCategoryValue
                                }
                                equals new {
                                    ConfigId = configValue.ConfigId,
                                    ConfigConstant = configValue.ConfigConstant
                                }
                                into matchingConfigValues
                                from configValue in matchingConfigValues.DefaultIfEmpty()
                                where applicationFee.LoanApplicationId == loanApplicationId
                                orderby applicationFee.Id descending
                                select new LoanApplicationFeesDto
                                {
                                    Id = applicationFee.Id,
                                    LoanApplicationId = applicationFee.LoanApplicationId,
                                    LoanFeeId = applicationFee.LoanFeeId,
                                    FeeAmount = applicationFee.FeeAmount,
                                    IncludeInLoan = applicationFee.IncludeInLoan,
                                    ReceiptNo = applicationFee.ReceiptNo,
                                    FeeCategoryValue = configValue != null ? configValue.ConfigConstant : null,
                                    FeeCategoryDescription = configValue != null ? configValue.Description : null
                                })
                         .ToListAsync();
            if (!result.Any()) throw new BusinessException("Invalid Loan Application Id");

            return new LoanApplicationFeesSectionDto { Items = result };
        }


    }
}
