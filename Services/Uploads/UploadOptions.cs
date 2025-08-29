namespace TaxiAppAPI.Services.Uploads
{
    public class UploadOptions
    {
        /// Thư mục webroot (mặc định "wwwroot" bên cạnh Program.cs)
        public string WebRoot { get; set; } = "wwwroot";

        /// Thư mục con chứa file tĩnh (URL sẽ là /uploads/...)
        public string SubFolder { get; set; } = "uploads";

        /// Giới hạn dung lượng (bytes), mặc định 20MB
        public long MaxBytes { get; set; } = 20 * 1024 * 1024;

        /// MIME cho phép
        public string[] AllowedContentTypes { get; set; } =
            new[] { "image/jpeg", "image/png", "image/webp" };
    }
}
