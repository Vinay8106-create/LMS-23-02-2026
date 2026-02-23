using Galaxy.Domain.Models;
using LMS.Constants;
using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations.Schema;

namespace Finance.Domain
{
    public class CreditMemo : BaseEntity, ISoftDelete
    {
        public long Id { get; set; }
        public string CreditMemoRefNo { get; set; }
        public long CustomerId { get; set; }
        public long? RemittanceId { get; set; }
        public decimal AvailableAmount { get; set; }
        public DateOnly RemittanceDate { get; set; }
        public decimal RemittanceAmount { get; set; }
        public DateOnly CreditMemoDate { get; set; }
        public decimal CreditMemoAmount { get; set; }
        public int CurrencyId { get; set; }
        public string CurrencyValue { get; set; }
        public int CreditMemoStatusId { get; set; } = FinanceConstants.CreditMemoConstant.Status.Id;
        public string CreditMemoStatusValue { get; set; }

        [NotMapped]
        public virtual ConfigValue? Currency { get; set; }
        [NotMapped]
        public virtual ConfigValue? Status { get; set; }
        [NotMapped]
        public virtual Remittance? Remittance { get; set; }
        [NotMapped]
        public virtual Collection<CreditMemoAssignedOfficerHistory>? CreditMemoAssignedOfficerHistories { get; set; }
        [NotMapped]
        public virtual Collection<CreditMemoStatusHistory>? CreditMemoStatusHistories { get; set; }
        [NotMapped]
        public virtual Collection<CreditMemoNotes>? CreditMemoNotes { get; set; }
        [NotMapped]
        public virtual Collection<CreditMemoEmailHistory>? CreditMemoEmailHistories { get; set; }
        public bool IsDeleted { get; set; }
    }
}
