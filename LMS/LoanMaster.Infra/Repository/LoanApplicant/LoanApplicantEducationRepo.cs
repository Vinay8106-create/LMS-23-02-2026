using AutoMapper;
using Galaxy.Infra;
using LMS.Dto.LoanApplications.Model.LoanApplicant;
using LMS.Persistence;
using LoanMasterModule.Application;
using LoanMasterModule.Domain;
using Microsoft.EntityFrameworkCore;

namespace LoanMasterModule.Infra
{
    public class LoanApplicantEducationRepo : Repository<LoanApplicantEducation>, ILoanApplicantEducationRepo
    {
        private readonly LmsDbContext _dbContext;
        private readonly IMapper _mapper;

        public LoanApplicantEducationRepo(LmsDbContext dbContext, IMapper mapper) : base(dbContext)
        {
            _dbContext = dbContext;
            _mapper = mapper;
        }

        public async Task<LoanApplicantEducationSectionDto> GetAllLoanApplicantsById(long loanApplicantId)
        {
            var items = await _dbContext.LoanApplicantEducations
                            .Where(x => x.LoanApplicantId == loanApplicantId)
                            .OrderByDescending(x => x.Id)
                            .ToListAsync();
            return new()
            {
                Items = items.Select(x => _mapper.Map<LoanApplicantEducationDto>(x)).ToList()
            };
        }

        public async Task<LoanApplicantEducation> GetLoanApplicantEducationById(long loanApplicantEducationId, bool isTracking = false)
        {
            return await GetByIdAsync(loanApplicantEducationId, isTracking);
        }
    }
}

