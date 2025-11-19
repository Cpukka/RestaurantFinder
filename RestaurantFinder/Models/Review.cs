using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RestaurantFinder.Models
{
    public class Review
    {
        public int Id { get; set; }

        [Required]
        public int RestaurantId { get; set; }

        // Add this for Identity integration
        public string? UserId { get; set; } // Nullable for anonymous reviews

        // Keep these for anonymous reviews
        [StringLength(100)]
        public string? UserName { get; set; }

        [StringLength(100)]
        public string? Email { get; set; }

        [Range(1, 5)]
        public int Rating { get; set; }

        [StringLength(1000)]
        public string Comment { get; set; } = string.Empty;

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        public bool IsVerified { get; set; } = true;

        // Navigation properties
        [ForeignKey("RestaurantId")]
        public Restaurant? Restaurant { get; set; }

        [ForeignKey("UserId")]
        public ApplicationUser? User { get; set; }
    }
}