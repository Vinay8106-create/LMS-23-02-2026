using AutoMapper;
using Galaxy.Domain.Exceptions;
using Galaxy.Infra;
using LMS.Dto;
using LMS.Persistence;
using LoanMasterModule.Application;
using LoanMasterModule.Domain;
using Microsoft.EntityFrameworkCore;
using System.Net;

namespace LoanMasterModule.Infra
{
    public class LoanHousingApplicationDetailRepo : Repository<LoanHousingApplicationDetail>, ILoanHousingApplicationDetailRepo
    {
        private readonly LmsDbContext _dbContext;
        private readonly IMapper _mapper;
        public LoanHousingApplicationDetailRepo(LmsDbContext dbContext, IMapper mapper) : base(dbContext)
        {
            _dbContext = dbContext;
            _mapper = mapper;
        }
        public async Task<LoanHousingApplicationDetail> GetLoanHousingApplicationDetailById(long loanHousingApplicationDetailById, bool isTracking = false)
        {
            return await GetByIdAsync(loanHousingApplicationDetailById, isTracking);
        }

        public async Task<LoanHousingApplicationDetail> InsertLoanHousingApplicationDetail(LoanHousingApplicationDetail request)
        {
            await AddAsync(request);
            return request;
        }

        public async Task<LoanHousingApplicationDetail> UpdateLoanHousingApplicationDetail(LoanHousingApplicationDetailDto request)
        {
            var loanHousingApplicationDetail = await dbSet.FirstOrDefaultAsync(x => x.Id == request.Id);
            if (loanHousingApplicationDetail == null)
                throw new BusinessException("Id not found", HttpStatusCode.BadRequest);
            _mapper.Map(request, loanHousingApplicationDetail);
            return loanHousingApplicationDetail;
        }
    }
}
