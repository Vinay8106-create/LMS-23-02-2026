using Finance.Domain;
using Finance.Interfaces;
using Galaxy.Domain.Exceptions;
using Galaxy.Domain.Models;
using LMS.Constants;
using LMS.Dto;
using LMS.Utility;
using Master.Application;
using Microsoft.EntityFrameworkCore;

namespace Finance.Application
{
    public class CreditMemoLedgerService : ICreditMemoLedgerService
    {
        protected readonly ICustomerService _customerService;
        protected readonly IFinanceUow _financeUow;
        protected readonly ILedgerWrapper _ledgerWrapper;

        public CreditMemoLedgerService(ICustomerService customerService, IFinanceUow financeUow, ILedgerWrapper ledgerWrapper)
        {
            _customerService = customerService;
            _financeUow = financeUow;
            _ledgerWrapper = ledgerWrapper;
        }

        public async Task PostLedgerAsync(CreditMemo creditMemo)
        {
            if (creditMemo.CreditMemoAmount <= 0) return;

            var CustomerInfo = await _customerService.GetCustomerByIdAsync(creditMemo.CustomerId);
            var CustomerNo = CustomerInfo.CustomerRefNo;

            var metaDataList = await _financeUow.ConfigMetaDataRepo.GetConfigMetadatasByIdAndConstant(
                ITGAccounts.Constants.FinanceConstants.LedgerTransaction.LedgerTransactionDetail.TransactionTypeId,
                LmsCommonConstants.TransactionType.CreditMemo);

            if (metaDataList == null || !metaDataList.Any())
                throw new BusinessException("Ledger metadata configuration missing.");

            string GetMeta(string key) =>
                metaDataList.FirstOrDefault(x => x.MetaDataName == key)?.MetaDataValue
                ?? throw new BusinessException($"Metadata '{key}' is missing.");

            var transactionNarrationTemplate = GetMeta(LmsCommonConstants.TransactionType.MetaDatas.TransactionNarration);
            var debitNarrationTemplate = GetMeta(LmsCommonConstants.TransactionType.MetaDatas.DebitTransactionNarration);
            var creditNarrationTemplate = GetMeta(LmsCommonConstants.TransactionType.MetaDatas.CreditTransactionNarration);
            var debitLedgerCode = GetMeta(LmsCommonConstants.TransactionType.MetaDatas.DebitLedgerCode);
            var creditLedgerCode = GetMeta(LmsCommonConstants.TransactionType.MetaDatas.CreditLedgerCode);

            var configValues = await _financeUow.ConfigValueRepo.GetAllConfigValuesByConfigIdAndMetadataNameAndValue(
                LmsCommonConstants.Attribute.Id,
                LmsCommonConstants.Attribute.TransactionType,
                LmsCommonConstants.TransactionType.CreditMemo);

            if (configValues == null || !configValues.Any())
                throw new BusinessException("Attribute configuration missing.");

            string GetAttr(string key) =>
                configValues.FirstOrDefault(x => x.ConfigConstant == key)?.Description
                ?? throw new BusinessException($"Attribute '{key}' is missing.");

            var attrCreditMemoNo = GetAttr(LmsCommonConstants.Attribute.CreditMemoNo);
            var attrCustomerNo = GetAttr(LmsCommonConstants.Attribute.CustomerNo);

            var debitLedgerId = await _financeUow.AccLedgerRepo.Query(x => x.CodeName == debitLedgerCode).Select(x => x.Id).FirstOrDefaultAsync();
            var creditLedgerId = await _financeUow.AccLedgerRepo.Query(x => x.CodeName == creditLedgerCode).Select(x => x.Id).FirstOrDefaultAsync();

            if (debitLedgerId <= 0 || creditLedgerId <= 0)
                throw new BusinessException("Ledger configuration is invalid.");

            var ledgerEntry = new LedgerEntry
            {
                SourceTypeValue = LmsCommonConstants.SourceType.CreditMemo,
                SourceId = creditMemo.Id,
                SourceRefNo = creditMemo.CreditMemoRefNo,
                EffectiveDate = creditMemo.CreditMemoDate,
                CurrencyValue = creditMemo.CurrencyValue,
                TransactionTypeValue = LmsCommonConstants.TransactionType.CreditMemo,
                TransactionNarration = string.Format(transactionNarrationTemplate, creditMemo.CreditMemoRefNo),
                postingAmount = creditMemo.CreditMemoAmount,

                // 🔴 Debit – Customer A/c
                DebitLedgerId = debitLedgerId,
                DebitTransactionNarration = string.Format(debitNarrationTemplate, creditMemo.CreditMemoRefNo, CustomerNo),
                DebitTransactionAttribute = new Dictionary<string, string>
                    {
                        { attrCustomerNo, CustomerNo.ToString() },
                        { attrCreditMemoNo, creditMemo.CreditMemoRefNo.ToString() }
                    },

                // 🟢 Credit – Credit Memo A/c
                CreditLedgerId = creditLedgerId,
                CreditTransactionNarration = string.Format(creditNarrationTemplate, creditMemo.CreditMemoRefNo, CustomerNo),
                CreditTransactionAttribute = new Dictionary<string, string>
                    {
                        { attrCustomerNo, CustomerNo.ToString() },
                        { attrCreditMemoNo, creditMemo.CreditMemoRefNo.ToString() }
                    }
            };

            await _ledgerWrapper.PostLedgerTransaction(ledgerEntry);
        }

        public async Task ReverseLedgerAsync(CreditMemo creditMemo)
        {
            await PostCancelledCreditMemoLedgersAsync(creditMemo);
        }

