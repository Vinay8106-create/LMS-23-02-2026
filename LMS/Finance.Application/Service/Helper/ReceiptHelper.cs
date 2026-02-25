using AutoMapper;
using Finance.Domain;
using Finance.Interfaces;
using Galaxy.Domain.Models;
using ITGAcc.Integration.Application;
using ITGAdmin.Constant.Constants;
using LMS.Constants;
using LMS.Dto;
using LMS.S2SLogic;
using LMS.Utility;
using Master.Application;
using Microsoft.EntityFrameworkCore;
using System.Collections.ObjectModel;


namespace Finance.Application
{
    public class ReceiptHelper : ReceiptValidator, IReceiptHelper
    {
        private readonly IWorkFlowWrapper _workflowWrapper;
        protected readonly IAccBaseExchangeRateService _accBaseExchangeRateService;
        protected readonly IAccBaseCompanyService _accBaseCompanyService;
        private readonly ICustomerService _customerService;
        private readonly ICreditMemoCommandService _creditMemoApplicationService;
        public ReceiptHelper(IMapper mapper, IFinanceUow financeUow, BaseRequestProfile userProfile,
            IAccBaseCompanyService accBaseCompanyService, IS2SLogic s2SLogic, IServiceProvider serviceProvider,
            IRefNoWrapper refNoWrapper, IWorkFlowWrapper workflowWrapper, IAccBaseExchangeRateService accBaseExchangeRateService,
            ICustomerService customerService, ICreditMemoCommandService creditMemoApplicationService)
            : base(mapper, financeUow, s2SLogic, userProfile, serviceProvider, refNoWrapper, creditMemoApplicationService)
        {
            _workflowWrapper = workflowWrapper;
            _accBaseExchangeRateService = accBaseExchangeRateService;
            //_ledgerWrapper = ledgerWrapper;
            _accBaseCompanyService = accBaseCompanyService;
            _customerService = customerService;
            _creditMemoApplicationService = creditMemoApplicationService;
        }

        public async Task HandleReceiptModesAsync(Receipt receipt)
        {
            if (receipt == null || receipt.ReceiptDetails == null) return;

            foreach (var detail in receipt.ReceiptDetails ?? [])
            {
                switch (detail.ReceiptModeValue)
                {
                    case var mode when mode == FinanceConstants.ReceiptDetail.ReceiptMode.Cash ||
                                       mode == FinanceConstants.ReceiptDetail.ReceiptMode.DirectDeposit ||
                                       mode == FinanceConstants.ReceiptDetail.ReceiptMode.CreditMemo:

                        detail.ReceiptDetailStatusValue = FinanceConstants.ReceiptDetail.Status.Cleared;
                        detail.ReceivedAmount = detail.ReceiptAmount;
                        break;
                }
            }
        }

        public async Task AddOrUpdateChequeDetailAsync(Receipt receipt)
        {
            if (receipt?.ReceiptDetails == null || receipt.ReceiptDetails.Count == 0) return;

            foreach (var detail in receipt.ReceiptDetails)
            {
                if (detail.ReceiptModeValue is not FinanceConstants.ReceiptDetail.ReceiptMode.Cheque) continue;

                var depositBookSummary = await _FinanceUow.DepositBookSummaryRepo
                                            .Query(x => x.DepositBookId == receipt.CashCounterDepositBookId &&
                                                        x.ReceiptModeValue == FinanceConstants.ReceiptDetail.ReceiptMode.Cheque &&
                                                        x.CurrencyValue == receipt.ReceiptCurrencyValue)
                                            .Include(x => x.depositBookChequeDetails)
                                            .AsTracking()
                                            .FirstOrDefaultAsync();

                var existingChequeDetail = depositBookSummary?.depositBookChequeDetails?
                    .FirstOrDefault(cd => cd.ReceiptDetailId == detail.Id);

                if (existingChequeDetail != null)
                {
                    bool isChanged = existingChequeDetail.ChequeNo != detail.ChequeNumber ||
                        existingChequeDetail.IssuedBankName != detail.BankName ||
                        existingChequeDetail.ChequeAmount != detail.ReceiptAmount ||
                        existingChequeDetail.LocationValue != detail.LocationValue ||
                        existingChequeDetail.BranchCode != detail.BankBranchCode;

                    if (isChanged)
                    {
                        existingChequeDetail.ChequeNo = detail.ChequeNumber;
                        existingChequeDetail.IssuedBankName = detail.BankName;
                        existingChequeDetail.ChequeAmount = detail.ReceiptAmount ?? 0;
                        existingChequeDetail.LocationValue = detail.LocationValue;
                        existingChequeDetail.BranchCode = detail.BankBranchCode;

                        await _FinanceUow.SaveChangesAsync();
                    }

                    continue;
                }

                if (depositBookSummary == null)
                {
                    depositBookSummary = new DepositBookSummary
                    {
                        DepositBookId = receipt.CashCounterDepositBookId ?? 0,
                        ReceiptModeValue = FinanceConstants.ReceiptDetail.ReceiptMode.Cheque,
                        CurrencyValue = receipt.ReceiptCurrencyValue,
                        ChequeReconciled = CommonConstants.No
                    };

                    depositBookSummary.depositBookChequeDetails ??= new Collection<DepositBookChequeDetail>();
                    depositBookSummary.depositBookChequeDetails.Add(new DepositBookChequeDetail(detail));

                    await _FinanceUow.DepositBookSummaryRepo.InsertDepositBookSummary(depositBookSummary);
                }
                else
                {
                    var chequeDetail = new DepositBookChequeDetail(detail);
                    chequeDetail.DepositBookSummaryId = depositBookSummary.Id;
                    await _FinanceUow.DepositBookChequeDetailRepo.AddAsync(chequeDetail);
                }

                await _FinanceUow.SaveChangesAsync();
            }
        }
        //public async Task ReverseRemittanceTransactions(Receipt receipt)
        //{
        //    if (receipt?.Remittances == null || receipt.Remittances.Count == 0)
        //        return;

        //    var validRemittances = receipt.Remittances
        //        .Where(x => x != null && x.InsurancePolicyId > 0)
        //        .ToList();

        //    if (!validRemittances.Any())
        //        return;

