using System.ComponentModel.DataAnnotations;
using System.Drawing;

namespace TaxiAppAPI.Models
{
    public class DriverPosition
    {
        [Key] public long Id { get; set; }
        [Required, MaxLength(80)] public string DeviceKey { get; set; } = default!;
        // Lưu nguyên giá trị; nếu dùng PostGIS có thể lưu geometry(Point)
        public double Lat { get; set; }
        public double Lng { get; set; }
        public double? Accuracy { get; set; }
        public DateTime TsUtc { get; set; } = DateTime.UtcNow;
    }

}
