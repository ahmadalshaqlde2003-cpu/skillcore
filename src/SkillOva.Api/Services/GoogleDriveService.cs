using Google.Apis.Auth.OAuth2;
using Google.Apis.Drive.v3;
using Google.Apis.Services;

namespace SkillOva.Api.Services
{
    public class GoogleDriveService
    {
        private readonly DriveService _service;
        private readonly string _rootFolderId = "1RxUrX0jYzajeyclOFE4eWqMLa8amk2qM"; // SkillOva Root Folder

        public GoogleDriveService(IConfiguration config)
        {
            string credPath = Path.Combine(Directory.GetCurrentDirectory(), "Configs", "credentials.json");
            var credential = GoogleCredential.FromFile(credPath)
                .CreateScoped(DriveService.ScopeConstants.Drive);

            _service = new DriveService(new BaseClientService.Initializer()
            {
                HttpClientInitializer = credential,
                ApplicationName = "SkillOva"
            });
        }

        // ✅ إنشاء فولدر
        public async Task<string> CreateFolderAsync(string name, string parentId)
        {
            var fileMetadata = new Google.Apis.Drive.v3.Data.File()
            {
                Name = name,
                MimeType = "application/vnd.google-apps.folder",
                Parents = new List<string> { parentId }
            };

            var request = _service.Files.Create(fileMetadata);
            request.Fields = "id";
            var folder = await request.ExecuteAsync();

            return folder.Id;
        }

        // ✅ إنشاء فولدرات الكورس
        public async Task<(string courseFolder, string videosFolder, string filesFolder)> CreateCourseFolderStructureAsync(List<string> categoryPath, string courseTitle)
        {
            string parentId = _rootFolderId;

            foreach (var cat in categoryPath)
            {
                parentId = await EnsureFolderPathAsync(cat, parentId);
            }

            string courseFolder = await CreateFolderAsync(courseTitle, parentId);
            string videosFolder = await CreateFolderAsync("Videos", courseFolder);
            string filesFolder = await CreateFolderAsync("Files", courseFolder);

            return (courseFolder, videosFolder, filesFolder);
        }

        // ✅ التأكد من وجود فولدر
        public async Task<string> EnsureFolderPathAsync(string folderName, string parentId)
        {
            var request = _service.Files.List();
            request.Q = $"mimeType='application/vnd.google-apps.folder' and trashed=false and name='{folderName}' and '{parentId}' in parents";
            request.Fields = "files(id, name)";
            var result = await request.ExecuteAsync();

            var folder = result.Files.FirstOrDefault();
            if (folder != null) return folder.Id;

            return await CreateFolderAsync(folderName, parentId);
        }

        // ✅ رفع ملف داخل فولدر معين
        public async Task<(string Id, string ViewLink)> UploadFileAsync(Stream fileStream, string fileName, string mimeType, string parentFolderId)
        {
            var fileMetadata = new Google.Apis.Drive.v3.Data.File()
            {
                Name = fileName,
                Parents = new List<string> { parentFolderId }
            };

            var request = _service.Files.Create(fileMetadata, fileStream, mimeType);
            request.Fields = "id";
            await request.UploadAsync();

            var file = request.ResponseBody;
            string viewLink = GetPrivateViewLink(file.Id);

            return (file.Id, viewLink);
        }

        // ✅ حذف ملف أو فولدر
        public async Task DeleteFileOrFolderAsync(string fileId)
        {
            await _service.Files.Delete(fileId).ExecuteAsync();
        }

        // ✅ رابط مشاهدة
        public string GetPrivateViewLink(string fileId)
        {
            return $"https://drive.google.com/uc?id={fileId}&export=download";
        }
    }
}
