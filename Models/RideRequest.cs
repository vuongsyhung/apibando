using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TaxiAppAPI.Models
{
    public class RideRequest
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();

        // Khách hàng
        [Required, MaxLength(200)]
        public string CustomerName { get; set; } = default!;

        [Required, MaxLength(20)]
        public string CustomerPhone { get; set; } = default!;

        // Điểm đón / đến
        [Required, MaxLength(300)]
        public string PickupLocation { get; set; } = default!;

        [Required, MaxLength(300)]
        public string DropoffLocation { get; set; } = default!;

        // Loại xe: mô tả tự do (VD: "Sedan 4 chỗ", "Xe 7 chỗ Fortuner")
        [Required, MaxLength(100)]
        public string VehicleType { get; set; } = default!;

        // Số chỗ ngồi
        [Range(1, 60)]
        public int SeatCount { get; set; }

        // Người yêu cầu
        [Required, MaxLength(200)]
        public string RequesterName { get; set; } = default!;

        [Required, MaxLength(20)]
        public string RequesterPhone { get; set; } = default!;

        // Cước phí
        [Column(TypeName = "numeric(18,2)")]
        [Range(0, 99999999999999.99)]
        public decimal FareAmount { get; set; }

        // Thanh toán
        [Required, MaxLength(200)]
        public string PayerName { get; set; } = default!;

        [Required]
        public PaymentMethod PaymentMethod { get; set; }

        [Required, MaxLength(20)]
        public string PayerPhone { get; set; } = default!;

        // Metadata
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
    }

    public enum PaymentMethod
    {
        Cash = 0,
        BankTransfer = 1,
        EWallet = 2,   // Momo, ZaloPay…
        Card = 3
    }
}
