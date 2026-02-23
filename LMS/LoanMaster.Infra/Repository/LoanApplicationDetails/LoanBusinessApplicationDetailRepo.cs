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
    public class LoanBusinessApplicationDetailRepo : Repository<LoanBusinessApplicationDetail>, ILoanBusinessApplicationDetailRepo
    {
        private readonly IMapper _mapper;
        public LoanBusinessApplicationDetailRepo(LmsDbContext dbContext, IMapper mapper) : base(dbContext)
        {
            _mapper = mapper;
        }

        public async Task<LoanBusinessApplicationDetail> GetLoanBusinessApplicationDetailById(long loanBusinessApplicationDetailById, bool isTracking = false)
        {
            return await GetByIdAsync(loanBusinessApplicationDetailById, isTracking);
        }

        public async Task<LoanBusinessApplicationDetail> InsertLoanBusinessApplicationDetail(LoanBusinessApplicationDetail request)
        {
            await AddAsync(request);
            return request;
        }

        public async Task<LoanBusinessApplicationDetail> UpdateLoanBusinessApplicationDetail(LoanBusinessApplicationDetailDto request)
        {
            var loanBusinessApplicationDetail = await dbSet.FirstOrDefaultAsync(x => x.Id == request.Id);
            if (loanBusinessApplicationDetail == null)
                throw new BusinessException("Id not found", HttpStatusCode.BadRequest);
            _mapper.Map(request, loanBusinessApplicationDetail);
            return loanBusinessApplicationDetail;
        }
    }
}
