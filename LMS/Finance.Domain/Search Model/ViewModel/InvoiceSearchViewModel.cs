
namespace Finance.Domain
{
    public class InvoiceSearchViewModel
    {
        public long Id { get; set; }
        public long PolicyId { get; set; }
        public string? InvoiceRefNo { get; set; }
        public string? PolicyRefNo { get; set; }
        public string? MemberNo { get; set; }
        public string? MemberName { get; set; }
        public DateOnly? InvoiceDate { get; set; }
        public DateOnly? InvoiceDueDate { get; set; }
        public string? CurrencyValue { get; set; }
        public string? CurrencyDescription { get; set; }
        public decimal? InvoiceAmount { get; set; }
        public string? StatusValue { get; set; }
        public string? StatusDescription { get; set; }
        public decimal? TaxAmount { get; set; }
        public decimal? PolicyAmount { get; set; }

    }
}
