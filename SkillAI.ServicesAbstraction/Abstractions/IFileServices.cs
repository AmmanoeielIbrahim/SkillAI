using Microsoft.AspNetCore.Http;

namespace SkillAI.ServicesAbstraction.Abstractions
{
    public interface IFileServices
    {
        Task<string> UploadImageAsync(IFormFile file, string folderName, long maxSizeBytes = 5 * 1024 * 1024);

        void DeleteFile(string? relativePath);
    }
}