        //    // ✅ LIST ah send pannrom
        //    await ReverseRemittanceTransactionsAsync(receipt, validRemittances);
        //}
        //private async Task ReverseRemittanceTransactionsAsync(Receipt receipt, List<Remittance> remittances)
        //{
        //    if (remittances == null || remittances.Count == 0) return;

        //    var metaDataList = await GetConfigMetaDataAsync(LmsCommonConstants.TransactionType.PremiumReceiptCancelled);
        //    string GetMeta(string key) => GetRequiredMeta(metaDataList, key);

        //    var narrationTemplate = GetMeta(LmsCommonConstants.TransactionType.MetaDatas.ReceiptTransactionNarration);
        //    var creditNarrationTemplate = GetMeta(LmsCommonConstants.TransactionType.MetaDatas.ReceiptCreditTransactionNarration);
        //    var debitNarrationTemplate = GetMeta(LmsCommonConstants.TransactionType.MetaDatas.ReceiptDebitTransactionNarration);
        //    var creditLedgerCode = GetMeta(LmsCommonConstants.TransactionType.MetaDatas.ReceiptCreditLedgerCode);
        //    var debitLedgerCode = GetMeta(LmsCommonConstants.TransactionType.MetaDatas.ReceiptDebitLedgerCode);

        //    var configValues = await GetConfigValuesAsync(LmsCommonConstants.TransactionType.PremiumReceiptCancelled);
        //    string GetConfig(string key) => GetRequiredConfigDescription(configValues, key);

        //    var attrInvoiceNo = GetConfig(LmsCommonConstants.Attribute.InvoiceNo);
        //    var attrPolicyNo = GetConfig(LmsCommonConstants.Attribute.PolicyNo);
        //    var attrCustomerNo = GetConfig(LmsCommonConstants.Attribute.CustomerNo);
        //    var attrReceiptNo = GetConfig(LmsCommonConstants.Attribute.ReceiptNo);

        //    var debitLedgerId = await GetLedgerIdByCodeAsync(debitLedgerCode);
        //    var creditLedgerId = await GetLedgerIdByCodeAsync(creditLedgerCode);

        //    var details = new List<LedgerEntryLineItem>();
        //    var invoiceCache = new Dictionary<long, string>();
        //    var policyCache = new Dictionary<long, string>();

        //    foreach (var remittance in remittances)
        //    {
        //        var amount = remittance.RemittanceAmount ?? 0;
        //        if (amount <= 0) continue;

        //        //if (!invoiceCache.TryGetValue(remittance.InvoiceId ?? 0, out var invoiceNo)) {
        //        //    var invoice = await _FinanceUow.InvoiceRepo.GetByIdAsync(remittance.InvoiceId ?? 0);
        //        //    invoiceNo = invoice?.InvoiceNo; invoiceCache[remittance.InvoiceId ?? 0] = invoiceNo;
        //        //}

        //        //if (!policyCache.TryGetValue(remittance.InsurancePolicyId, out var policyNo)) {
        //        //    var policy = await _serviceCall.Member.GetPolicyById(remittance.InsurancePolicyId);
        //        //    policyNo = policy?.PolicyNo; policyCache[remittance.InsurancePolicyId] = policyNo;
        //        //}

        //        var commonAttributes = new Dictionary<string, string>
        //        {
        //            //{ attrInvoiceNo, invoiceNo },
        //            //{ attrPolicyNo, policyNo },
        //            { attrCustomerNo, remittance.MemberNo },
        //            { attrReceiptNo, receipt.ReceiptRefNo }
        //        };

        //        details.Add(new LedgerEntryLineItem
        //        {
        //            LedgerId = debitLedgerId,
        //            DebitAmount = amount,
        //            CreditAmount = 0,
        //            TransactionTypeValue = LmsCommonConstants.TransactionType.PremiumReceiptCancelled,
        //            Narration = string.Format(debitNarrationTemplate, receipt.ReceiptRefNo),
        //            Attributes = new Dictionary<string, string>(commonAttributes)
        //        });

        //        details.Add(new LedgerEntryLineItem
        //        {
        //            LedgerId = creditLedgerId,
        //            DebitAmount = 0,
        //            CreditAmount = amount,
        //            TransactionTypeValue = LmsCommonConstants.TransactionType.PremiumReceiptCancelled,
        //            Narration = string.Format(creditNarrationTemplate, receipt.ReceiptRefNo),
        //            Attributes = new Dictionary<string, string>(commonAttributes)
        //        });
        //    }


        //    if (!details.Any()) return;

        //    var request = new LedgerEntryRequest
        //    {
        //        SourceTypeValue = LmsCommonConstants.SourceType.Receipt,
        //        SourceId = receipt.Id,
        //        SourceRefNo = receipt.ReceiptRefNo,
        //        EffectiveDate = receipt.ReceivedDate ?? DateOnly.FromDateTime(DateTime.UtcNow),
        //        CurrencyValue = receipt.ReceiptCurrencyValue,
        //        TransactionNarration = string.Format(narrationTemplate,
        //        receipt.ReceiptRefNo),
        //        Details = details
        //    };

        //    await _ledgerWrapper.PostLedgerTransactionMulti(request);
        //}


        //public async Task ReverseCreditMemoTransactions(Receipt receipt)
        //{
        //    if (receipt?.ReceiptDetails == null || receipt.ReceiptDetails.Count == 0)
        //        return;

        //    var creditMemoReceiptDetails = receipt.ReceiptDetails
        //        .Where(x => x != null && x.Id > 0 && x.MemberId > 0 && x.ReceiptModeValue == FinanceConstants.ReceiptDetail.ReceiptMode.CreditMemo).ToList();

        //    if (!creditMemoReceiptDetails.Any()) return;

        //    // ✅ LIST ah send pannrom
        //    await ReverseCreditMemoTransactionsAsync(receipt, creditMemoReceiptDetails);
        //}

        //private async Task ReverseCreditMemoTransactionsAsync(Receipt receipt, List<ReceiptDetail> receiptDetails)
        //{
        //    if (receiptDetails == null || receiptDetails.Count == 0) return;

        //    var metaDataList = await GetConfigMetaDataAsync(LmsCommonConstants.TransactionType.PremiumReceiptCancelled);

