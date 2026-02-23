using AutoMapper;
using Galaxy.Domain.Exceptions;
using Galaxy.Dto;
using ITGAdmin.Constant.Constants;
using LMS.Dto;
using Master.Domain;
using System.Net;

namespace Master.Application
{
    public class BankService : IBankService
    {
        private readonly IMasterUow _iMasterUow;
        private readonly IMapper _mapper;

        public BankService(IMasterUow masterUow, IMapper mapper)
        {
            _iMasterUow = masterUow;
            _mapper = mapper;
        }

        public async Task<BankDto> CreateBank()
        {
            return new BankDto()
            {
                BankName = string.Empty,
                BranchName = string.Empty,
                BankCode = string.Empty,
                StatusValue = CommonConstants.Status.Active,
            };
        }

        public async Task<SuccessResponse> DeleteBankAsync(long bankId)
        {
            SuccessResponse successResponse = new SuccessResponse();
            if (bankId <= 0)
                successResponse.IsDeleted = false;
            var bank = await _iMasterUow.BankRepo.GetBankByIdAsync(bankId, true) ?? throw new BusinessException("Id not found");

            if (bank != null && bank.Id > 0)
            {
                await _iMasterUow.BeginTransactionAsync();
                _iMasterUow.BankRepo.Delete(bank);
                await _iMasterUow.SaveChangesAsync();
                successResponse.IsDeleted = true;
                successResponse.Msg.InfoMessage = _mapper.Map<uMessageDto>(await _iMasterUow.MessageRepo.GetMessageByNo(1012));
                successResponse.Msg.InfoMessage.Msg = string.Format(successResponse.Msg.InfoMessage.Msg, "Bank");
                await _iMasterUow.CommitTransactionAsync();
                return successResponse;
            }
            else
            {
                successResponse.IsDeleted = false;
                successResponse.Msg.ErrorMessage ??= new List<uMessageDto>();
                var message = (await _iMasterUow.MessageRepo.GetMessageByNo(2038));
                throw new BusinessException(message.Msg, HttpStatusCode.BadRequest);
            }
        }

        public async Task<BankDto> GetBankByIdAsync(long bankId)
        {
            return _mapper.Map<BankDto>(await _iMasterUow.BankRepo.GetBankByIdAsync(bankId) ?? throw new BusinessException("Id not found"));
        }

        public async Task<BankDto> SaveBankAsync(BankDto request)
        {
            if (request == null) throw new ArgumentNullException(nameof(BankDto));
            var bank = _mapper.Map<Bank>(request);
            bank.ValidateMandatoryFields();
            if (bank.HasError)
                throw new BusinessException(bank.errorMsgList.Select(x => x.Msg).ToList(), HttpStatusCode.BadRequest);
            bank = bank.Id > 0 ? await _iMasterUow.BankRepo.UpdateBankAsync(request) : await _iMasterUow.BankRepo.InsertBankAsync(bank);
            await _iMasterUow.SaveChangesAsync();
            return _mapper.Map<BankDto>(bank);
        }
    }
}
