using Microsoft.AspNetCore.Identity;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace HeavyGo_Project.Models
{
    public class AspNetUser : IdentityUser
    {
        public double? Latitude { get; set; }
        public double? Longitude { get; set; }
        public string VehicleType { get; set; }
        public bool? IsAvailable { get; set; }
        public string NationalId { get; set; }
        public string LicenseId { get; set; }

        [NotMapped]
        public IFormFile ProfileImage { get; set; }

        public string ProfilePictureUrl { get; set; }
        public string FullName { get; set; }
        public string Address { get; set; }
        public string VehicleNumberPlate { get; set; }

        public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
        public virtual ICollection<Review> Reviews { get; set; } = new List<Review>();
        public virtual ICollection<DriverOrderRequest> DriverOrderRequests { get; set; } = new List<DriverOrderRequest>();
    }
}
