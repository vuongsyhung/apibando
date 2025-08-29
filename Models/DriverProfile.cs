using System.ComponentModel.DataAnnotations;

namespace TaxiAppAPI.Models
{
    public class DriverProfile
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        // Tài khoản liên kết (mỗi tài khoản 1 hồ sơ)
        public Guid? UserId { get; set; }
        public AppUser? User { get; set; }   // Navigation property

        [Required, MaxLength(120)]
        public string FullName { get; set; } = default!;

        // CCCD (VN thường 12 số)
        [Required, MaxLength(20)]
        public string NationalId { get; set; } = default!;

        // Số điện thoại - BẮT BUỘC, trùng với số trong AppUser
        [Required, MaxLength(20)]
        public string Phone { get; set; } = default!;

        [Required, MaxLength(60)]
        public string VehicleType { get; set; } = default!;   // Sedan/SUV/4 chỗ/7 chỗ…

        [Range(1990, 2100)]
        public int YearOfManufacture { get; set; }

        // Hạn đăng kiểm (yyyy-MM-dd). Dùng string để nhận form dễ, sẽ parse sang DateOnly.
        public DateOnly? InspectionExpiry { get; set; }

        [MaxLength(30)]
        public string? Color { get; set; }

        [Required, MaxLength(20)]
        public string LicensePlate { get; set; } = default!;  // 30G-123.45 …

        // Ảnh xe (URL tương đối /uploads/…)
        [MaxLength(300)]
        public string? VehiclePhotoUrl { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
