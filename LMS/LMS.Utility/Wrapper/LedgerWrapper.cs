using ITGAcc.Integration.Application;
using ITGAccounts.Dto;
using LMS.Dto;

namespace LMS.Utility
{
    public class LedgerWrapper : ILedgerWrapper
    {
        protected readonly IAccBaseLedgerTransactionService _accBaseLedgerTransactionService;
        protected readonly IAccBaseLedgerService _accBaseLedgerService;
        public LedgerWrapper(IAccBaseLedgerTransactionService accBaseLedgerTransactionService, IAccBaseLedgerService accBaseLedgerService)
        {
            _accBaseLedgerTransactionService = accBaseLedgerTransactionService;
            _accBaseLedgerService = accBaseLedgerService;
        }
        public async Task<AccLedgerTransactionDto> PostLedgerTransaction(LedgerEntry request)
        {
            var ledgerTransactionDto = ConstructLedgerTransaction(request);
            return await _accBaseLedgerTransactionService.PostAccLedgerTransaction(ledgerTransactionDto);
        }
        public async Task<AccLedgerTransactionDto> PostLedgerTransactionForWorkerServivce(LedgerEntry request, AccApplicationInfo accApplicationInfo)
        {
            var ledgerTransactionDto = ConstructLedgerTransaction(request);
            return await _accBaseLedgerTransactionService.PostAccLedgerTransactionForWorkerService(ledgerTransactionDto, accApplicationInfo);
        }
        public AccLedgerTransactionDto ConstructLedgerTransaction(LedgerEntry request)
        {

            var dto = new AccLedgerTransactionDto
            {
                SourceTypeValue = request.SourceTypeValue,
                SourceId = request.SourceId,
                DocumentNumber = request.SourceRefNo,
                TransactionDate = request.EffectiveDate,
                EffectiveDate = request.EffectiveDate,
                CurrencyValue = request.CurrencyValue,
                Narration = request.TransactionNarration,
                LedgerTransactionDetails = new List<AccLedgerTransactionDetailDto>()
                {
                    CreditEntry(request),
                    DebitEntry(request)
                }
            };

            return dto;
        }
        private AccLedgerTransactionDetailDto DebitEntry(LedgerEntry request)
        {
            return new AccLedgerTransactionDetailDto
            {
                LedgerId = request.DebitLedgerId,
                DebitAmount = request.postingAmount,
                CreditAmount = 0.0M,
                TransactionTypeValue = request.TransactionTypeValue,
                EffectiveDate = request.EffectiveDate,
                DocumentNumber = request.SourceRefNo,
                Narration = request.DebitTransactionNarration,
                LedgerTransactionDetailAttributes = request.DebitTransactionAttribute.Select(x => new AccLedgerTransactionDetailAttributeDto()
                {
                    SourceReferenceTypeValue = request.SourceTypeValue,
                    SourceReferenceId = request.SourceId,
                    AttributeName = x.Key,
                    AttributeValue = x.Value,
                    SourceReferenceDocumentNumber = request.SourceRefNo

                }).ToList()
            };
        }
        private AccLedgerTransactionDetailDto CreditEntry(LedgerEntry request)
        {
            return new AccLedgerTransactionDetailDto
            {
                LedgerId = request.CreditLedgerId,
                CreditAmount = request.postingAmount,
                DebitAmount = 0.0M,
                TransactionTypeValue = request.TransactionTypeValue,
                EffectiveDate = request.EffectiveDate,
                DocumentNumber = request.SourceRefNo,
                Narration = request.CreditTransactionNarration,
                LedgerTransactionDetailAttributes = request.CreditTransactionAttribute.Select(x => new AccLedgerTransactionDetailAttributeDto()
                {
                    SourceReferenceTypeValue = request.SourceTypeValue,
                    SourceReferenceId = request.SourceId,
                    AttributeName = x.Key,
                    AttributeValue = x.Value,
                    SourceReferenceDocumentNumber = request.SourceRefNo

                }).ToList()
            };
        }
        public async Task<AccLedgerTransactionDto> ReverseLedgerTransaction(long accLedgerTransactionId)
        {
            return await _accBaseLedgerTransactionService.ReversePostedAccLedgerTransaction(accLedgerTransactionId);
        }
        public async Task<AccLedgerDto> CreateLedger()
        {
            return await _accBaseLedgerService.CreateNewAccLedger();
        }
        public async Task<AccLedgerDto> SaveLedger(AccLedgerDto request)
        {
            return await _accBaseLedgerService.SaveAccLedger(request);
        }
        public async Task<AccLedgerDto> GetAccLedgerById(long request)
        {
            return await _accBaseLedgerService.GetAccLedgerById(request);
        }

