using AutoMapper;

using Galaxy.Domain.Exceptions;

using Galaxy.Infra;
using LMS.Dto.LoanApplications.Model.LoanApplicant;
using LMS.Persistence;
using LoanMasterModule.Application;

using LoanMasterModule.Domain;
using Microsoft.EntityFrameworkCore;

using Microsoft.Extensions.DependencyInjection;

using System.Net;

namespace LoanMasterModule.Infra

{

    public class LoanApplicantRepo : Repository<LoanApplicant>, ILoanApplicantRepo

    {

        private readonly LmsDbContext _dbContext;

        protected readonly IServiceProvider _serviceProvider;

        protected readonly IMapper _mapper;

        public LoanApplicantRepo(LmsDbContext dbContext, IServiceProvider serviceProvider) : base(dbContext)

        {

            _dbContext = dbContext;

            _serviceProvider = serviceProvider;

            _mapper = _serviceProvider.GetRequiredService<IMapper>();

        }

        public async Task<LoanApplicant> GetLoanApplicantById(long loanApplicantId, bool isTracking = false)
        {
            return await GetByIdAsync(loanApplicantId, isTracking);
        }

        public async Task<LoanApplicant> UpdateAsync(LoanApplicantWithAddressDto request)

        {

            var loanApplicant = await dbSet.FirstOrDefaultAsync(x => x.Id == request.Id);

            if (loanApplicant == null)

                throw new BusinessException("Unable to locate the Loan Applicant. Please refresh and try again.", HttpStatusCode.BadRequest);

            _mapper.Map(request, loanApplicant);

            return loanApplicant;

        }

        public async Task<LoanApplicant> InsertAsync(LoanApplicant loanApplicant)

        {

            await AddAsync(loanApplicant);

            return loanApplicant;

        }

        public async Task<LoanApplicantSectionDto> GetAllLoanApplicantById(long loanApplicationId)

        {

            var items = await _dbContext.LoanApplicants

                            .Where(x => x.LoanApplicationId == loanApplicationId)

                            .OrderByDescending(x => x.Id)

                            .ToListAsync();

            return new LoanApplicantSectionDto

            {

                Items = items.Select(x => _mapper.Map<LoanApplicantWithAddressDto>(x)).ToList()

            };

        }

    }

}

