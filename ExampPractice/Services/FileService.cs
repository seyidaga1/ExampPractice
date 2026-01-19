using ExampPractice.Services.Interfaces;

namespace ExampPractice.Services
{
    public class FileService : IFileService
    {
       
      
        private readonly IWebHostEnvironment _env;

        public FileService( IWebHostEnvironment env)
        {
         
    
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

        public async Task UploadAsync(IFormFile file,string path)
        {
            using FileStream stream = new FileStream(path, FileMode.Create);

            await file.CopyToAsync(stream);

        }
    }
}
