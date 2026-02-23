namespace LMS.Dto {
    public class LedgerPostingRequest {
        public string SourceTypeValue { get; set; }
        public long SourceId { get; set; }
        public string DocumentNumber { get; set; }
        public DateOnly TransactionDate { get; set; }
        public DateOnly EffectiveDate { get; set; }
        public string Narration { get; set; }
        public string CurrencyValue { get; set; }

        public List<LedgerPostingDetail> TransactionDetails { get; set; } = new();
    }

    public class LedgerPostingDetail {
        public long LedgerId { get; set; }
        public decimal DebitAmount { get; set; } = 0.0M;
        public decimal CreditAmount { get; set; } = 0.0M;
        public string TransactionTypeValue { get; set; }
        public string Narration { get; set; }
        public DateOnly EffectiveDate { get; set; }
        public string DocumentNumber { get; set; }
        public List<PostingAttributeDto> Attributes { get; set; } = new();
    }
    public class PostingAttributeDto {
        public string SourceReferenceTypeValue { get; set; }

        public long SourceReferenceId { get; set; }

        public string? SourceReferenceDocumentNumber { get; set; }

        public string AttributeName { get; set; }

        public string AttributeValue { get; set; }
    }

    public class LedgerEntry {
        public string SourceTypeValue { get; set; }
        public long SourceId { get; set; }
        public string SourceRefNo { get; set; }
        public DateOnly EffectiveDate { get; set; }
        public string CurrencyValue { get; set; }

        public string TransactionTypeValue { get; set; }
        public string TransactionNarration { get; set; }
        public decimal postingAmount { get; set; }

        public long DebitLedgerId { get; set; }
        public string DebitTransactionNarration { get; set; }
        public Dictionary<string, string> DebitTransactionAttribute { get; set; }

        public long CreditLedgerId { get; set; }
        public string CreditTransactionNarration { get; set; }
        public Dictionary<string, string> CreditTransactionAttribute { get; set; }


    }
    public class LedgerEntryRequest {
        public string SourceTypeValue { get; set; }
        public long SourceId { get; set; }
        public string SourceRefNo { get; set; }
        public DateOnly EffectiveDate { get; set; }
        public string CurrencyValue { get; set; }
        public string TransactionNarration { get; set; }

        // ✅ Multiple rows
        public List<LedgerEntryLineItem> Details { get; set; }
    }
    public class LedgerEntryLineItem {
        public long LedgerId { get; set; }
        public decimal DebitAmount { get; set; }
        public decimal CreditAmount { get; set; }
        public string Narration { get; set; }
        public string TransactionTypeValue { get; set; }

        public Dictionary<string, string> Attributes { get; set; }
    }
}
