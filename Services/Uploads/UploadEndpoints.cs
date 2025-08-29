using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Options;

namespace TaxiAppAPI.Services.Uploads
{
    public static class UploadEndpoints
    {
        /// Bật static files và đảm bảo thư mục tồn tại
        public static IApplicationBuilder UseUploadsStaticFiles(this IApplicationBuilder app)
        {
            var env = app.ApplicationServices.GetRequiredService<IWebHostEnvironment>();
            var opt = app.ApplicationServices.GetRequiredService<IOptions<UploadOptions>>().Value;

            var webRootPath = Path.Combine(env.ContentRootPath, opt.WebRoot);
            var uploadRoot = Path.Combine(webRootPath, opt.SubFolder);
            Directory.CreateDirectory(uploadRoot);

            app.UseStaticFiles(new StaticFileOptions
            {
                FileProvider = new PhysicalFileProvider(webRootPath),
                RequestPath = "" // truy cập /uploads/...
            });

            return app;
        }

        /// Map endpoint /upload (multipart/form-data, field "file")
        public static IEndpointRouteBuilder MapUploadEndpoints(this IEndpointRouteBuilder endpoints)
        {
            endpoints.MapPost("/upload", async (HttpRequest req, IUploadService svc) =>
            {
                if (!req.HasFormContentType)
                    return Results.BadRequest("multipart/form-data required");

                var form = await req.ReadFormAsync();
                var file = form.Files["file"];
                if (file is null)
                    return Results.BadRequest("Missing file");

                try
                {
                    var url = await svc.SaveAsync(file, req.HttpContext.RequestAborted);
                    return Results.Ok(new { url });
                }
                catch (Exception ex)
                {
                    return Results.BadRequest(new { error = ex.Message });
                }
            });

            return endpoints;
        }
    }
}
