using Galaxy.Application;
using LMS.Dto;
using Master.Domain;

namespace Master.Application
{
    public interface IPhotoFileRepo : IRepository<PhotoFile>
    {
        Task GetFileContent(PhotoFileDto photoFileDto);
        Task<PhotoFile> InsertPhotoFileAsync(PhotoFile photFile);
        Task<PhotoFile> UpdatePhotoFileAsync(PhotoFileDto request);
    }
}