        //    string GetMeta(string key) => GetRequiredMeta(metaDataList, key);
        //    var narrationTemplate = GetMeta(LmsCommonConstants.TransactionType.MetaDatas.CreditMemoReceiptTransactionNarration);
        //    var debitNarrationTemplate = GetMeta(LmsCommonConstants.TransactionType.MetaDatas.CreditMemoReceiptDebitTransactionNarration);
        //    var debitLedgerCode = GetMeta(LmsCommonConstants.TransactionType.MetaDatas.CreditMemoReceiptDebitLedgerCode);
        //    var creditNarrationTemplate = GetMeta(LmsCommonConstants.TransactionType.MetaDatas.CreditMemoReceiptCreditTransactionNarration);

        //    var creditLedgerCode = GetMeta(LmsCommonConstants.TransactionType.MetaDatas.CreditMemoReceiptCreditLedgerCode);

        //    var configValues = await GetConfigValuesAsync(LmsCommonConstants.TransactionType.PremiumReceipted);

        //    string GetConfig(string key) => GetRequiredConfigDescription(configValues, key);

        //    var attrMemberNo = GetConfig(LmsCommonConstants.Attribute.MemberNo);
        //    var attrCreditMemoNo = GetConfig(LmsCommonConstants.Attribute.CreditMemoNo);
        //    var attrCurrency = GetConfig(LmsCommonConstants.Attribute.Currency);
        //    var attrMemberAccountNo = GetConfig(LmsCommonConstants.Attribute.MemberACNO);

        //    var debitLedgerId = await GetLedgerIdByCodeAsync(debitLedgerCode);
        //    var creditLedgerId = await GetLedgerIdByCodeAsync(creditLedgerCode);

        //    var ledgerLines = new List<LedgerEntryLineItem>();

        //    foreach (var receiptDetail in receiptDetails)
        //    {
        //        if (string.IsNullOrEmpty(receiptDetail.TransactionNumber)) continue;

        //        var memberAccList = await _serviceCall.Customer.GetListOfMemberBankDetail(receiptDetail.MemberId.Value);

        //        var memberAccNo = memberAccList.Items.FirstOrDefault()?.AccountNo;

        //        var memberRefNo = (await _serviceCall.Member.GetMemberInfoByMemberId(receiptDetail.MemberId.Value)).MemberNo;

        //        var commonAttributes = new Dictionary<string, string>
        //        {
        //            { attrMemberNo, memberRefNo },
        //            { attrCreditMemoNo, receiptDetail.TransactionNumber },
        //            { attrCurrency, receipt.ReceiptCurrencyValue?.ToString() }
        //        };

        //        var debitAttributes = new Dictionary<string, string>(commonAttributes);

        //        if (!string.IsNullOrEmpty(memberAccNo)) debitAttributes[attrMemberAccountNo] = memberAccNo;

        //        var amount = receiptDetail.ReceiptAmount ?? 0;

        //        // ✅ DEBIT LINE (Reverse)
        //        ledgerLines.Add(new LedgerEntryLineItem
        //        {
        //            LedgerId = debitLedgerId,
        //            DebitAmount = amount,
        //            CreditAmount = 0,
        //            Narration = string.Format(debitNarrationTemplate, receipt.ReceiptRefNo, receiptDetail.TransactionNumber),
        //            TransactionTypeValue = FinanceConstants.TransactionType.PremiumReceiptCancelled,
        //            Attributes = debitAttributes
        //        });

        //        // ✅ CREDIT LINE (Reverse)
        //        ledgerLines.Add(new LedgerEntryLineItem
        //        {
        //            LedgerId = creditLedgerId,
        //            DebitAmount = 0,
        //            CreditAmount = amount,
        //            Narration = string.Format(creditNarrationTemplate, receipt.ReceiptRefNo),
        //            TransactionTypeValue = FinanceConstants.TransactionType.PremiumReceiptCancelled,
        //            Attributes = commonAttributes
        //        });
        //    }

        //    if (!ledgerLines.Any()) return;

        //    var request = new LedgerEntryRequest
        //    {
        //        SourceTypeValue = FinanceConstants.SourceType.Receipt,
        //        SourceId = receipt.Id,
        //        SourceRefNo = receipt.ReceiptRefNo,
        //        EffectiveDate = receipt.ReceiptReceivedDate ?? DateOnly.FromDateTime(DateTime.UtcNow),
        //        CurrencyValue = receipt.ReceiptCurrencyValue,
        //        TransactionNarration = string.Format(narrationTemplate, receipt.ReceiptRefNo),
        //        Details = ledgerLines
        //    };

        //    await _ledgerWrapper.PostLedgerTransactionMulti(request);
        //}
        //private async Task<List<ConfigMetaData>> GetConfigMetaDataAsync(string transactionType)
        //{
        //    var metaData = await _FinanceUow.ConfigMetaDataRepo
        //        .GetConfigMetadatasByIdAndConstant(FinanceConstants.TransactionType.AccountsTransactionId, transactionType);

        //    if (metaData == null || metaData.Count == 0)
        //        throw new BusinessException("Post Transaction base configurations are missing. Please contact the administrator.");

        //    return metaData;
        //}
        //private string GetRequiredMeta(List<ConfigMetaData> metaDataList, string key) =>
        //    metaDataList.FirstOrDefault(x => x.MetaDataName == key)?.MetaDataValue ??
        //    throw new BusinessException($"Configuration for '{key}' is missing. Please contact the administrator.");
        //private async Task<List<ConfigValue>> GetConfigValuesAsync(string transactionType)
        //{
        //    var configValues = await _FinanceUow.ConfigValueRepo
        //        .GetAllConfigValuesByConfigIdAndMetadataNameAndValue(
        //            FinanceConstants.Attribute.Id,
        //            FinanceConstants.Attribute.TransactionType,
        //            transactionType);

        //    if (configValues == null || configValues.Count == 0)
        //        throw new BusinessException("Post Transaction base Attribute configurations are missing. Please contact the administrator.");

