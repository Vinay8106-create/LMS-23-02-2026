using Galaxy.Domain.Models;
using LMS.Constants;

namespace Finance.Domain
{
    public class Remittance : BaseEntity
    {
        public long Id { get; set; }
        public long? ReceiptId { get; set; }
        public long? LoanAccountId { get; set; }
        public long? LoanApplicationId { get; set; }
        public int? RemittanceCodeId { get; set; } = FinanceConstants.Remittance.RemittanceCode.Id;
        public string? RemittanceCodeValue { get; set; }
        public virtual ConfigValue? RemittanceCode { get; set; }
        public long? CustomerId { get; set; }
        public string? CustomerName { get; set; }
        public string? RemittanceRefNo { get; set; }
        public string? CustomerNo { get; set; }
        public int Month { get; set; }
        public int Year { get; set; }
        public int? RemittanceStatusId { get; set; } = FinanceConstants.Remittance.RemittanceStatus.Id;
        public string? RemittanceStatusValue { get; set; }
        public virtual ConfigValue? RemittanceStatus { get; set; }
        public int? AllocationStatusId { get; set; } = FinanceConstants.Remittance.RemittanceAllocation.Id;
        public string? AllocationStatusValue { get; set; }
        public virtual ConfigValue? AllocationStatus { get; set; }
        public decimal? RemittanceAmount { get; set; }
        public int? RemittanceCurrencyId { get; set; } = LmsCommonConstants.Currency.Id;
        public string? RemittanceCurrencyValue { get; set; }
        public virtual ConfigValue? RemittanceCurrency { get; set; }
        public decimal? ConversionRate { get; set; }
        public decimal? ConversionAmount { get; set; }
        public DateOnly? ConversionDate { get; set; }
        public virtual Receipt? Receipt { get; set; }
        public virtual CreditMemo CreditMemo { get; set; }

    }


}
