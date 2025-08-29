using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TaxiAppAPI.DTO;
using TaxiAppAPI.Services.Auth;

namespace TaxiAppAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _auth;

        public AuthController(IAuthService auth)
        {
            _auth = auth;
        }

        /// <summary>Đăng ký tài khoản (JSON)</summary>
        [HttpPost("register")]
        [AllowAnonymous]
        public async Task<IActionResult> Register([FromBody] RegisterDto dto, CancellationToken ct)
        {
            try
            {
                var u = await _auth.RegisterAsync(dto, ct);
                return Created($"/api/users/{u.Id}", new { u.Id, u.FullName, u.Email, u.Phone });
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        /// <summary>Đăng nhập (JSON) → trả accessToken + refreshToken</summary>
        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<IActionResult> Login([FromBody] LoginDto dto, CancellationToken ct)
        {
            var res = await _auth.LoginAsync(dto, ct);
            return res is null ? Unauthorized() : Ok(res);
        }

        /// <summary>Lấy cặp token mới từ refreshToken</summary>
        [HttpPost("refresh")]
        [AllowAnonymous]
        public async Task<IActionResult> Refresh([FromBody] RefreshDto dto, CancellationToken ct)
        {
            var res = await _auth.RefreshAsync(dto.RefreshToken, ct);
            return res is null ? Unauthorized() : Ok(res);
        }

        /// <summary>Thu hồi refreshToken hiện tại (đăng xuất thiết bị)</summary>
        [HttpPost("revoke")]
        [Authorize]
        public async Task<IActionResult> Revoke([FromBody] RefreshDto dto, CancellationToken ct)
        {
            var ok = await _auth.RevokeAsync(dto.RefreshToken, ct);
            return ok ? Ok(new { revoked = true }) : NotFound(new { revoked = false });
        }

        /// <summary>Thông tin cơ bản từ access token</summary>
        [HttpGet("me")]
        [Authorize]
        public IActionResult Me()
        {
            var sub = User.FindFirst("sub")?.Value ?? User.FindFirstValue(ClaimTypes.NameIdentifier);
            var email = User.FindFirst("email")?.Value ?? User.FindFirstValue(ClaimTypes.Email);
            var name = User.FindFirst("name")?.Value;

            return Ok(new { sub, email, name });
        }

        /// <summary>Đổi mật khẩu (yêu cầu đăng nhập)</summary>
        [HttpPost("change-password")]
        [Authorize]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordDto dto, CancellationToken ct)
        {
            var sub = User.FindFirst("sub")?.Value ?? User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(sub)) return Unauthorized();

            var userId = Guid.Parse(sub);
            var ok = await _auth.ChangePasswordAsync(userId, dto.CurrentPassword, dto.NewPassword, ct);
            return ok ? Ok(new { changed = true }) : BadRequest(new { error = "Sai mật khẩu hiện tại" });
        }
    }
}
