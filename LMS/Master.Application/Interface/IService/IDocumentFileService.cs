using LMS.Dto;

namespace Master.Application
{
    public interface IDocumentFileService
    {
        Task<DocumentFileDto> SaveDocumentFile(DocumentFileDto request);
        Task<DocumentFileDto> GetDocumentFile(long documentFileDtoId);
        Task<SuccessResponse> DeleteDocumentFile(long documentFileId);
        //Task<DocumentFileDto> UpdateDocumentFile(long documentFileId, DocumentFileDto updatingDocumentFile);
    }
}