using TaxiAppAPI.Models;

namespace TaxiAppAPI.DTO
{
    public class RideRequestReadDto
    {
        public Guid Id { get; set; }

        // Khách hàng
        public string CustomerName { get; set; } = default!;
        public string CustomerPhone { get; set; } = default!;

        // Điểm đón / đến
        public string PickupLocation { get; set; } = default!;
        public string DropoffLocation { get; set; } = default!;

        // Loại xe + số chỗ
        public string VehicleType { get; set; } = default!;
        public int SeatCount { get; set; }

        // Người yêu cầu
        public string RequesterName { get; set; } = default!;
        public string RequesterPhone { get; set; } = default!;

        // Cước phí & thanh toán
        public decimal FareAmount { get; set; }
        public string PayerName { get; set; } = default!;
        public PaymentMethod PaymentMethod { get; set; }
        public string PayerPhone { get; set; } = default!;

        // Metadata
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
