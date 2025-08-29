using TaxiAppAPI.DTO;
using TaxiAppAPI.Models;

namespace TaxiAppAPI.Services.Auth
{
    public interface IAuthService
    {
        Task<AppUser> RegisterAsync(RegisterDto dto, CancellationToken ct);
        Task<TokenResponse?> LoginAsync(LoginDto dto, CancellationToken ct);
        Task<TokenResponse?> RefreshAsync(string refreshToken, CancellationToken ct);
        Task<bool> RevokeAsync(string refreshToken, CancellationToken ct);
        Task<bool> ChangePasswordAsync(Guid userId, string currentPwd, string newPwd, CancellationToken ct);
    }
}
