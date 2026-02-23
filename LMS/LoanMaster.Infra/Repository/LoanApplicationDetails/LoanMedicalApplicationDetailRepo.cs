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
    public class LoanMedicalApplicationDetailRepo : Repository<LoanMedicalApplicationDetail>, ILoanMedicalApplicationDetailRepo
    {
        private readonly IMapper _mapper;
        public LoanMedicalApplicationDetailRepo(LmsDbContext dbContext, IMapper mapper) : base(dbContext)
        {
            _mapper = mapper;
        }

        public async Task<LoanMedicalApplicationDetail> GetLoanMedicalApplicationDetailById(long loanMedicalApplicationDetailById, bool isTracking = false)
        {
            return await GetByIdAsync(loanMedicalApplicationDetailById, isTracking);
        }

        public async Task<LoanMedicalApplicationDetail> InsertLoanMedicalApplicationDetail(LoanMedicalApplicationDetail request)
        {
            await AddAsync(request);
            return request;
        }

        public async Task<LoanMedicalApplicationDetail> UpdateLoanMedicalApplicationDetail(LoanMedicalApplicationDetailDto request)
        {
            var loanMedicalApplicationDetail = await dbSet.FirstOrDefaultAsync(x => x.Id == request.Id);
            if (loanMedicalApplicationDetail == null)
                throw new BusinessException("Id not found", System.Net.HttpStatusCode.BadRequest);
            _mapper.Map(request, loanMedicalApplicationDetail);
            return loanMedicalApplicationDetail;
        }
    }
}
