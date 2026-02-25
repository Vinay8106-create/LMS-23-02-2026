using AutoMapper;
using Galaxy.Domain.Models;
using Galaxy.Infra;
using Galaxy.Utility;
using LMS.Constants;
using LMS.Dto;
using LMS.Persistence;
using LoanMasterModule.Application;
using LoanMasterModule.Domain;
using Microsoft.EntityFrameworkCore;

namespace LoanMasterModule.Infra
{
    public class LoanApplicationRepo : Repository<LoanApplication>, ILoanApplicationRepo
    {
        private readonly LmsDbContext _dbContext;
        private readonly IServiceProvider _serviceProvider;
        private readonly IMapper _mapper;
        public LoanApplicationRepo(LmsDbContext context, IServiceProvider serviceProvider, IMapper mapper) : base(context)
        {
            _dbContext = context;
            _serviceProvider = serviceProvider;
            _mapper = mapper;
        }
        static SemaphoreSlim _applicationRefnoLock = new SemaphoreSlim(1, 1);
        public async Task<LoanApplication> GetLoanApplicationById(long loanApplicationId, bool isTracking)
        {
            return await GetByIdAsync(loanApplicationId, isTracking);
        }
        public async Task<LoanApplicationDto> GetLoanApplicationWithLoanMasterDetailsById(long loanApplicationId)
        {

            var result = await (
            from loan in _dbContext.LoanApplications.AsNoTracking()

            join master in _dbContext.LoanMasters
            on loan.LoanMasterId equals master.Id
            into masterJoin
            from master in masterJoin.DefaultIfEmpty()

            join detail in _dbContext.LoanMasterDetails
            on master.Id equals detail.LoanMasterId
            into detailJoin
            from detail in detailJoin.DefaultIfEmpty()

            where loan.Id == loanApplicationId

            select new LoanApplicationDto
            {
                // LoanApplication fields
                Id = loan.Id,
                //ApplicantName = loan.ApplicantName,
                //LoanMasterId = loan.LoanMasterId,
                // From LoanMaster
                LoanTypeValue = master.LoanTypeValue,
                // From LoanMasterDetail
                //MinInterest = detail.MinInterestRate,
                //MaxInterest = detail.MaxInterestRate,
                //FixedInterest = detail.FixedInterestRate,

                //MinAmount = detail.MinLoanAmount,
                //MaxAmount = detail.MaxLoanAmount,
                //FixedAmount = detail.FixedLoanAmount
            }).FirstOrDefaultAsync();

            return result;
        }