        //    return configValues;
        //}
        //private string GetRequiredConfigDescription(List<ConfigValue> configValues, string key)
        //    => configValues.FirstOrDefault(x => x.ConfigConstant == key)?.Description ??
        //    throw new BusinessException($"Configuration for '{key}' is missing. Please contact the administrator.");
        //private async Task<long> GetLedgerIdByCodeAsync(string code)
        //{
        //    var ledgerId = await _FinanceUow.AccLedgerRepo.Query(x => x.CodeName == code).Select(x => x.Id).FirstOrDefaultAsync();
        //    if (ledgerId <= 0)
        //        throw new BusinessException($"Ledger for code '{code}' is missing. Please contact the administrator.");
        //    return ledgerId;
        //}
        //public virtual async Task PostCustomerTransactionAsync(Receipt receipt, List<Remittance> remittances)
        //{
        //    await PostLedgerTransactionAsync(receipt, remittances);
        //}

        //private async Task PostLedgerTransactionAsync(Receipt receipt, List<Remittance> remittances)
        //{
        //    var metaDataList = await GetConfigMetaDataAsync(FinanceConstants.TransactionType.PremiumReceipted);

        //    //string targetMetaDataValue = "LEDG_CUST_AC";

        //    //metaDataList.RemoveAll(x => x.MetaDataValue == targetMetaDataValue && x.MetaDataName ==InsureMetCommonConstants.TransactionType.MetaDatas.ReceiptCreditLedgerCode);

        //    string GetMeta(string key) => GetRequiredMeta(metaDataList, key);

        //    var narrationTemplate = GetMeta(FinanceConstants.TransactionType.MetaDatas.ReceiptTransactionNarration);
        //    var creditNarrationTemplate = GetMeta(FinanceConstants.TransactionType.MetaDatas.ReceiptCreditTransactionNarration);
        //    var creditLedgerCode = GetMeta(FinanceConstants.TransactionType.MetaDatas.ReceiptCreditLedgerCode);
        //    var debitNarrationTemplate = GetMeta(FinanceConstants.TransactionType.MetaDatas.ReceiptDebitTransactionNarration);
        //    var debitLedgerCode = GetMeta(FinanceConstants.TransactionType.MetaDatas.ReceiptDebitLedgerCode);

        //    var configValues = await GetConfigValuesAsync(FinanceConstants.TransactionType.PremiumReceipted);
        //    string GetConfig(string key) => GetRequiredConfigDescription(configValues, key);

        //    var attrInvoiceNo = GetConfig(FinanceConstants.Attribute.InvoiceNo);
        //    var attrPolicyNo = GetConfig(FinanceConstants.Attribute.PolicyNo);
        //    var attrCustomerNo = GetConfig(FinanceConstants.Attribute.CustomerNo);
        //    var attrReceiptNo = GetConfig(FinanceConstants.Attribute.ReceiptNo);

        //    var debitLedgerId = await GetLedgerIdByCodeAsync(debitLedgerCode);
        //    var creditLedgerId = await GetLedgerIdByCodeAsync(creditLedgerCode);

        //    var details = new List<LedgerEntryLineItem>();
        //    var invoiceCache = new Dictionary<long, string>();
        //    var policyCache = new Dictionary<long, string>();

        //    foreach (var remittance in remittances)
        //    {
        //        var amount = remittance.RemittanceAmount ?? 0;

        //        //// 🔹 Invoice No
        //        //if (!invoiceCache.TryGetValue(remittance.InvoiceId ?? 0, out var invoiceNo)) {
        //        //    var invoice = await _FinanceUow.InvoiceRepo.GetByIdAsync(remittance.InvoiceId ?? 0);
        //        //    invoiceNo = invoice.InvoiceNo;
        //        //    invoiceCache[remittance.InvoiceId ?? 0] = invoiceNo;
        //        //}

        //        // 🔹 Policy No
        //        if (!policyCache.TryGetValue(remittance.InsurancePolicyId, out var policyNo))
        //        {
        //            var policy = await _serviceCall.Member.GetPolicyById
        //                (remittance.InsurancePolicyId);

        //            policyNo = policy.PolicyNo;
        //            policyCache[remittance.InsurancePolicyId] = policyNo;
        //        }

        //        var commonAttributes = new Dictionary<string, string>
        //        {
        //            //{ attrInvoiceNo,  invoiceNo },
        //            { attrPolicyNo,   policyNo },
        //            { attrCustomerNo, remittance.MemberNo }, // if exists
        //            { attrReceiptNo,  receipt.ReceiptRefNo }
        //        };

        //        // 🔴 Debit – Bank
        //        details.Add(new LedgerEntryLineItem
        //        {
        //            LedgerId = debitLedgerId,
        //            DebitAmount = amount,
        //            CreditAmount = 0,
        //            TransactionTypeValue = FinanceConstants.TransactionType.PremiumReceipted,
        //            Narration = string.Format(debitNarrationTemplate, receipt.ReceiptRefNo),
        //            Attributes = new Dictionary<string, string>(commonAttributes)
        //        });

        //        // 🟢 Credit – Customer
        //        details.Add(new LedgerEntryLineItem
        //        {
        //            LedgerId = creditLedgerId,
        //            DebitAmount = 0,
        //            CreditAmount = amount,
        //            TransactionTypeValue = FinanceConstants.TransactionType.PremiumReceipted,
        //            Narration = string.Format(creditNarrationTemplate, receipt.ReceiptRefNo),
        //            Attributes = new Dictionary<string, string>(commonAttributes)
        //        });
        //    }


        //    var request = new LedgerEntryRequest
        //    {
        //        SourceTypeValue = FinanceConstants.SourceType.Receipt,
        //        SourceId = receipt.Id,
        //        SourceRefNo = receipt.ReceiptRefNo,
        //        EffectiveDate = receipt.ReceiptReceivedDate ?? DateOnly.FromDateTime(DateTime.UtcNow),
        //        CurrencyValue = receipt.ReceiptCurrencyValue,
        //        TransactionNarration = string.Format(narrationTemplate, receipt.ReceiptRefNo),
        //        Details = details
        //    };

        //    await _ledgerWrapper.PostLedgerTransactionMulti(request);
        //}
        //public virtual async Task PostCreditMemoTransactionsAsync(Receipt receipt, List<ReceiptDetail> receiptDetails)
        //{
        //    if (receiptDetails == null || receiptDetails.Count == 0)
        //        return;

