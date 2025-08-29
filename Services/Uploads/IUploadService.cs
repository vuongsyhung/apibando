namespace TaxiAppAPI.Services.Uploads
{
    public interface IUploadService
    {
        /// Lưu file và trả về URL tương đối (vd: /uploads/ab/cd/uuid.jpg)
        Task<string> SaveAsync(IFormFile file, CancellationToken ct = default);
    }
}
