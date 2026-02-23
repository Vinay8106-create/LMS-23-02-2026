using Galaxy.Dto;

namespace LMS.Dto

{

    public class PhotoFileDto

    {

        public long Id { get; set; }

        public string FileType { get; set; } = null!;

        public decimal FileSize { get; set; }

        public string? RelativePath { get; set; }

        public string? FileName { get; set; }

        public string? base64FileContent { get; set; }

        public byte[] byteFileContent { get; set; }

        public string SubFolderName { get; set; } = string.Empty;

        public string FolderName { get; set; } = string.Empty;

        public string getActualFileType { get; set; } = string.Empty;

        public int Version { get; set; }

        public AppMessage Msg { get; set; } = new AppMessage();

    }

}

