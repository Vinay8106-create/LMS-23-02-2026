using AutoMapper;
using Galaxy.Domain.Exceptions;
using Galaxy.Domain.Models;
using Galaxy.Dto;
using Galaxy.Utility;
using LMS.Constants;
using LMS.Dto;
using LMS.Utility;
using Master.Domain;
using Microsoft.EntityFrameworkCore;
using System.Net;

namespace Master.Application {
    public class PhotoFileService : IPhotoFileService {
        protected readonly IMasterUow _imasterUow;
        protected readonly IMapper _mapper;
        public PhotoFileService(IMasterUow masterUow, IMapper mapper) {
            _imasterUow = masterUow;
            _mapper = mapper;
        }

        public virtual async Task<PhotoFileDto> CopyPhotoFile(long photoFileId, string FolderName, string SubFolderName) {
            var photFileDto = await GetPhotoFile(photoFileId);
            if (photFileDto.Msg != null && photFileDto.Msg.ErrorMessage != null && photFileDto.Msg.ErrorMessage.Count > 0)
                return photFileDto;
            photFileDto.Id = 0;
            photFileDto.RelativePath = await ConstructDocumentFilePath(FolderName, SubFolderName);

            return await SavePhotoFile(photFileDto);
        }

        public virtual async Task<PhotoFileDto> CreatePhotoFile() {
            return new PhotoFileDto();
        }
        public virtual async Task<SuccessResponse> DeletePhotoFile(long photoFileId) {
            SuccessResponse successResponse = new SuccessResponse();
            if (photoFileId <= 0)
                successResponse.IsDeleted = false;
            var photoFile = await _imasterUow.PhotoFileRepo.GetByIdAsync(photoFileId, true);

            if (photoFile != null && photoFile.Id > 0) {
                await _imasterUow.BeginTransactionAsync();
                _imasterUow.PhotoFileRepo.Delete(photoFile);
                await _imasterUow.SaveChangesAsync();
                successResponse.IsDeleted = true;
                successResponse.Msg.InfoMessage = _mapper.Map<uMessageDto>(await _imasterUow.MessageRepo.GetMessageByNo(1008));
                successResponse.Msg.InfoMessage.Msg = string.Format(successResponse.Msg.InfoMessage.Msg, "Deleted Successfully");
                await _imasterUow.CommitTransactionAsync();
                return successResponse;
            }
            else {
                successResponse.IsDeleted = false;
                successResponse.Msg.ErrorMessage ??= new List<uMessageDto>();
                var message = (await _imasterUow.MessageRepo.GetMessageByNo(2038));
                throw new BusinessException(message.Msg, HttpStatusCode.BadRequest);
            }
        }

        public virtual async Task<List<PhotoFileDto>> GetAllPhotoFiles(List<long> photoFileIds) {
            if (photoFileIds == null || !photoFileIds.Any())
                return new List<PhotoFileDto>();
            return _mapper.Map<List<PhotoFileDto>>(await _imasterUow.PhotoFileRepo.Query(d => photoFileIds.Contains(d.Id)).ToListAsync());
        }

        public virtual async Task<PhotoFileDto> GetPhotoFile(long photoFileId) {
            PhotoFileDto PhotoFileDto = new PhotoFileDto();
            if (photoFileId == 0)
                throw new BusinessException((await _imasterUow.MessageRepo.GetMessageByNo(2, "PhotoFile Id")).Msg, HttpStatusCode.BadRequest);
            var PhotoFile = await _imasterUow.PhotoFileRepo.GetByIdAsync(photoFileId);
            if (PhotoFile == null)
                throw new BusinessException((await _imasterUow.MessageRepo.GetMessageByNo(70)).Msg, HttpStatusCode.BadRequest);
            if (PhotoFile.Id > 0)
                PhotoFile.infoMessge = await _imasterUow.MessageRepo.GetMessageByNo(71);
            PhotoFileDto = _mapper.Map<PhotoFileDto>(PhotoFile);
            await _imasterUow.PhotoFileRepo.GetFileContent(PhotoFileDto);
            return PhotoFileDto;
        }

