using System.ComponentModel.DataAnnotations;
using TaxiAppAPI.Models;

namespace TaxiAppAPI.DTO
{
    public class RideRequestCreateDto
    {
        // Khách hàng
        [Required, MaxLength(200)] public string CustomerName { get; set; } = default!;
        [Required, MaxLength(20)] public string CustomerPhone { get; set; } = default!;

        // Điểm đón / đến
        [Required, MaxLength(300)] public string PickupLocation { get; set; } = default!;
        [Required, MaxLength(300)] public string DropoffLocation { get; set; } = default!;

        // Loại xe (mô tả tự do) + số chỗ
        [Required, MaxLength(100)] public string VehicleType { get; set; } = default!;
        [Range(1, 60)] public int SeatCount { get; set; }

        // Người yêu cầu
        [Required, MaxLength(200)] public string RequesterName { get; set; } = default!;
        [Required, MaxLength(20)] public string RequesterPhone { get; set; } = default!;

        // Cước phí
        [Range(0, 99999999999999.99)]
        public decimal FareAmount { get; set; }

        // Thanh toán
        [Required, MaxLength(200)] public string PayerName { get; set; } = default!;
        [Required] public PaymentMethod PaymentMethod { get; set; }
        [Required, MaxLength(20)] public string PayerPhone { get; set; } = default!;
    }
}
