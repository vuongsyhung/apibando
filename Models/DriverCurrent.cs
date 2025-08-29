using System.ComponentModel.DataAnnotations;
using System.Drawing;

namespace TaxiAppAPI.Models
{
    // Bảng vị trí hiện tại (1 dòng / device)
    public class DriverCurrent
    {
        [Key, MaxLength(80)] public string DeviceKey { get; set; } = default!;
        public double Lat { get; set; }
        public double Lng { get; set; }
        public double? Accuracy { get; set; }
        public DateTime TsUtc { get; set; } = DateTime.UtcNow;
    }
}
