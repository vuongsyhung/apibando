using System.ComponentModel.DataAnnotations;

namespace TaxiAppAPI.DTO
{
    public class DriverRegisterForm
    {
        [Required] public string FullName { get; set; } = default!;
        [Required] public string NationalId { get; set; } = default!;
        [Required] public string Phone { get; set; } = default!;
        [Required] public string VehicleType { get; set; } = default!;
        [Required] public int YearOfManufacture { get; set; }
        public string? InspectionExpiry { get; set; } // "yyyy-MM-dd"
        public string? Color { get; set; }
        [Required] public string LicensePlate { get; set; } = default!;
        public IFormFile? Photo { get; set; }         // field file
    }
}
