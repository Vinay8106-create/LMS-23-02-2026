namespace LMS.Dto
{
    public class PenaltyWaiverRequestDocumentDto
    {
        public long Id { get; set; }
        public long PenaltyWaiverRequestId { get; set; }
        public string DocumentTypeValue { get; set; }
        public string DocumentType { get; set; }
        public string? IsMandatory { get; set; }
    }
}
