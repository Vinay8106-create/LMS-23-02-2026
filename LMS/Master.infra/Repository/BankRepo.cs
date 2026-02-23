using AutoMapper;
using Galaxy.Domain.Exceptions;
using Galaxy.Infra;
using LMS.Dto;
using Master.Application;
using Master.Domain;
using Microsoft.EntityFrameworkCore;
using System.Net;

namespace Master.Infra
{
    public class BankRepo : Repository<Bank>, IBankRepo
    {
        private readonly IMapper _mapper;
        public BankRepo(DbContext dbContext, IMapper mapper) : base(dbContext)
        {
            _mapper = mapper;
        }

        public async Task<Bank> GetBankByIdAsync(long bankId, bool isTracking = false)
        {
            return await GetByIdAsync(bankId, isTracking);
        }

        public async Task<Bank> InsertBankAsync(Bank request)
        {
            await AddAsync(request);
            return request;
        }

        public async Task<Bank> UpdateBankAsync(BankDto request)
        {
            var bank = await dbSet.FirstOrDefaultAsync(x => x.Id == request.Id);
            if (bank == null)
                throw new BusinessException("Id not found", HttpStatusCode.BadRequest);
            _mapper.Map(request, bank);
            return bank;
        }
    }
}
