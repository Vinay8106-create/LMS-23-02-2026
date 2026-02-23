using AutoMapper;
using Galaxy.Domain.Exceptions;
using Galaxy.Infra;
using LMS.Dto;
using LMS.Utility;
using Master.Application;
using Master.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System.Net;

namespace Master.Infra
{
    public class PhotoFileRepo : Repository<PhotoFile>, IPhotoFileRepo
    {
        private readonly DbContext _dbContext;
        protected readonly IServiceProvider _serviceProvider;

        public PhotoFileRepo(DbContext dbContext, IServiceProvider serviceProvider) : base((DbContext)dbContext)
        {
            _dbContext = dbContext;
            _serviceProvider = serviceProvider;
        }

        public virtual async Task GetFileContent(PhotoFileDto document)
        {
            string filePath = FileWrapper.GetPlatFormFilePath(document.RelativePath, document.FileName);
            if (!FileWrapper.IsFileExists(filePath))
                return;
            byte[] fileBytes = FileWrapper.GetFileAsByteArrayFromFilePath(filePath);
            if (fileBytes == null || fileBytes.Length == 0)
                return;

            document.byteFileContent = fileBytes;
            document.base64FileContent = $"data:{document.getActualFileType};base64,{Convert.ToBase64String(fileBytes)}";
        }

        public virtual async Task<PhotoFile> InsertPhotoFileAsync(PhotoFile photFile)
        {
            await AddAsync(photFile);
            return photFile;
        }

        public virtual async Task<PhotoFile> UpdatePhotoFileAsync(PhotoFileDto request)
        {
            var existingAddress = Query(x => x.Id == request.Id, true).FirstOrDefault();
            if (existingAddress == null)
                throw new BusinessException("Existing PhotoFile not found.Please Refresh and Try again Later", HttpStatusCode.BadRequest);
            // Using DI injection
            _serviceProvider.GetRequiredService<IMapper>().Map(request, existingAddress);
            bool IsObjectChange = Update(existingAddress);
            return existingAddress;
        }
    }
}

