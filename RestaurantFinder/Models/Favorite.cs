using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RestaurantFinder.Models
{
    public class Favorite
    {
        public int Id { get; set; }

        [Required]
        public int RestaurantId { get; set; }

        // For Identity integration
        public string? UserId { get; set; } // For logged-in users

        // For guest users
        [StringLength(100)]
        public string? UserSessionId { get; set; }

        public DateTime AddedDate { get; set; } = DateTime.Now;

        // Navigation properties
        [ForeignKey("RestaurantId")]
        public Restaurant? Restaurant { get; set; }

        [ForeignKey("UserId")]
        public ApplicationUser? User { get; set; }
    }
}