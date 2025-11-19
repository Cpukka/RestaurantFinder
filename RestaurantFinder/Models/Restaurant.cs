using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
using RestaurantFinder.Services; // Add this using directive
using System.Threading.Tasks;   // Add this for Task support

namespace RestaurantFinder.Models
{
    public class Restaurant
    {
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required, StringLength(50)]
        public string Cuisine { get; set; } = string.Empty;

        [Required, StringLength(200)]
        public string Address { get; set; } = string.Empty;

        [Required, StringLength(50)]
        public string City { get; set; } = string.Empty;

        [Required, StringLength(20)]
        public string Phone { get; set; } = string.Empty;

        [Range(0, 5)]
        [Column(TypeName = "decimal(3,2)")]
        public decimal Rating { get; set; }

        [Range(1, 3)]
        [Column(TypeName = "decimal(2,0)")]
        public decimal PriceRange { get; set; }

        public bool IsOpen { get; set; }

        [StringLength(500)]
        public string ImageUrl { get; set; } = string.Empty;

        [StringLength(500)]
        public string Description { get; set; } = string.Empty;

        public TimeSpan OpeningTime { get; set; }
        public TimeSpan ClosingTime { get; set; }

        [Column(TypeName = "decimal(9,6)")]
        public decimal? Latitude { get; set; }

        [Column(TypeName = "decimal(9,6)")]
        public decimal? Longitude { get; set; }
        public string? OwnerId { get; set; } // string because Identity uses string IDs
        public virtual ApplicationUser? Owner { get; set; }

        // Fixed method to update coordinates
        public async Task UpdateCoordinates(IMapService mapService)
        {
            if (!Latitude.HasValue || !Longitude.HasValue)
            {
                var coordinates = await mapService.GetCoordinatesAsync(Address, City);
                Latitude = coordinates.Lat;
                Longitude = coordinates.Lng;
            }
        }

        // Navigation properties
        public ICollection<MenuItem> MenuItems { get; set; } = new List<MenuItem>();
        public ICollection<Review> Reviews { get; set; } = new List<Review>();
        public ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();
    }
}