        //    var metaDataList = await GetConfigMetaDataAsync(FinanceConstants.TransactionType.PremiumReceipted);

        //    string GetMeta(string key) => GetRequiredMeta(metaDataList, key);
        //    var narrationTemplate = GetMeta(FinanceConstants.TransactionType.MetaDatas.CreditMemoReceiptTransactionNarration);
        //    var debitNarrationTemplate = GetMeta(FinanceConstants.TransactionType.MetaDatas.CreditMemoReceiptDebitTransactionNarration);
        //    var debitLedgerCode = GetMeta(FinanceConstants.TransactionType.MetaDatas.CreditMemoReceiptDebitLedgerCode);
        //    var creditNarrationTemplate = GetMeta(FinanceConstants.TransactionType.MetaDatas.CreditMemoReceiptCreditTransactionNarration);
        //    var creditLedgerCode = GetMeta(FinanceConstants.TransactionType.MetaDatas.CreditMemoReceiptCreditLedgerCode);

        //    var configValues = await GetConfigValuesAsync(FinanceConstants.TransactionType.PremiumReceipted);

        //    string GetConfig(string key) => GetRequiredConfigDescription(configValues, key);

        //    var attrMemberNo = GetConfig(FinanceConstants.Attribute.MemberNo);
        //    var attrCreditMemoNo = GetConfig(FinanceConstants.Attribute.CreditMemoNo);
        //    var attrCurrency = GetConfig(FinanceConstants.Attribute.Currency);
        //    var attrMemberAccountNo = GetConfig(FinanceConstants.Attribute.MemberACNO);

        //    var debitLedgerId = await GetLedgerIdByCodeAsync(debitLedgerCode);
        //    var creditLedgerId = await GetLedgerIdByCodeAsync(creditLedgerCode);

        //    var ledgerLines = new List<LedgerEntryLineItem>();

        //    foreach (var receiptDetail in receiptDetails)
        //    {
        //        if (!receiptDetail.MemberId.HasValue || receiptDetail.MemberId <= 0)
        //            continue;

        //        var memberAccList =
        //            await _serviceCall.Member.GetListOfMemberBankDetail(
        //                receiptDetail.MemberId.Value);

        //        var memberAccNo =
        //            memberAccList.Items.FirstOrDefault()?.AccountNo;

        //        var memberRefNo =
        //            (await _serviceCall.Member.GetMemberInfoByMemberId(
        //                receiptDetail.MemberId.Value)).MemberNo;

        //        var commonAttributes = new Dictionary<string, string>
        //        {
        //            { attrMemberNo, memberRefNo },
        //            { attrCreditMemoNo, receiptDetail.TransactionNumber },
        //            { attrCurrency, receipt.ReceiptCurrencyValue?.ToString() }
        //        };

        //        var creditAttributes = new Dictionary<string, string>(commonAttributes);

        //        if (!string.IsNullOrEmpty(memberAccNo))
        //            creditAttributes[attrMemberAccountNo] = memberAccNo;

        //        var amount = receiptDetail.ReceiptAmount ?? 0;

        //        // ✅ Debit Line
        //        ledgerLines.Add(new LedgerEntryLineItem
        //        {
        //            LedgerId = debitLedgerId,
        //            DebitAmount = amount,
        //            CreditAmount = 0,
        //            Narration = string.Format(
        //                debitNarrationTemplate,
        //                receipt.ReceiptRefNo,
        //                receiptDetail.TransactionNumber),
        //            TransactionTypeValue =
        //                FinanceConstants.TransactionType.PremiumReceipted,
        //            Attributes = commonAttributes
        //        });

        //        // ✅ Credit Line
        //        ledgerLines.Add(new LedgerEntryLineItem
        //        {
        //            LedgerId = creditLedgerId,
        //            DebitAmount = 0,
        //            CreditAmount = amount,
        //            Narration = string.Format(
        //                creditNarrationTemplate,
        //                receipt.ReceiptRefNo),
        //            TransactionTypeValue =
        //                FinanceConstants.TransactionType.PremiumReceipted,
        //            Attributes = creditAttributes
        //        });
        //    }

        //    if (!ledgerLines.Any())
        //        return;

        //    var request = new LedgerEntryRequest
        //    {
        //        SourceTypeValue = FinanceConstants.SourceType.Receipt,
        //        SourceId = receipt.Id,
        //        SourceRefNo = receipt.ReceiptRefNo,
        //        EffectiveDate = receipt.ReceiptReceivedDate ??
        //                        DateOnly.FromDateTime(DateTime.UtcNow),
        //        CurrencyValue = receipt.ReceiptCurrencyValue,
        //        TransactionNarration = string.Format(
        //            narrationTemplate,
        //            receipt.ReceiptRefNo),
        //        Details = ledgerLines
        //    };

        //    // ✅ ONE TIME MULTI CALL
        //    await _ledgerWrapper.PostLedgerTransactionMulti(request);
        //}
        //public async Task InsertChangeReceiptStatusHistory(ChangeReceipt entity)
        //{
        //    bool shouldAddStatusHistory = false;

        //    if (entity.Id > 0)
        //    {
        //        var existingRecord = await _FinanceUow.ChangeReceiptRepo.Query(x => x.Id == entity.Id).AsTracking().FirstOrDefaultAsync();

        //        if (existingRecord == null || !string.Equals(existingRecord.ChangeReceiptStatusValue, entity.ChangeReceiptStatusValue))
        //            shouldAddStatusHistory = true;
        //    }
        //    else
        //    {
        //        shouldAddStatusHistory = true;
        //    }

        //    if (shouldAddStatusHistory)
        //    {
        //        var statusHistory = new ChangeReceiptStatusHistory
        //        {
        //            ChangedBy = _UserProfile.CurrentUser,
        //            ChangedDate = DateTime.UtcNow,
        //            StatusValue = entity.ChangeReceiptStatusValue
        //        };

