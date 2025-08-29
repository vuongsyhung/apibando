using Microsoft.Extensions.Options;

namespace TaxiAppAPI.Services.Uploads
{
    public class UploadService : IUploadService
    {
        private readonly UploadOptions _opt;
        private readonly IWebHostEnvironment _env;

        public UploadService(IOptions<UploadOptions> opt, IWebHostEnvironment env)
        {
            _opt = opt.Value;
            _env = env;
        }

        public async Task<string> SaveAsync(IFormFile file, CancellationToken ct = default)
        {
            if (file == null || file.Length == 0)
                throw new InvalidOperationException("Missing file");

            if (file.Length > _opt.MaxBytes)
                throw new InvalidOperationException($"File too large (>{_opt.MaxBytes} bytes)");

            if (!_opt.AllowedContentTypes.Contains(file.ContentType))
                throw new InvalidOperationException("Unsupported content type");

            // Xác định đuôi file
            string GetExt()
            {
                var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
                if (!string.IsNullOrWhiteSpace(ext))
                    return ext;

                return file.ContentType switch
                {
                    "image/jpeg" => ".jpg",
                    "image/png" => ".png",
                    "image/webp" => ".webp",
                    _ => ".bin"
                };
            }

            var id = Guid.NewGuid().ToString("N");
            var ext = GetExt();
            var a = id[..2];
            var b = id.Substring(2, 2);

            // Đường dẫn vật lý
            var webRootPath = Path.Combine(_env.ContentRootPath, _opt.WebRoot);
            var uploadRoot = Path.Combine(webRootPath, _opt.SubFolder, a, b);
            Directory.CreateDirectory(uploadRoot);

            var fileName = $"{id}{ext}";
            var physical = Path.Combine(uploadRoot, fileName);

            // Lưu file
            await using (var fs = File.Create(physical))
            {
                await file.CopyToAsync(fs, ct);
            }

            // Trả URL tương đối
            var url = $"/{_opt.SubFolder}/{a}/{b}/{fileName}".Replace("//", "/");
            return url;
        }
    }
}
