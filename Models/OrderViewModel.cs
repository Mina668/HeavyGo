using System;
using System.ComponentModel.DataAnnotations;

namespace HeavyGo_Project.Models
{
    public class OrderViewModel
    {
        [Required] public string PickupLocation { get; set; }
        [Required] public double PickupLat { get; set; }
        [Required] public double PickupLng { get; set; }

        [Required] public string Destination { get; set; }
        [Required] public double DestLat { get; set; }
        [Required] public double DestLng { get; set; }

        [Required] public decimal TotalPrice { get; set; } = 0;
    }
}
