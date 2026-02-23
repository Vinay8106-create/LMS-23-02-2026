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
    public class LoanVehicleApplicationDetailRepo : Repository<LoanVehicleApplicationDetail>, ILoanVehicleApplicationDetailRepo
    {
        private readonly IMapper _mapper;
        public LoanVehicleApplicationDetailRepo(LmsDbContext dbContext, IMapper mapper) : base(dbContext)
        {
            _mapper = mapper;
        }

        public async Task<LoanVehicleApplicationDetail> GetLoanVehicleApplicationDetailById(long loanVehicleApplicationDetailById, bool isTracking = false)
        {
            return await GetByIdAsync(loanVehicleApplicationDetailById, isTracking);
        }

        public async Task<LoanVehicleApplicationDetail> InsertLoanVehicleApplicationDetail(LoanVehicleApplicationDetail request)
        {
            await AddAsync(request);
            return request;
        }

        public async Task<LoanVehicleApplicationDetail> UpdateLoanVehicleApplicationDetail(LoanVehicleApplicationDetailDto request)
        {
            var loanVehicleApplicationDetail = await dbSet.FirstOrDefaultAsync(x => x.Id == request.Id);
            if (loanVehicleApplicationDetail == null)
                throw new BusinessException("Id not found", HttpStatusCode.BadRequest);
            _mapper.Map(request, loanVehicleApplicationDetail);
            return loanVehicleApplicationDetail;
        }
    }
}