        //        entity.ChangeReceiptStatusHistories ??= new Collection<ChangeReceiptStatusHistory>();
        //        entity.ChangeReceiptStatusHistories.Add(statusHistory);
        //    }
        //}
        //public async Task InitiateChangeReceiptWorkflow(ChangeReceipt changeReceipt)
        //{
        //    var workflowParams = new WorkflowParams
        //    {
        //        ProcessTypeId = WorkflowConstants.ProcessType.Id,
        //        ProcessTypeValue = FinanceConstants.WorkFlow.ChangeReceipt,
        //        ProcessRefId = changeReceipt.Id,
        //        SourceRefNo = changeReceipt.ChangeReceiptRefNo,
        //        AssignToInitiator = CommonConstants.True,
        //        AssignByWorkLoad = CommonConstants.True
        //    };

        //    var workflow = await _workflowWrapper.InitiateWorkflow(workflowParams);
        //    if (workflow == null) return;

        //    await SetChangeReceiptChilds(workflow, changeReceipt.Id);
        //}
        //private async Task SetChangeReceiptChilds(Workflows workflow, long changeReceiptId)
        //{
        //    var changeReceipt = await _FinanceUow.ChangeReceiptRepo.GetByIdAsync(changeReceiptId, true);

        //    await InsertChangeReceiptAssignOfficerHistory(changeReceipt, GetLatestAssignedOfficerHistory(workflow));
        //    InsertChangeReceiptEmailHistory(changeReceipt, GetLatestEmailHistory(workflow));

        //    await UpdateChangeReceiptAsync(changeReceipt);
        //}
        //private async Task InsertChangeReceiptAssignOfficerHistory(ChangeReceipt changeReceipt, WorkflowElementStepAssignedHistory? workflowElementStepAssignedHistory)
        //{
        //    if (workflowElementStepAssignedHistory is not null)
        //    {
        //        var assignedToUser = await _FinanceUow.ReceiptRepo.GetUserByUserLoginId(workflowElementStepAssignedHistory.AssignedTo);

        //        ChangeReceiptAssignedOfficerHistory assignedOfficer = new ChangeReceiptAssignedOfficerHistory();
        //        assignedOfficer.AssignedTo = workflowElementStepAssignedHistory.AssignedTo;
        //        assignedOfficer.StatusValue = changeReceipt.ChangeReceiptStatusValue ?? string.Empty;
        //        assignedOfficer.AssignedBy = _UserProfile.CurrentUser;
        //        assignedOfficer.AssignedDate = workflowElementStepAssignedHistory.AssignedDatetime;
        //        assignedOfficer.BranchValue = assignedToUser.BranchValue ?? string.Empty;

        //        changeReceipt.ChangeReceiptAssignedOfficerHistories ??= new Collection<ChangeReceiptAssignedOfficerHistory>();
        //        changeReceipt.ChangeReceiptAssignedOfficerHistories.Add(assignedOfficer);
        //    }
        //}
        //private WorkflowElementStepAssignedHistory? GetLatestAssignedOfficerHistory(Workflows entity)
        //{
        //    var lastWorkflowElementStep = entity.WorkflowElementSteps.OrderByDescending(x => x.Id).FirstOrDefault();
        //    if (lastWorkflowElementStep?.WorkflowElementStepAssignedHistories?.Count > 0)
        //    {
        //        return GetLatestAssignedOfficerHistory(lastWorkflowElementStep);
        //    }
        //    return default;
        //}
        //private void InsertChangeReceiptEmailHistory(ChangeReceipt changeReceipt, WorkflowElementStepEmailHistory? workflowElementStepEmailHistory)
        //{
        //    if (workflowElementStepEmailHistory is not null)
        //    {
        //        ChangeReceiptEmailHistory emailHistory = new ChangeReceiptEmailHistory();
        //        emailHistory.CommunicationTrackingId = workflowElementStepEmailHistory.CommunicationTrackingId;
        //        emailHistory.SentBy = _UserProfile.CurrentUser;
        //        emailHistory.SentDate = workflowElementStepEmailHistory.SentDate ?? DateTime.UtcNow;

        //        changeReceipt.ChangeReceiptEmailHistories ??= new Collection<ChangeReceiptEmailHistory>();
        //        changeReceipt.ChangeReceiptEmailHistories.Add(emailHistory);
        //    }
        //}
        //private WorkflowElementStepEmailHistory? GetLatestEmailHistory(Workflows entity)
        //{
        //    var workflowElementStep = entity.WorkflowElementSteps.OrderByDescending(x => x.Id).FirstOrDefault();
        //    if (workflowElementStep != null && workflowElementStep.WorkflowElementStepEmailHistories != null && workflowElementStep.WorkflowElementStepEmailHistories.Count > 0)
        //    {
        //        return GetLatestEmailHistory(workflowElementStep);
        //    }
        //    return default;
        //}
        //public virtual async Task<ChangeReceipt> UpdateChangeReceiptAsync(ChangeReceipt changeReceipt)
        //{
        //    if (changeReceipt != null && changeReceipt.Id > 0)
        //    {
        //        await InsertChangeReceiptStatusHistory(changeReceipt);
        //        changeReceipt.AddUpdateInfo(await _FinanceUow.SaveChangesAsync());
        //        return changeReceipt;
        //    }
        //    return new ChangeReceipt();
        //}
        //private WorkflowElementStepAssignedHistory? GetLatestAssignedOfficerHistory(WorkflowElementStep workflowElementStep)
        //{
        //    if (workflowElementStep == null || workflowElementStep.WorkflowElementStepAssignedHistories == null) return null;
        //    return workflowElementStep.WorkflowElementStepAssignedHistories.OrderByDescending(x => x.Id).FirstOrDefault();
        //}
        //private WorkflowElementStepEmailHistory? GetLatestEmailHistory(WorkflowElementStep workflowElementStep)
        //{
        //    if (workflowElementStep == null || workflowElementStep.WorkflowElementStepEmailHistories == null) return null;
        //    return workflowElementStep.WorkflowElementStepEmailHistories.OrderByDescending(x => x.Id).FirstOrDefault();
        //}
        //public async Task SelfAssignWorkFlowStep(ChangeReceipt changeReceipt, AssignedOfficerDetails request)
        //{
        //    var WorkflowParams = new WorkflowParams();
        //    WorkflowParams.ProcessTypeId = WorkflowConstants.ProcessType.Id;
        //    WorkflowParams.ProcessTypeValue = LmsCommonConstants.WorkFlow.ChangeReceipt;
        //    WorkflowParams.ProcessRefId = changeReceipt.Id;
        //    WorkflowParams.SourceRefNo = changeReceipt.ChangeReceiptRefNo;
        //    WorkflowParams.AssignToUserLoginId = _UserProfile.CurrentUser;

