using System.ComponentModel.DataAnnotations;

namespace RestaurantFinder.Models
{
    public class UserRegisterDto
    {
        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required, MinLength(6)]
        public string Password { get; set; } = string.Empty;

        [Required, StringLength(50)]
        public string FirstName { get; set; } = string.Empty;

        [Required, StringLength(50)]
        public string LastName { get; set; } = string.Empty;

        // ADD THESE MISSING PROPERTIES:
        [Required]
        public string UserName { get; set; } = string.Empty; // Add this line

        [Phone]
        public string? PhoneNumber { get; set; }

        public string? Address { get; set; } // Add this line
        public string? City { get; set; } // Add this line
        public string? PostalCode { get; set; } // Add this line

        public string Role { get; set; } = "Customer";
    }

    public class UserLoginDto
    {
        [Required]
        public string UserName { get; set; } = string.Empty;

        [Required]
        public string Password { get; set; } = string.Empty;
    }

    public class UserResponseDto
    {
        public string Id { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string? PhoneNumber { get; set; }
        public string? Address { get; set; }
        public string? City { get; set; }
        public string? PostalCode { get; set; }
        public string Role { get; set; } = string.Empty;
        public string Token { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
    }

    // Your existing UserSession class...
   
}