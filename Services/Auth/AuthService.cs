using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using TaxiAppAPI.DTO;
using TaxiAppAPI.Models;

namespace TaxiAppAPI.Services.Auth
{
    public class AuthService : IAuthService
    {
        private readonly AppDb _db;
        private readonly JwtOptions _opt;

        public AuthService(AppDb db, IOptions<JwtOptions> opt)
        {
            _db = db; _opt = opt.Value;
        }

        public async Task<AppUser> RegisterAsync(RegisterDto dto, CancellationToken ct)
        {
            var email = dto.Email.Trim().ToLowerInvariant();
            var phone = dto.Phone.Trim();

            if (await _db.Users.AnyAsync(u => u.Email == email || u.Phone == phone, ct))
                throw new InvalidOperationException("Email hoặc số điện thoại đã tồn tại");

            var user = new AppUser
            {
                FullName = dto.FullName.Trim(),
                Email = email,
                Phone = phone,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password)
            };
            _db.Users.Add(user);
            await _db.SaveChangesAsync(ct);
            return user;
        }

        public async Task<TokenResponse?> LoginAsync(LoginDto dto, CancellationToken ct)
        {
            var key = dto.EmailOrPhone.Trim().ToLowerInvariant();
            var user = await _db.Users
                .FirstOrDefaultAsync(u => u.Email == key || u.Phone == dto.EmailOrPhone.Trim(), ct);
            if (user is null) return null;
            if (!BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash)) return null;

            return await IssueTokensAsync(user, ct);
        }

        public async Task<TokenResponse?> RefreshAsync(string refreshToken, CancellationToken ct)
        {
            var token = await _db.RefreshTokens.Include(x => x.User)
                .FirstOrDefaultAsync(x => x.Token == refreshToken, ct);
            if (token is null || !token.IsActive) return null;

            // rotate: revoke old, issue new pair
            token.RevokedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync(ct);

            return await IssueTokensAsync(token.User, ct);
        }

        public async Task<bool> RevokeAsync(string refreshToken, CancellationToken ct)
        {
            var token = await _db.RefreshTokens.FirstOrDefaultAsync(x => x.Token == refreshToken, ct);
            if (token is null || !token.IsActive) return false;
            token.RevokedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync(ct);
            return true;
        }

        public async Task<bool> ChangePasswordAsync(Guid userId, string currentPwd, string newPwd, CancellationToken ct)
        {
            var user = await _db.Users.FindAsync(new object?[] { userId }, ct);
            if (user is null) return false;
            if (!BCrypt.Net.BCrypt.Verify(currentPwd, user.PasswordHash)) return false;

            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(newPwd);
            await _db.SaveChangesAsync(ct);
            return true;
        }

        // ---- helpers ----
        private async Task<TokenResponse> IssueTokensAsync(AppUser user, CancellationToken ct)
        {
            // access token
            var claims = new[]
            {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.Email, user.Email),
            new Claim("name", user.FullName)
        };
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_opt.Secret));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var expires = DateTime.UtcNow.AddMinutes(_opt.AccessTokenMinutes);
            var jwt = new JwtSecurityToken(_opt.Issuer, _opt.Audience, claims,
                expires: expires, signingCredentials: creds);
            var access = new JwtSecurityTokenHandler().WriteToken(jwt);

            // refresh token (ngẫu nhiên)
            var refresh = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64))
                .Replace("+", "-").Replace("/", "_"); // URL-safe
            var refreshEntity = new RefreshToken
            {
                UserId = user.Id,
                Token = refresh,
                ExpiresAt = DateTime.UtcNow.AddDays(_opt.RefreshTokenDays)
            };
            _db.RefreshTokens.Add(refreshEntity);
            await _db.SaveChangesAsync(ct);

            return new TokenResponse(access,
                (int)TimeSpan.FromMinutes(_opt.AccessTokenMinutes).TotalSeconds,
                refresh, refreshEntity.ExpiresAt);
        }
    }
}