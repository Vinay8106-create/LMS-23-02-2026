using LMS.Dto;

namespace Master.Application
{
    public interface IPhotoFileService
    {
        Task<PhotoFileDto> CreatePhotoFile();
        Task<PhotoFileDto> SavePhotoFile(PhotoFileDto photoFile);
        Task<SuccessResponse> DeletePhotoFile(long photoFileId);
        Task<PhotoFileDto> GetPhotoFile(long photoFileId);
        Task<ByteResponse> ViewOrDownloadPhotoFile(long photoFileId);
        Task<PhotoFileDto> CopyPhotoFile(long sourcePhotoFileId, string folderName, string subFolderName);
        Task<List<PhotoFileDto>> GetAllPhotoFiles(List<long> photoFileIds);
        Task<PhotoFileDto> UpdatePhotoFile(long photoFileId, PhotoFileDto updatingPhotoFile);
    }
}