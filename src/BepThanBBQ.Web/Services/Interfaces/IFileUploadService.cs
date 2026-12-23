namespace BepThanBBQ.Web.Services.Interfaces;

/// <summary>
/// Quản lý tải lên và xóa tệp hình ảnh an toàn trong wwwroot/uploads.
/// </summary>
public interface IFileUploadService
{
    Task<string> UploadImageAsync(IFormFile file, string subFolder);
    void DeleteImage(string? relativeUrl);
}