        //    var WorkFlow = await _workflowWrapper.SelfAssignWorkflowStep(WorkflowParams);
        //    if (WorkFlow == null) return;

        //    // var existingRecord = await _FinanceUow.ChangeReceiptRepo.GetByIdAsync(changeReceipt.Id, true);

        //    await InsertChangeReceiptAssignOfficerHistory(changeReceipt, GetLatestAssignedOfficerHistory(WorkFlow));
        //    InsertChangeReceiptEmailHistory(changeReceipt, GetLatestEmailHistory(WorkFlow));

        //    await UpdateChangeReceiptAsync(changeReceipt);
        //}
        //public async Task ReAssignWorkFlowStep(ChangeReceipt changeReceipt, AssignedOfficerDetails request)
        //{
        //    WorkflowParams WorkflowParams = new WorkflowParams();
        //    WorkflowParams.ProcessTypeId = WorkflowConstants.ProcessType.Id;
        //    WorkflowParams.ProcessTypeValue = LmsCommonConstants.WorkFlow.ChangeReceipt;
        //    WorkflowParams.ProcessRefId = changeReceipt.Id;
        //    WorkflowParams.SourceRefNo = changeReceipt.ChangeReceiptRefNo;
        //    WorkflowParams.AssignToUserLoginId = request.AssignedTo;

        //    var WorkFlow = await _workflowWrapper.AssignWorkflowStepToUser(WorkflowParams);
        //    if (WorkFlow == null) return;

        //    // var existingRecord = await _FinanceUow.ChangeReceiptRepo.GetByIdAsync(changeReceipt.Id);

        //    await InsertChangeReceiptAssignOfficerHistory(changeReceipt, GetLatestAssignedOfficerHistory(WorkFlow));
        //    InsertChangeReceiptEmailHistory(changeReceipt, GetLatestEmailHistory(WorkFlow));

        //    await UpdateChangeReceiptAsync(changeReceipt);
        //}
        //public async Task CompleteChangeReceiptStatusFlow(ChangeReceipt changeReceipt, ChangeReceiptNotes notes)
        //{
        //    WorkflowParams WorkflowParams = new WorkflowParams();
        //    WorkflowParams.ProcessTypeId = WorkflowConstants.ProcessType.Id;
        //    WorkflowParams.ProcessTypeValue = LmsCommonConstants.WorkFlow.ChangeReceipt;
        //    WorkflowParams.ProcessRefId = notes.ChangeReceiptId ?? 0;
        //    WorkflowParams.SourceRefNo = changeReceipt.ChangeReceiptRefNo;
        //    WorkflowParams.BaseEntity = changeReceipt;
        //    WorkflowParams.AssignByWorkLoad = true;
        //    var (currentflowStep, newflowStep) = await _workflowWrapper.CompleteWorkflowStep(WorkflowParams);
        //    if (newflowStep == null) return;

        //    await SetChangeReceiptChilds(newflowStep, changeReceipt.Id, notes);
        //}
        //private async Task SetChangeReceiptChilds(WorkflowElementStep newflowStep, long Id, ChangeReceiptNotes notes)
        //{
        //    var changeReceipt = await _FinanceUow.ChangeReceiptRepo.GetByIdAsync(Id, true);
        //    if (changeReceipt == null) return;

        //    changeReceipt.ChangeReceiptStatusValue = notes.StatusValue;

        //    await InsertChangeReceiptAssignOfficerHistory(changeReceipt, GetLatestAssignedOfficerHistory(newflowStep));
        //    InsertChangeReceiptEmailHistory(changeReceipt, GetLatestEmailHistory(newflowStep));
        //    await SetChangeReceiptStatusHistory(changeReceipt);
        //    await UpdateChangeReceiptAsync(changeReceipt);
        //}
        //private async Task SetChangeReceiptStatusHistory(ChangeReceipt changeReceipt)
        //{
        //    var statusHistory = new ChangeReceiptStatusHistory
        //    {
        //        ChangedBy = _UserProfile.CurrentUser,
        //        ChangedDate = DateTime.UtcNow,
        //        StatusValue = changeReceipt.ChangeReceiptStatusValue
        //    };

        //    changeReceipt.ChangeReceiptStatusHistories ??= new Collection<ChangeReceiptStatusHistory>();
        //    changeReceipt.ChangeReceiptStatusHistories.Add(statusHistory);
        //}
        //public async Task<T> PopulateDetailSourceInformationAsync<T>(T dto) where T : ICommonReceiptDetailDto
        //{
        //    //if (dto.MemberId > 0)
        //    //{
        //    //    var member = await _serviceCall.Member.GetMemberInfoByMemberId(dto.MemberId.Value);
        //    //    dto.MemberNo = member?.MemberNo ?? string.Empty;
        //    //    dto.MemberName = member?.MemberName ?? string.Empty;
        //    //}
        //    if (dto.ReceiptModeValue == FinanceConstants.ReceiptDetail.ReceiptMode.CreditMemo)
        //    {
        //        var creditMemo = await _FinanceUow.CreditMemoRepo.Query(x => x.CreditMemoRefNo == dto.TransactionNumber).FirstOrDefaultAsync();

        //        if (creditMemo != null)
        //        {
        //            dto.CreditMemoAvailableAmount = await creditMemoService.CalculateMemberAvailableAmount(creditMemo);
        //        }
        //    }

        //    return dto;
        //}
        //public async Task<T> GetMemberInformation<T>(T receipt) where T : ICommonReceiptDto
        //{
        //    if (receipt.MemberId > 0)
        //    {
        //        var member = await _serviceCall.Member.GetMemberInfoByMemberId(receipt.MemberId);
        //        receipt.MemberNo = member?.MemberNo ?? string.Empty;
        //        receipt.MemberName = member?.MemberName ?? string.Empty;
        //    }
        //    return receipt;
        //}
        //public async Task<T> PopulateSourceInformationAsync<T>(T dto) where T : ICommonRemittanceDto
        //{
        //    if (dto == null) throw new ArgumentNullException(nameof(dto));