        public async Task ReversePostedLedgerTransaction(long sourceId, string sourceTypeValue)
        {
            await _accBaseLedgerTransactionService.ReversePostedAccLedgerTransactionBySourceReference(sourceTypeValue, sourceId);
        }

        public async Task<decimal> GetAvailableBalanceOfLedgerByTransactionCriteria(AccLedgerTransactionSearchDto request)
        {
            return await _accBaseLedgerTransactionService.GetAvailableBalanceOfLedgerByTransactionCriteria(request);
        }

        public async Task<List<AccLedgerTransactionSearchResultDto>> GetAllLedgerTransactionByTransactionCriteria(AccLedgerTransactionSearchDto request)
        {
            return await _accBaseLedgerTransactionService.GetAllLedgerTransactionByTransactionCriteria(request);
        }

        public async Task<DateOnly?> GetLastEffectiveDateByTransactionCriteria(AccLedgerTransactionSearchDto request)
        {
            return await _accBaseLedgerTransactionService.GetLastEffectiveDateByTransactionCriteria(request);

        }

        public AccLedgerTransactionDto BuildLedgerTransactionDto(LedgerEntryRequest request)
        {
            if (request == null)
                throw new ArgumentNullException(nameof(request));

            if (request.Details == null || !request.Details.Any())
                throw new Exception("At least one ledger detail is required.");

            // ✅ Validation: Debit == Credit
            decimal totalDebit = request.Details.Sum(x => x.DebitAmount);
            decimal totalCredit = request.Details.Sum(x => x.CreditAmount);

            if (totalDebit != totalCredit)
                throw new Exception($"Transaction is not balanced. Total Debit ({totalDebit}) must be equal to Total Credit ({totalCredit}).");


            var dto = new AccLedgerTransactionDto
            {
                SourceTypeValue = request.SourceTypeValue,
                SourceId = request.SourceId,
                DocumentNumber = request.SourceRefNo,
                TransactionDate = request.EffectiveDate,
                EffectiveDate = request.EffectiveDate,
                CurrencyValue = request.CurrencyValue,
                Narration = request.TransactionNarration,

                LedgerTransactionDetails = request.Details.Select(d => BuildLedgerTransactionDetailDto(request, d)).ToList()
            };

            return dto;
        }
        private AccLedgerTransactionDetailDto BuildLedgerTransactionDetailDto(LedgerEntryRequest header, LedgerEntryLineItem line)
        {
            return new AccLedgerTransactionDetailDto
            {
                LedgerId = line.LedgerId,
                DebitAmount = line.DebitAmount,
                CreditAmount = line.CreditAmount,
                TransactionTypeValue = line.TransactionTypeValue,
                EffectiveDate = header.EffectiveDate,
                DocumentNumber = header.SourceRefNo,
                Narration = line.Narration,

                LedgerTransactionDetailAttributes = line.Attributes?.Select(x =>
                    new AccLedgerTransactionDetailAttributeDto
                    {
                        SourceReferenceTypeValue = header.SourceTypeValue,
                        SourceReferenceId = header.SourceId,
                        AttributeName = x.Key,
                        AttributeValue = x.Value,
                        SourceReferenceDocumentNumber = header.SourceRefNo
                    }).ToList()
            };
        }
        /// <summary>
        /// Posts a ledger transaction with multiple debit and credit entries.
        /// Ensures that the total debit amount is equal to the total credit amount.
        /// </summary>
        /// <param name="request">Ledger transaction request containing multiple debit and credit entries.</param>
        /// <returns>Returns the posted ledger transaction details.</returns>
        public async Task<AccLedgerTransactionDto> PostLedgerTransactionMulti(LedgerEntryRequest request)
        {
            var dto = BuildLedgerTransactionDto(request);
            return await _accBaseLedgerTransactionService.PostAccLedgerTransaction(dto);
        }
    }
}
