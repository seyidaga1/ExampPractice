using ExampPractice.Services.Interfaces;

namespace ExampPractice.Services
{
    public class FileService : IFileService
    {
        private readonly IFileService _fileService;
        private readonly IProfessionService _professionService;
        private readonly IWebHostEnvironment _env;

        public FileService(IFileService fileService, IProfessionService professionService, IWebHostEnvironment env)
        {
            _fileService = fileService;
            _professionService = professionService;
            _env = env;
        }

        public string GeneratePath(string folder, string fileName)
        {
            var path = Path.Combine(_env.WebRootPath, folder, fileName);
            return path;
        }

        public string GenerateUniqueFilename(string fileName)
        {
            return Guid.NewGuid().ToString() + "_" + fileName;
        }

        public async Task UploadAsync(IFormFile file,string path,string fileName)
        {
            using FileStream stream = new FileStream(path, FileMode.Create);

            await file.CopyToAsync(stream);

        }
    }
}
