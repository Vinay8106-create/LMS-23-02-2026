using AutoMapper;
using Finance.Domain;
using Finance.Interfaces;
using Galaxy.Domain.Exceptions;
using Galaxy.Domain.Models;
using Galaxy.Dto;
using Galaxy.Infra;
using LMS.Constants;
using LMS.Dto;
using LMS.Persistence;
using LMS.S2SLogic;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System.Net;

namespace Finance.Infra
{

    public class ReceiptDetailRepo : Repository<ReceiptDetail>, IReceiptDetailRepo
    {
        private readonly LmsDbContext _context;
        private readonly IMapper _mapper;
        private readonly IServiceProvider _serviceProvider;

        public ReceiptDetailRepo(LmsDbContext dbContext, IMapper mapper, IServiceProvider serviceProvider) : base(dbContext)
        {
            _context = dbContext;
            _mapper = mapper;
            _serviceProvider = serviceProvider;
        }
        private IS2SLogic GetServiceProvider() => _serviceProvider.GetRequiredService<IS2SLogic>();
        //protected ICreditMemoService creditMemoService => _serviceProvider.GetRequiredService<ICreditMemoService>();
        protected ICreditMemoCommandService creditMemoCommandService => _serviceProvider.GetRequiredService<ICreditMemoCommandService>();
        protected ICreditMemoQueryService creditMemoQueryService => _serviceProvider.GetRequiredService<ICreditMemoQueryService>();

        public async Task<ReceiptDetails> GetReceiptDetailsByReceiptIdAsync(long Id)
        {
            var receipt = await _context.Receipts.AsNoTracking().FirstOrDefaultAsync(x => x.Id == Id);

            if (receipt == null)
            {
                var message = await _context.Set<Message>().AsNoTracking().FirstOrDefaultAsync(x => x.MessageNo == 70);

                var errorMessage = message?.MessageContent ?? "Receipt not found.";
                throw new BusinessException(errorMessage, HttpStatusCode.BadRequest);
            }

            var receiptDetails = await _context.ReceiptDetails.AsNoTracking().Where(x => x.ReceiptId == Id).ToListAsync();

            var detailDtos = new List<ReceiptDetailDto>();

            foreach (var receiptDetail in receiptDetails)
            {
                var dto = _mapper.Map<ReceiptDetailDto>(receiptDetail);

                if (receiptDetail.CustomerId.HasValue)
                {
                    var CustomerInfo = await GetServiceProvider().Customer.GetCustomerInfoByCustomerId(receiptDetail.CustomerId.Value);

                    if (CustomerInfo is not null && CustomerInfo.CustomerId > 0)
                    {
                        dto.CustomerName = CustomerInfo?.CustomerName ?? string.Empty;
                        dto.CustomerNo = CustomerInfo?.CustomerNo ?? string.Empty;

                        if (receiptDetail.TransactionNumber is not null && !string.IsNullOrEmpty(receiptDetail.TransactionNumber))
                        {
                            dto.Narration = $"{dto.CustomerNo ?? ""} / {dto.CustomerName ?? ""} - {dto.ReceiptModeDescription ?? ""} - {dto.TransactionNumber ?? ""}";
                        }
                        else
                        {
                            dto.Narration = $"{dto.CustomerNo ?? ""} / {dto.CustomerName ?? ""} - {dto.ReceiptModeDescription ?? ""}";
                        }
                    }

                    if (dto.ReceiptModeValue == FinanceConstants.ReceiptDetail.ReceiptMode.CreditMemo)
                    {
                        var creditMemo = await _context.CreditMemos.Where(x => x.CreditMemoRefNo == receiptDetail.TransactionNumber).FirstOrDefaultAsync();

                        dto.CreditMemoAvailableAmount = await creditMemoCommandService.CalculateCustomerAvailableAmount(creditMemo);

                        dto.CreditMemosDDL ??= new DDL();
                        dto.CreditMemosDDL = await creditMemoQueryService.GetCreditMemosByCustomerId(receiptDetail.CustomerId ?? 0);

                        if (!dto.CreditMemosDDL.Value.Any(x => x.Description == dto.TransactionNumber))
                        {
                            if (creditMemo != null && creditMemo.Id > 0)
                            {
                                dto.CreditMemosDDL.Key = "CreditMemosDDL";
                                dto.CreditMemosDDL.Value.Add(new DDLClass
                                {
                                    Id = creditMemo.Id,
                                    Description = creditMemo.CreditMemoRefNo
                                });
                            }
                        }
                    }
                }
                dto.ReceiptDetailStatusDescription = receiptDetail.ReceiptDetailStatus?.Description ?? string.Empty;
                dto.ReceiptModeDescription = receiptDetail.ReceiptMode?.Description ?? string.Empty;
                dto.LocationDescription = receiptDetail.Location?.Description ?? string.Empty;
                dto.CardTypeDescription = receiptDetail.CardType?.Description ?? string.Empty;

                detailDtos.Add(dto);
            }

            return new ReceiptDetails { TotalReceiptDetailAmount = detailDtos.Sum(x => x.ReceiptAmount), Items = detailDtos.OrderByDescending(x => x.Id).ToList() ?? new List<ReceiptDetailDto>() };
        }
    }
}