        //    if (dto.MemberId is not null && dto.MemberId > 0)
        //    {
        //        var Member = await _serviceCall.Member.GetMemberInfoByMemberId(dto.MemberId.Value);

        //        dto.MemberNo = Member?.MemberNo ?? string.Empty;
        //        dto.MemberName = Member?.MemberName ?? string.Empty;

        //        if (dto.MemberNo != null)
        //        {
        //            dto.PolicyItems = await _serviceCall.Member.GetPolicyDDLByMember(0, dto.MemberNo);
        //        }
        //        //dto.invoiceItems = await invoiceService.GetAllInvoicesByPolicyId(dto.InsurancePolicyId, dto.ReceiptCurrenyValue);

        //        //if (dto.InvoiceId is not null && dto.InvoiceId > 0) {
        //        //    //var invoice = await invoiceService.GetInvoiceHeaderInformationById(dto.InvoiceId.Value);

        //        //    if (invoice != null) {
        //        //        dto.InvoiceNo = invoice.InvoiceNo;
        //        //        dto.InvoiceAmount = invoice.InvoiceAmount;
        //        //        dto.InvoiceCurrencyValue = invoice.CurrencyValue;
        //        //        dto.InvoiceCurrency = invoice.Currency;
        //        //        dto.PolicyAmount = invoice.PolicyAmount;
        //        //        dto.TaxAmount = invoice.TaxAmount;
        //        //    }
        //    }
        //    dto.ReceiptCurrenyDescription = await _FinanceUow.ConfigValueRepo.LoadConfigDescription(FinanceConstants.Currency.Id, dto.ReceiptCurrenyValue);
        //}

        //    return dto;
        //}

        ////public async Task<T> GetInvoiceInformationByInvoiceNo<T>(T dto, DateOnly receiptReceivedDate) where T : ICommonRemittanceDto {
        ////    if (dto.InvoiceId is not null && dto.InvoiceId > 0) {
        ////        var invoiceDto = await invoiceService.GetInvoiceHeaderInformationById(dto.InvoiceId ?? 0);
        ////        if (invoiceDto == null) return dto;

        ////        _mapper.Map(invoiceDto, dto);

        ////        dto.RemittanceAmount = await _FinanceUow.InvoiceRepo.GetInvoiceAvailableAmount(dto.InvoiceId);

        ////        await CalculateRemittanceLogic(dto, receiptReceivedDate);

        ////    }
        ////    return await PopulateSourceInformationAsync(dto);
        ////}

        //public async Task<T> CalculateRemittanceLogic<T>(T dto, DateOnly receiptReceivedDate) where T : ICommonRemittanceDto
        //{

        //    var companyCurrency = ApplicationWrapper
        //        .GetCompanyInfoFromToken(_UserProfile.Token)
        //        .CurrencyValue;

        //    if (string.IsNullOrEmpty(companyCurrency))
        //        throw new BusinessException("Company Currency not exists in Token.");

        //    var ConversionRate = await _FinanceUow.ConfigMetaDataRepo.GetConfigMetadataValueByIdAndConstantAndMetadataName(
        //        FinanceConstants.RefundRequest.ConverionRate.Id, FinanceConstants.RefundRequest.ConverionRate.Conver_Rate_value, FinanceConstants.RefundRequest.ConverionRate.Conver_Rate_Meta_data);
        //    dto.ConversionRate = Convert.ToDecimal(ConversionRate);

        //    if (dto.RemittanceAmount.HasValue)
        //    {
        //        dto.ConversionAmount = dto.RemittanceAmount.Value * dto.ConversionRate;
        //    }
        //    else
        //    {
        //        dto.ConversionAmount = null;
        //    }
        //    dto.ConversionDate = receiptReceivedDate;

        //    return dto;
        //}

        public async Task GetAdditionalInformationsAsync<T>(T receipt) where T : ICommonReceiptDto
        {
            var deposit = await _FinanceUow.DepositBookRepo.GetByIdAsync(receipt?.CashCounterDepositBookId);
            if (deposit == null) return;

            var assignedCashier = await assignedCashierService.GetCashierByCashierId(deposit.CashCounterAssignedCashierId);
            if (assignedCashier == null) return;

            var cashCounter = await cashCounterService.GetCashCounterById(deposit.CashCounterId);
            if (cashCounter == null) return;

            receipt.DepositBookNo = deposit.DepositBookNo;
            receipt.CashierLoginId = assignedCashier.AssignedTo;
            receipt.CashierFullName = assignedCashier.AssignedToFullName ?? string.Empty;
            receipt.CashCounterRefNo = cashCounter.CashCounterRefNo;
            receipt.CashCounterId = cashCounter.Id;
            receipt.CashierId = assignedCashier.Id;

            receipt.IsAmountEditable = deposit.StatusValue is FinanceConstants.DepositBook.DepositBookStatus.Open
                ? CommonConstants.True
                : CommonConstants.False;

            var user = await _FinanceUow.ReceiptRepo.GetUserByUserLoginId(assignedCashier?.AssignedTo);

            receipt.ReceivedBranchValue = user.BranchValue;
            receipt.ReceivedBranchDescription = await _FinanceUow.ConfigValueRepo.LoadConfigDescription(CommonConstants.Branch.Id, user.BranchValue) ?? string.Empty;
        }

        public async Task<T> PopulateSourceInformationAsync<T>(T dto) where T : ICommonRemittanceDto
        {
            if (dto == null) throw new ArgumentNullException(nameof(dto));

            if (dto.CustomerId is not null && dto.CustomerId > 0)
            {
                var cdto = await _customerService.GetCustomerByIdAsync(dto.CustomerId.Value);

                /* var Member = await _serviceCall.Customer.GetCustomerInfoByCustomerId(dto.CustomerId.Value);
                dto.CustomerNo = Member?.CustomerNo ?? string.Empty;
                dto.CustomerName = Member?.CustomerName ?? string.Empty;
                */

                dto.ReceiptCurrenyDescription = await _FinanceUow.ConfigValueRepo.LoadConfigDescription(LmsCommonConstants.Currency.Id, dto.ReceiptCurrenyValue);
            }

            return dto;
        }
    }
}
