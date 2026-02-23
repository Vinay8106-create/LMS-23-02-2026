namespace Finance.Domain
{
    public class TaxSearchViewModel
    {
        public long Id { get; set; }
        public string? TaxCodeValue { get; set; }
        public string? TaxCodeDescription { get; set; }
        public string? TaxName { get; set; }
        public DateTime? EffectiveDate { get; set; }
        public string? StatusValue { get; set; }
        public string? StatusDescription { get; set; }
        public decimal? TaxPercentage { get; set; }
    }
}
