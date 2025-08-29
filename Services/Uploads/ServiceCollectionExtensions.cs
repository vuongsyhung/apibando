using Microsoft.AspNetCore.Http.Features;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace TaxiAppAPI.Services.Uploads
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddUploads(this IServiceCollection services, IConfiguration cfg)
        {
            services.Configure<UploadOptions>(cfg.GetSection("Uploads"));

            // tăng giới hạn multipart (nếu chưa cấu hình hosting)
            services.Configure<FormOptions>(o =>
            {
                o.MultipartBodyLengthLimit = 20 * 1024 * 1024; // 20MB mặc định
            });

            services.AddSingleton<IUploadService, UploadService>();
            return services;
        }
    }
}
