using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace HeavyGo_Project.ViewModels
{
    public class RegisterDetailsViewModel
    {
        public string UserId { get; set; }
        public string Role { get; set; }

        // CLIENT
        public string FullName { get; set; }
        public string PhoneNumber { get; set; }
        public IFormFile ProfileImage { get; set; }

        // DRIVER
        public string VehicleType { get; set; }
        public string VehicleNumberPlate { get; set; }
        public string LicenseId { get; set; }
    }
}
