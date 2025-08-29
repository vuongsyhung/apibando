using System.Security.Claims;
using TaxiAppAPI.DTO;
using TaxiAppAPI.Services.Auth;

namespace TaxiAppAPI.Endpoints
{
    public static class AuthEndpoints
    {
        public static IEndpointRouteBuilder MapAuthEndpoints(this IEndpointRouteBuilder app)
        {
            var grp = app.MapGroup("/auth");

            grp.MapPost("/register", async (RegisterDto dto, IAuthService svc, CancellationToken ct) =>
            {
                try
                {
                    var u = await svc.RegisterAsync(dto, ct);
                    return Results.Created($"/users/{u.Id}", new { u.Id, u.FullName, u.Email, u.Phone });
                }
                catch (Exception ex)
                {
                    return Results.BadRequest(new { error = ex.Message });
                }
            });

            grp.MapPost("/login", async (LoginDto dto, IAuthService svc, CancellationToken ct) =>
            {
                var res = await svc.LoginAsync(dto, ct);
                return res is null ? Results.Unauthorized() : Results.Ok(res);
            });

            grp.MapPost("/refresh", async (RefreshDto dto, IAuthService svc, CancellationToken ct) =>
            {
                var res = await svc.RefreshAsync(dto.RefreshToken, ct);
                return res is null ? Results.Unauthorized() : Results.Ok(res);
            });

            grp.MapPost("/revoke", async (RefreshDto dto, IAuthService svc, CancellationToken ct) =>
            {
                var ok = await svc.RevokeAsync(dto.RefreshToken, ct);
                return ok ? Results.Ok(new { revoked = true }) : Results.NotFound(new { revoked = false });
            });

            // /auth/me
            grp.MapGet("/me", (HttpContext ctx) =>
            {
                if (!ctx.User.Identity?.IsAuthenticated ?? true) return Results.Unauthorized();
                return Results.Ok(new
                {
                    sub = ctx.User.FindFirstValue(ClaimTypes.NameIdentifier) ?? ctx.User.FindFirst("sub")?.Value,
                    email = ctx.User.FindFirstValue(ClaimTypes.Email) ?? ctx.User.FindFirst("email")?.Value,
                    name = ctx.User.FindFirst("name")?.Value
                });
            }).RequireAuthorization();

            grp.MapPost("/change-password", async (ChangePasswordDto dto, HttpContext ctx, IAuthService svc, CancellationToken ct) =>
            {
                if (!ctx.User.Identity?.IsAuthenticated ?? true) return Results.Unauthorized();
                var userIdStr = ctx.User.FindFirst("sub")?.Value
                                ?? ctx.User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (string.IsNullOrEmpty(userIdStr)) return Results.Unauthorized();

                var userId = Guid.Parse(userIdStr);
                var ok = await svc.ChangePasswordAsync(userId, dto.CurrentPassword, dto.NewPassword, ct);
                return ok ? Results.Ok(new { changed = true }) : Results.BadRequest(new { error = "Sai mật khẩu hiện tại" });
            }).RequireAuthorization();

            return app;
        }
    }

}
