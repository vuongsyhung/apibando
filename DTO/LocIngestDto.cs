namespace TaxiAppAPI.DTO
{
    public class LocIngestDto
    {
        public string DeviceKey { get; set; } = default!;         // ví dụ "driver-001"
        public double Lat { get; set; }                            // -90..90
        public double Lng { get; set; }                            // -180..180
        public double? Accuracy { get; set; }                      // mét
        public DateTime Ts { get; set; }                           // UTC ISO8601 từ app
    }
}
