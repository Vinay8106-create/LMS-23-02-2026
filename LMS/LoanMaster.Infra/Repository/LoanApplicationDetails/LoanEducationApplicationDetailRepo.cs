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
    public class LoanEducationApplicationDetailRepo : Repository<LoanEducationApplicationDetail>, ILoanEducationApplicationDetailRepo
    {
        private readonly IMapper _mapper;
        public LoanEducationApplicationDetailRepo(LmsDbContext dbContext, IMapper mapper) : base(dbContext)
        {
            _mapper = mapper;
        }

        public async Task<LoanEducationApplicationDetail> GetLoanEducationApplicationDetailById(long loanEducationApplicationDetailId, bool isTracking = false)
        {
            return await GetByIdAsync(loanEducationApplicationDetailId, isTracking);
        }

        public async Task<LoanEducationApplicationDetail> InsertLoanEducationApplicationDetail(LoanEducationApplicationDetail request)
        {
            await AddAsync(request);
            return request;
        }

        public async Task<LoanEducationApplicationDetail> UpdateLoanEducationApplicationDetail(LoanEducationApplicationDetailDto request)
        {
            var loanEducationApplicationDetail = await dbSet.FirstOrDefaultAsync(x => x.Id == request.Id);
            if (loanEducationApplicationDetail == null)
                throw new BusinessException("Id not found", HttpStatusCode.BadRequest);
            _mapper.Map(request, loanEducationApplicationDetail);
            return loanEducationApplicationDetail;
        }
    }
}
