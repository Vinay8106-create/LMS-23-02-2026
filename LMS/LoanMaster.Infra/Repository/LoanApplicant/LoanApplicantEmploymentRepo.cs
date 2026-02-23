using AutoMapper;

using Galaxy.Infra;
using LMS.Dto.LoanApplications.Model.LoanApplicant;
using LMS.Persistence;
using LoanMasterModule.Application;

using LoanMasterModule.Domain;
using Microsoft.EntityFrameworkCore;

namespace LoanMasterModule.Infra

{

    public class LoanApplicantEmploymentRepo : Repository<LoanApplicantEmployment>, ILoanApplicantEmploymentRepo

    {

        private readonly LmsDbContext _dbContext;

        private readonly IMapper _mapper;

        public LoanApplicantEmploymentRepo(LmsDbContext dbContext, IMapper mapper) : base(dbContext)

        {

            _dbContext = dbContext;

            _mapper = mapper;

        }

        public async Task<LoanApplicantEmploymentSectionDto> GetAllLoanApplicantsById(long loanApplicantId)

        {

            var items = await _dbContext.LoanApplicantEmployments

                            .Where(x => x.LoanApplicantId == loanApplicantId)

                            .OrderByDescending(x => x.Id)

                            .ToListAsync();

            return new LoanApplicantEmploymentSectionDto

            {

                Items = items.Select(x => _mapper.Map<LoanApplicantEmploymentDto>(x)).ToList()

            };

        }

        public async Task<LoanApplicantEmployment> GetLoanApplicantEmploymentById(long loanApplicantEmploymentId, bool isTracking = false)

        {

            return await GetByIdAsync(loanApplicantEmploymentId, isTracking);

        }

    }

}

