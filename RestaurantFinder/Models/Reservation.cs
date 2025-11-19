using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RestaurantFinder.Models
{
    public class Reservation
    {
        public int Id { get; set; }

        [Required]
        public int RestaurantId { get; set; }

        // Add this for Identity integration
        public string? UserId { get; set; } // Nullable for guest reservations

        [Required, StringLength(100)]
        public string CustomerName { get; set; } = string.Empty;

        [Required, StringLength(100)]
        public string Email { get; set; } = string.Empty;

        [Required, StringLength(20)]
        public string Phone { get; set; } = string.Empty;

        [Required]
        public DateTime ReservationDate { get; set; }

        [Required]
        public TimeSpan ReservationTime { get; set; }

        [Range(1, 20)]
        public int PartySize { get; set; } = 2;

        [StringLength(500)]
        public string SpecialRequests { get; set; } = string.Empty;

        [StringLength(20)]
        public string Status { get; set; } = "Pending";

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        [StringLength(10)]
        public string ReservationCode { get; set; } = string.Empty;

        // Navigation properties
        [ForeignKey("RestaurantId")]
        public Restaurant? Restaurant { get; set; }

        [ForeignKey("UserId")]
        public ApplicationUser? User { get; set; }

    }
}