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
    public class LoanAgricultureApplicationDetailRepo : Repository<LoanAgricultureApplicationDetail>, ILoanAgricultureApplicationDetailRepo
    {
        private readonly IMapper _mapper;
        public LoanAgricultureApplicationDetailRepo(LmsDbContext dbContext, IMapper mapper) : base(dbContext)
        {
            _mapper = mapper;
        }

        public async Task<LoanAgricultureApplicationDetail> GetLoanAgricultureApplicationDetailById(long loanAgricultureApplicationDetailById, bool isTracking = false)
        {
            return await GetByIdAsync(loanAgricultureApplicationDetailById, isTracking);
        }

        public async Task<LoanAgricultureApplicationDetail> InsertLoanAgricultureApplicationDetail(LoanAgricultureApplicationDetail request)
        {
            await AddAsync(request);
            return request;
        }

        public async Task<LoanAgricultureApplicationDetail> UpdateLoanAgricultureApplicationDetail(LoanAgricultureApplicationDetailDto request)
        {
            var loanAgricultureApplicationDetail = await dbSet.FirstOrDefaultAsync(x => x.Id == request.Id);
            if (loanAgricultureApplicationDetail == null)
                throw new BusinessException("Id not found", HttpStatusCode.BadRequest);
            _mapper.Map(request, loanAgricultureApplicationDetail);
            return loanAgricultureApplicationDetail;
        }
    }
}
