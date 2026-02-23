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
    public class LoanPersonalApplicationDetailRepo : Repository<LoanPersonalApplicationDetail>, ILoanPersonalApplicationDetailRepo
    {
        private readonly IMapper _mapper;
        public LoanPersonalApplicationDetailRepo(LmsDbContext dbContext, IMapper mapper) : base(dbContext)
        {
            _mapper = mapper;
        }

        public async Task<LoanPersonalApplicationDetail> GetLoanPersonalApplicationDetailById(long loanPersonalApplicationDetailById, bool isTracking = false)
        {
            return await GetByIdAsync(loanPersonalApplicationDetailById, isTracking);
        }

        public async Task<LoanPersonalApplicationDetail> InsertLoanPersonalApplicationDetail(LoanPersonalApplicationDetail request)
        {
            await AddAsync(request);
            return request;
        }

        public async Task<LoanPersonalApplicationDetail> UpdateLoanPersonalApplicationDetail(LoanPersonalApplicationDetailDto request)
        {
            var loanPersonalApplicationDetail = await dbSet.FirstOrDefaultAsync(x => x.Id == request.Id);
            if (loanPersonalApplicationDetail == null)
                throw new BusinessException("Id not found", HttpStatusCode.BadRequest);
            _mapper.Map(request, loanPersonalApplicationDetail);
            return loanPersonalApplicationDetail;
        }
    }
}