        public async Task<User> GetLoggedInUserInformation(string LoggedInUser)
        {
            try
            {
                return await _dbContext
                    .Set<User>()
                    .Where(x => x.UserLoginId == LoggedInUser)
                    .FirstOrDefaultAsync() ?? new User();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public async Task<List<LoanMasterFee>> GetLoanApplicationFeesAsync(LoanApplication loanApplication)
        {
            var baseQuery = _dbContext.LoanMasterFees
                .Where(x =>
                    x.LoanMasterId == loanApplication.LoanMasterId &&
                    x.EffectiveDate <= loanApplication.ReceivedDate &&
                    x.LoanApplicationTypeValue == loanApplication.ApplicationTypeValue &&
                    x.LoanApplicationSubTypeValue == loanApplication.ApplicationSubTypeValue &&
                    (loanApplication.MemberTypeValue == null ? x.MemberTypeValue == null : x.MemberTypeValue == loanApplication.MemberTypeValue));
            var latestEffectiveDate = await baseQuery
                .MaxAsync(x => (DateTime?)x.EffectiveDate);
            if (latestEffectiveDate == null)
                return new List<LoanMasterFee>();
            return await baseQuery
                .Where(x => x.EffectiveDate == latestEffectiveDate)
                .GroupBy(x => new {
                    x.FeeCategoryValue,
                    x.LoanApplicationTypeValue,
                    x.LoanApplicationSubTypeValue,
                    x.MemberTypeValue
                })
                .Select(g => g
                    .OrderByDescending(x => x.Id)
                    .First())
                .ToListAsync();
        }

        public async Task<List<LoanMasterDocument>> GetLoanApplicationDocumentsAsync(LoanApplication loanApplication)
        {
            var baseQuery = _dbContext.LoanMasterDocuments
                .Where(x =>
                    x.LoanMasterId == loanApplication.LoanMasterId &&
                    x.EffectiveDate <= loanApplication.ReceivedDate &&
                    x.LoanApplicationTypeValue == loanApplication.ApplicationTypeValue &&
                    x.LoanApplicationSubTypeValue == loanApplication.ApplicationSubTypeValue &&
                    (loanApplication.MemberTypeValue == null ? x.MemberTypeValue == null : x.MemberTypeValue == loanApplication.MemberTypeValue));
            var latestEffectiveDate = await baseQuery
                .MaxAsync(x => (DateTime?)x.EffectiveDate);
            if (latestEffectiveDate == null)
                return new List<LoanMasterDocument>();
            return await baseQuery
                .Where(x => x.EffectiveDate == latestEffectiveDate)
                .GroupBy(x => new {
                    x.DocumentTypeValue,
                    x.LoanApplicationTypeValue,
                    x.LoanApplicationSubTypeValue,
                    x.MemberTypeValue
                })
                .Select(g => g
                .OrderByDescending(x => x.Id)
                    .First())
                .ToListAsync();
        }
        public async Task<List<LoanMasterCheckList>> GetLoanApplicationCheckListsAsync(LoanApplication loanApplication)
        {
            var baseQuery = _dbContext.LoanMasterCheckLists
                .Where(x =>
                    x.LoanMasterId == loanApplication.LoanMasterId &&
                    x.EffectiveDate <= loanApplication.ReceivedDate &&
                    x.LoanApplicationTypeValue == loanApplication.ApplicationTypeValue &&
                    x.LoanApplicationSubTypeValue == loanApplication.ApplicationSubTypeValue &&
                    (loanApplication.MemberTypeValue == null ? x.MemberTypeValue == null : x.MemberTypeValue == loanApplication.MemberTypeValue));
            var latestEffectiveDate = await baseQuery
                .MaxAsync(x => (DateTime?)x.EffectiveDate);
            if (latestEffectiveDate == null)
                return new List<LoanMasterCheckList>();
            return await baseQuery
                .Where(x => x.EffectiveDate == latestEffectiveDate)
                .GroupBy(x => new {
                    x.CheckListValue,
                    x.LoanApplicationTypeValue,
                    x.LoanApplicationSubTypeValue,
                    x.MemberTypeValue
                })
                .Select(g => g
                .OrderByDescending(x => x.Id)
                    .First())
                .ToListAsync();
        }
        public async Task<List<LoanMasterAmountType>> GetLoanApplicationAmountTypesAsync(LoanApplication loanApplication)
        {
            var baseQuery = _dbContext.LoanMasterAmountTypes
                .Where(x =>
                    x.LoanMasterId == loanApplication.LoanMasterId &&
                    x.EffectiveDate <= loanApplication.ReceivedDate &&
                    x.LoanApplicationTypeValue == loanApplication.ApplicationTypeValue &&
                    x.LoanApplicationSubTypeValue == loanApplication.ApplicationSubTypeValue &&
                    (loanApplication.MemberTypeValue == null ? x.MemberTypeValue == null : x.MemberTypeValue == loanApplication.MemberTypeValue));
            var latestEffectiveDate = await baseQuery
               .MaxAsync(x => (DateTime?)x.EffectiveDate);
            if (latestEffectiveDate == null)
                return new List<LoanMasterAmountType>();
            return await baseQuery
                .Where(x => x.EffectiveDate == latestEffectiveDate)
                .GroupBy(x => new {
                    x.LoanAmountTypeRefValue,
                    x.LoanApplicationTypeValue,
                    x.LoanApplicationSubTypeValue,
                    x.MemberTypeValue
                })
                .Select(g => g
                .OrderByDescending(x => x.Id)
                    .First())
                .ToListAsync();

        }

        public async Task<string> GenerateLoanApplicationReferenceNo()
        {
            try
            {
                await _applicationRefnoLock.WaitAsync();
                using var reader = await _dbContext.ExecuteSpAsync(LoanApplicationConstants.ReferenceNumberConstants.GenerateApplicationRefNo,
                new {
                    ConfigId = LoanApplicationConstants.ReferenceNumberConstants.Id,
                    ConfigConstant = LoanApplicationConstants.ReferenceNumberConstants.Constant,
                    RefMetaDataName = LoanApplicationConstants.ReferenceNumberConstants.MetadataName,
                    PrefixAliceName = LoanApplicationConstants.ReferenceNumberConstants.Prefix
                });

                var result = await reader.ReadAsync();
                string? refNo = result.SingleOrDefault()?.RefNo;
                return refNo ?? string.Empty;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw;
            }
            finally { _applicationRefnoLock.Release(); }
        }
        public async Task<LoanApplication> UpdateLoanApplication(LoanApplication loanApplication)
        {
            Update(loanApplication);
            return loanApplication;
        }

        public async Task<LoanApplicationSectionDto> GetAllLoanApplicationByApplicationId(List<long> applicationIds)
        {
            var items = await _dbContext.LoanApplications
                                 .Where(x => applicationIds.Contains(x.Id))
                                 .OrderByDescending(x => x.Id)
                                 .ToListAsync();

            return new LoanApplicationSectionDto
            {
                Items = items.Select(x => _mapper.Map<LoanApplicationDto>(x)).ToList(),
            };
        }
    }
}
