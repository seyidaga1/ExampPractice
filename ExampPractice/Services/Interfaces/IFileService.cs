namespace ExampPractice.Services.Interfaces
{
    public interface IFileService
    {
        string GenerateUniqueFilename(string fileName);
        string GeneratePath(string folder,string fileName);

        Task UploadAsync(IFormFile file, string path, string fileName);

    }
}
