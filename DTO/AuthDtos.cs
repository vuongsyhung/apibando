namespace TaxiAppAPI.DTO
{
    public record RegisterDto(string FullName, string Email, string Phone, string Password);
    public record LoginDto(string EmailOrPhone, string Password);
    public record TokenResponse(string AccessToken, int ExpiresIn, string RefreshToken, DateTime RefreshExpiresAt);
    public record RefreshDto(string RefreshToken);
    public record ChangePasswordDto(string CurrentPassword, string NewPassword);
}
