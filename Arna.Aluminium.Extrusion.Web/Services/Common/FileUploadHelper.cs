using Arna.Aluminium.Extrusion.Share.Models;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Web.Services.Common;

public interface IFileUploadHelper
{
    string GetBaseUrl();

    Task<Result<string>> UploadFileAsync(
        IBrowserFile? file,
        string subFolder = "general",
        string[]? allowedExtensions = null,
        long maxSizeBytes = 2 * 1024 * 1024);

    bool DeleteFile(string? storedUrlOrPath);
}

public class FileUploadHelper : IFileUploadHelper
{
    private readonly IWebHostEnvironment _env;
    private readonly IConfiguration _configuration;
    private static readonly string[] DefaultAllowedExtensions = { ".jpg", ".jpeg", ".png", ".webp" };

    public FileUploadHelper(IWebHostEnvironment env, IConfiguration configuration)
    {
        _env = env;
        _configuration = configuration;
    }

    public string GetBaseUrl()
    {
        var configured = _configuration["BaseUrl"];
        if (string.IsNullOrWhiteSpace(configured))
        {
            throw new InvalidOperationException("BaseUrl is not configured in appsettings.json.");
        }

        return configured.TrimEnd('/');
    }

    public async Task<Result<string>> UploadFileAsync(
        IBrowserFile? file,
        string subFolder = "general",
        string[]? allowedExtensions = null,
        long maxSizeBytes = 2 * 1024 * 1024)
    {
        if (file == null || file.Size == 0)
            return Result<string>.Failure("No file was selected.");

        const long maxImageSizeBytes = 2 * 1024 * 1024; // 2 MB strict limit
        var effectiveMaxBytes = Math.Min(maxSizeBytes, maxImageSizeBytes);

        var extensions = allowedExtensions ?? DefaultAllowedExtensions;
        var ext = Path.GetExtension(file.Name).ToLowerInvariant();

        if (!extensions.Contains(ext))
        {
            var allowedList = string.Join(", ", extensions.Select(e => e.TrimStart('.').ToUpper()));
            return Result<string>.Failure($"Only {allowedList} formats are supported.");
        }

        if (file.Size > effectiveMaxBytes)
        {
            var maxMb = Math.Max(1, effectiveMaxBytes / (1024 * 1024));
            return Result<string>.Failure($"Image size cannot exceed {maxMb}MB.");
        }

        try
        {
            var webRoot = _env.WebRootPath ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
            var uploadRoot = Path.Combine(webRoot, "upload");
            if (!Directory.Exists(uploadRoot))
                Directory.CreateDirectory(uploadRoot);

            var folder = Path.Combine(uploadRoot, subFolder);
            if (!Directory.Exists(folder))
                Directory.CreateDirectory(folder);

            var fileName = $"{Guid.NewGuid():N}{ext}";
            var fullPath = Path.Combine(folder, fileName);

            await using (var fs = new FileStream(fullPath, FileMode.Create))
            {
                await file.OpenReadStream(maxAllowedSize: effectiveMaxBytes).CopyToAsync(fs);
            }

            // Store port-independent relative URL so images render on IIS Express, Kestrel, and production
            var relativeUrl = $"/upload/{subFolder}/{fileName}".Replace("\\", "/");

            return Result<string>.Success(relativeUrl, "File uploaded successfully.");
        }
        catch (Exception ex)
        {
            return Result<string>.Failure($"Failed to save file: {ex.Message}");
        }
    }

    public bool DeleteFile(string? storedUrlOrPath)
    {
        if (string.IsNullOrWhiteSpace(storedUrlOrPath)) return false;

        try
        {
            var baseUrl = GetBaseUrl();
            var cleaned = storedUrlOrPath;

            if (cleaned.StartsWith(baseUrl, StringComparison.OrdinalIgnoreCase))
            {
                cleaned = cleaned.Substring(baseUrl.Length).TrimStart('/');
            }
            else if (cleaned.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ||
                     cleaned.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
            {
                if (Uri.TryCreate(cleaned, UriKind.Absolute, out var uri))
                {
                    cleaned = uri.AbsolutePath.TrimStart('/');
                }
            }
            else
            {
                cleaned = cleaned.TrimStart('/');
            }

            var webRoot = _env.WebRootPath ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
            var uploadRoot = Path.GetFullPath(Path.Combine(webRoot, "upload"))
                .TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar) + Path.DirectorySeparatorChar;
            var fullPath = Path.GetFullPath(Path.Combine(webRoot, cleaned.TrimStart('/', '\\').Replace('/', Path.DirectorySeparatorChar)));

            // Prevent path traversal outside the upload directory
            if (!fullPath.StartsWith(uploadRoot, StringComparison.OrdinalIgnoreCase))
                return false;

            if (File.Exists(fullPath))
            {
                File.Delete(fullPath);
                return true;
            }
        }
        catch
        {
            // Ignore cleanup errors
        }

        return false;
    }
}
