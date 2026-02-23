using Galaxy.Application;
using LMS.Dto;
using Master.Domain;

namespace Master.Application
{
    public interface IDocumentFileRepo : IRepository<DocumentFile>
    {
        Task GetFileContent(DocumentFileDto documentFileDto);
        Task<DocumentFile> InsertDocumentFileAsync(DocumentFile documentFile);
        Task<DocumentFile> UpdateDocumentFileAsync(DocumentFileDto request);
        Task<DocumentFile> GetDocumentFileById(long documentId, bool isTracking = false);
    }
}