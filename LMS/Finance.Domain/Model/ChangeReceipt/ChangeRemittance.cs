using Galaxy.Domain.Models;

namespace Finance.Domain
{
    public class ChangeRemittance : BaseEntity
    {
        public long Id { get; set; }
        public long? ChangeReceiptId { get; set; }
        public long? OriginalReceiptId { get; set; }
        public long? OriginalRemittanceId { get; set; }
        public string? ChangeRemittanceRefNo { get; set; }
        public int? RemittanceCodeId { get; set; }
        public string? RemittanceCodeValue { get; set; }
        public virtual ConfigValue? RemittanceCode { get; set; }
        public long? CustomerId { get; set; }
        public string? CustomerName { get; set; }
        public string? CustomerNo { get; set; }
        public int? Month { get; set; }
        public int? Year { get; set; }
        public int? RemittanceStatusId { get; set; }
        public string? RemittanceStatusValue { get; set; }
        public virtual ConfigValue? RemittanceStatus { get; set; }
        public int? AllocationStatusId { get; set; }
        public string? AllocationStatusValue { get; set; }
        public virtual ConfigValue? AllocationStatus { get; set; }
        public decimal? RemittanceAmount { get; set; }
        public int? RemittanceCurrencyId { get; set; }
        public string? RemittanceCurrencyValue { get; set; }
        public virtual ConfigValue? RemittanceCurrency { get; set; }
        public decimal? ConversionRate { get; set; }
        public decimal? ConversionAmount { get; set; }
        public long InsurancePolicyId { get; set; }
        public long? MovedToAccount { get; set; }
        public string? BouncedChequeNo { get; set; }

        public virtual ChangeReceipt? ChangeReceipt { get; set; }
    }
}