        private async Task PostCancelledCreditMemoLedgersAsync(CreditMemo creditMemo)
        {
            if (creditMemo == null) throw new ArgumentNullException(nameof(creditMemo));

            var CustomerInfo = await _customerService.GetCustomerByIdAsync(creditMemo.CustomerId);
            if (CustomerInfo == null) return;
            // 🔹 Metadata
            var metaDataList = await GetConfigMetaDataAsync(LmsCommonConstants.TransactionType.CreditMemo);

            string GetMeta(string key) => GetRequiredMeta(metaDataList, key);

            var narrationTemplate = GetMeta(LmsCommonConstants.TransactionType.MetaDatas.CreditMemoCancelledTransactionNarration);
            var customerLedgerCode = GetMeta(LmsCommonConstants.TransactionType.MetaDatas.CreditMemoCustomerLedgerCode);
            var creditMemoLedgerCode = GetMeta(LmsCommonConstants.TransactionType.MetaDatas.CreditMemoLedgerCode);
            var debitNarrationTemplate = GetMeta(LmsCommonConstants.TransactionType.MetaDatas.CreditMemoCancelledDebitTransactionNarration);
            var creditNarrationTemplate = GetMeta(LmsCommonConstants.TransactionType.MetaDatas.CreditMemoCancelledCreditTransactionNarration);

            // 🔹 Ledger Ids
            var customerLedgerId = await GetLedgerIdByCodeAsync(customerLedgerCode);
            var creditMemoLedgerId = await GetLedgerIdByCodeAsync(creditMemoLedgerCode);

            // 🔹 Attributes
            var configValues = await GetConfigValuesAsync(LmsCommonConstants.TransactionType.CreditMemo);

            string GetConfig(string key) => GetRequiredConfigDescription(configValues, key);

            var attrCreditMemoNo = GetConfig(LmsCommonConstants.Attribute.CreditMemoNo);
            var attrCustomerNo = GetConfig(LmsCommonConstants.Attribute.CustomerNo);

            var attributes = new Dictionary<string, string>
            {
                { attrCreditMemoNo, creditMemo.CreditMemoRefNo },
                { attrCustomerNo, CustomerInfo.CustomerRefNo }
            };

            var amount = creditMemo.CreditMemoAmount;
            if (amount <= 0) return;

            var details = new List<LedgerEntryLineItem>
            {
                // 🔴 Debit – Credit Memo A/C
                new LedgerEntryLineItem
                {
                    LedgerId = creditMemoLedgerId,
                    DebitAmount = amount,
                    CreditAmount = 0,
                    TransactionTypeValue = LmsCommonConstants.TransactionType.CreditMemo,
                    Narration = string.Format(debitNarrationTemplate, creditMemo.CreditMemoRefNo , CustomerInfo.CustomerRefNo),
                    Attributes = attributes
                },

                // 🔴 Credit – Customer A/C
                new LedgerEntryLineItem
                {
                    LedgerId = customerLedgerId,
                    DebitAmount = 0,
                    CreditAmount = amount,
                    TransactionTypeValue = LmsCommonConstants.TransactionType.CreditMemo,
                    Narration = string.Format(creditNarrationTemplate, CustomerInfo.CustomerRefNo,creditMemo.CreditMemoRefNo),
                    Attributes = attributes
                }
            };

            var request = new LedgerEntryRequest
            {
                SourceTypeValue = LmsCommonConstants.SourceType.CreditMemoCancelled,
                SourceId = creditMemo.Id,
                SourceRefNo = creditMemo.CreditMemoRefNo,
                EffectiveDate = DateOnly.FromDateTime(DateTime.UtcNow),
                CurrencyValue = creditMemo.CurrencyValue,
                TransactionNarration = string.Format(narrationTemplate, creditMemo.CreditMemoRefNo),
                Details = details
            };

            await _ledgerWrapper.PostLedgerTransactionMulti(request);
        }

        private async Task<List<ConfigMetaData>> GetConfigMetaDataAsync(string transactionType)
        {
            var metaData = await _financeUow.ConfigMetaDataRepo
                .GetConfigMetadatasByIdAndConstant(LmsCommonConstants.TransactionType.AccountsTransactionId, transactionType);

            if (metaData == null || metaData.Count == 0)
                throw new BusinessException("Post Transaction base configurations are missing. Please contact the administrator.");

            return metaData;
        }

        private string GetRequiredMeta(List<ConfigMetaData> metaDataList, string key) =>
           metaDataList.FirstOrDefault(x => x.MetaDataName == key)?.MetaDataValue ??
           throw new BusinessException($"Configuration for '{key}' is missing. Please contact the administrator.");

        private async Task<long> GetLedgerIdByCodeAsync(string code)
        {
            var ledgerId = await _financeUow.AccLedgerRepo.Query(x => x.CodeName == code).Select(x => x.Id).FirstOrDefaultAsync();
            if (ledgerId <= 0)
                throw new BusinessException($"Ledger for code '{code}' is missing. Please contact the administrator.");
            return ledgerId;
        }

        private async Task<List<ConfigValue>> GetConfigValuesAsync(string transactionType)
        {
            var configValues = await _financeUow.ConfigValueRepo
                .GetAllConfigValuesByConfigIdAndMetadataNameAndValue(
                    LmsCommonConstants.Attribute.Id,
                    LmsCommonConstants.Attribute.TransactionType,
                    transactionType);

            if (configValues == null || configValues.Count == 0)
                throw new BusinessException("Post Transaction base Attribute configurations are missing. Please contact the administrator.");

            return configValues;
        }

        private string GetRequiredConfigDescription(List<ConfigValue> configValues, string key)
            => configValues.FirstOrDefault(x => x.ConfigConstant == key)?.Description ??
            throw new BusinessException($"Configuration for '{key}' is missing. Please contact the administrator.");
    }
}
