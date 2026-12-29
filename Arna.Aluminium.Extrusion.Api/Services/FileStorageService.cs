using Arna.Aluminium.Extrusion.Share.Models;

namespace Arna.Aluminium.Extrusion.Api.Services;

public interface IFileStorageService
{
    Task<Result<string>> SaveImageAsync(
        IFormFile? file,
        string subFolder = "general",
        long maxSizeBytes = 5 * 1024 * 1024,
        string[]? allowedExtensions = null);

    bool DeleteFile(string? relativePath);
}

public class FileStorageService : IFileStorageService
{
    private readonly IWebHostEnvironment _env;
    private readonly IConfiguration _configuration;
    private static readonly string[] DefaultAllowedExtensions = { ".jpg", ".jpeg", ".png", ".webp" };

    public FileStorageService(IWebHostEnvironment env, IConfiguration configuration)
    {
        _env = env;
        _configuration = configuration;
    }

    public async Task<Result<string>> SaveImageAsync(
        IFormFile? file,
        string subFolder = "general",
        long maxSizeBytes = 5 * 1024 * 1024,
        string[]? allowedExtensions = null)
    {
        if (file == null || file.Length == 0)
            return Result<string>.Failure("No file was uploaded.");

        var extensions = allowedExtensions ?? DefaultAllowedExtensions;
        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();

        if (!extensions.Contains(ext))
        {
            var allowedList = string.Join(", ", extensions.Select(e => e.TrimStart('.').ToUpper()));
            return Result<string>.Failure($"Only {allowedList} formats are supported.");
        }

        if (file.Length > maxSizeBytes)
        {
            var maxMb = maxSizeBytes / (1024 * 1024);
            return Result<string>.Failure($"Image file size cannot exceed {maxMb}MB.");
        }

        var webRoot = _env.WebRootPath ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
        var uploadRoot = Path.Combine(webRoot, "Upload");
        if (!Directory.Exists(uploadRoot))
            Directory.CreateDirectory(uploadRoot);

        var folder = Path.Combine(uploadRoot, subFolder);
        if (!Directory.Exists(folder))
            Directory.CreateDirectory(folder);

        var fileName = $"{Guid.NewGuid():N}{ext}";
        var fullPath = Path.Combine(folder, fileName);

        await using (var stream = new FileStream(fullPath, FileMode.Create))
        {
            await file.CopyToAsync(stream);
        }

        var configuredBaseUrl = _configuration["BaseUrl"];
        if (string.IsNullOrWhiteSpace(configuredBaseUrl))
        {
            throw new InvalidOperationException("BaseUrl is not configured in appsettings.json.");
        }

        var baseUrl = configuredBaseUrl.TrimEnd('/');
        var relativePath = $"Upload/{subFolder}/{fileName}".Replace("\\", "/");
        var fullUrl = $"{baseUrl}/{relativePath}";
        return Result<string>.Success(fullUrl, "Image uploaded successfully.");
    }

    public bool DeleteFile(string? relativePath)
    {
        if (string.IsNullOrWhiteSpace(relativePath)) return false;

        try
        {
            var webRoot = _env.WebRootPath ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
            var cleanPath = relativePath.TrimStart('/').Replace('/', Path.DirectorySeparatorChar);
            var fullPath = Path.Combine(webRoot, cleanPath);

            if (File.Exists(fullPath))
            {
                File.Delete(fullPath);
                return true;
            }
        }
        catch
        {
            // Ignore failure on cleanup
        }

        return false;
    }
}