        public virtual async Task<PhotoFileDto> SavePhotoFile(PhotoFileDto request) {
            var photFile = _mapper.Map<PhotoFile>(request);
            photFile.errorMsgList = new List<uMessage>();
            photFile.FileSize = 0;
            if (string.IsNullOrEmpty(photFile.FileName))
                return request;
            if (!string.IsNullOrWhiteSpace(request.FolderName) && !string.IsNullOrWhiteSpace(request.SubFolderName))
                photFile.RelativePath = await ConstructDocumentFilePath(request.FolderName, request.SubFolderName);
            else
                photFile.RelativePath = request.RelativePath;

            if (string.IsNullOrEmpty(photFile.RelativePath))
                return request;

            decimal fileSize;
            string baseFileName = Path.GetFileNameWithoutExtension(photFile.FileName);
            string fileExtension = Path.GetExtension(photFile.FileName);
            string fileName = baseFileName + fileExtension;

            string relativePath = FileWrapper.GetPlatFormFilePath(photFile.RelativePath);
            if (!Directory.Exists(relativePath))
                Directory.CreateDirectory(relativePath);

            string fullPath = FileWrapper.GetPlatFormFilePath(relativePath, fileName);

            // Ensure unique file name
            int count = 1;
            while (FileWrapper.IsFileExists(fullPath)) {
                fileName = $"{baseFileName}({count}){fileExtension}";
                fullPath = FileWrapper.GetPlatFormFilePath(relativePath, fileName);
                count++;
            }

            // Final resolved file path
            string actualFilePath = CommonUtil.GetPlatformFilePath(Path.Combine(relativePath, fileName));

            if (FileWrapper.WriteFile(relativePath, fileName, photFile.base64FileContent, out fileSize)) {
                photFile.FileName = fileName;
                photFile.RelativePath = relativePath;
                photFile.FileSize = fileSize;
                photFile.FileType = photFile.getActualFileType;

                await ValidateDocumentFileMandatoryFields(photFile);

                if (photFile.HasError)
                    return new PhotoFileDto();

                photFile = photFile.Id > 0
                         ? await _imasterUow.PhotoFileRepo.UpdatePhotoFileAsync(request)
                     : await _imasterUow.PhotoFileRepo.InsertPhotoFileAsync(photFile);
                await _imasterUow.SaveChangesAsync();
            }

            photFile.infoMessge = new uMessage();
            photFile.infoMessge = await _imasterUow.MessageRepo.GetMessageByNo(7001);
            return _mapper.Map<PhotoFileDto>(photFile);
        }

        private async Task ValidateDocumentFileMandatoryFields(PhotoFile photoFile) {
            await AddErrorIf(() => string.IsNullOrWhiteSpace(photoFile.FileType), "File Type");
            await AddErrorIf(() => string.IsNullOrWhiteSpace(photoFile.FileName), "File Name");
            await AddErrorIf(() => string.IsNullOrWhiteSpace(photoFile.RelativePath), "Relative Path");
            await AddErrorIf(() => (photoFile.FileSize == 0.0M), "File Size");

            async Task AddErrorIf(Func<bool> condition, string fieldName) {
                if (condition())
                    throw new BusinessException(await _imasterUow.MessageRepo.GetMessageByNo(2, fieldName), HttpStatusCode.BadRequest);
            }
        }

        public virtual async Task<PhotoFileDto> UpdatePhotoFile(long photoFileId, PhotoFileDto updatePhotoFile) {
            var photoFile = await GetPhotoFile(photoFileId);
            if (photoFile.Msg != null && photoFile.Msg.ErrorMessage != null && photoFile.Msg.ErrorMessage.Count > 0)
                return photoFile;
            _mapper.Map(updatePhotoFile, photoFile);
            return await SavePhotoFile(photoFile);
        }

        public virtual async Task<ByteResponse> ViewOrDownloadPhotoFile(long photoFileId) {
            var photoFileDto = await GetPhotoFile(photoFileId);
            // Return error message if document retrieval failed
            if (photoFileDto.Msg != null && photoFileDto.Msg.ErrorMessage != null && photoFileDto.Msg.ErrorMessage.Count > 0) {
                return new ByteResponse {
                    Msg = new AppMessage { ErrorMessage = photoFileDto.Msg.ErrorMessage }
                };
            }

            var photoFile = _mapper.Map<PhotoFile>(photoFileDto);

            // Validate file path and name
            if (string.IsNullOrWhiteSpace(photoFile.RelativePath) || string.IsNullOrWhiteSpace(photoFile.FileName))
                return await CreateErrorResponse(7002);

            string filePath = FileWrapper.GetPlatFormFilePath(photoFile.RelativePath, photoFile.FileName);

            if (!FileWrapper.IsFileExists(filePath))
                return await CreateErrorResponse(7004); //The system is unable to find the Photo file. The Photo file does not exist.

            // Read file bytes
            byte[] fileBytes = FileWrapper.GetFileAsByteArrayFromFilePath(filePath);

            if (fileBytes == null || fileBytes.Length == 0)
                return await CreateErrorResponse(7005); // The system is unable to read the Photo file.

            photoFile.byteFileContent = fileBytes;
            photoFile.base64FileContent = $"data:{photoFile.getActualFileType};base64,{Convert.ToBase64String(fileBytes)}";

            return new ByteResponse {
                base64FileContent = photoFile.base64FileContent,
                ByteData = fileBytes,
                ContentType = photoFile.getActualFileType,
                FileName = photoFile.FileName
            };
        }

        private async Task<ByteResponse> CreateErrorResponse(int messageNo) {
            throw new BusinessException((await _imasterUow.MessageRepo.GetMessageByNo(messageNo)).Msg, true, HttpStatusCode.Accepted);
        }

        public virtual async Task<string> ConstructDocumentFilePath(string FolderName, string SubFolderName) {
            string attachmentPath = await _imasterUow.ConfigMetaDataRepo.GetConfigMetadataValueByIdAndConstantAndMetadataName
                                            (MasterConstants.AttachmentPath.AttachmentPathId,
                                            MasterConstants.AttachmentPath.AttachmentFolder,
                                            MasterConstants.AttachmentPath.AttachmentFolderMetadataName);
            if (string.IsNullOrWhiteSpace(attachmentPath)) return string.Empty;
            return Path.Combine(attachmentPath, FolderName, SubFolderName, "PhotoFile");
        }
    }
}
