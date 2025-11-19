using Microsoft.EntityFrameworkCore;
using RestaurantFinder.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

namespace RestaurantFinder.Data
{
    public class RestaurantDbContext : IdentityDbContext<ApplicationUser> // Changed to IdentityDbContext
    {
        public RestaurantDbContext(DbContextOptions<RestaurantDbContext> options) : base(options)
        {
        }

        public DbSet<Restaurant> Restaurants { get; set; }
        public DbSet<Reservation> Reservations { get; set; }
        public DbSet<Review> Reviews { get; set; }
        public DbSet<MenuItem> MenuItems { get; set; }
        public DbSet<Favorite> Favorites { get; set; }

        // Remove DbSet<User> since we're using ApplicationUser from Identity

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder); // This is important for Identity

            // REMOVE ALL User entity configuration since we're using Identity
            // Delete these lines:
            /*
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();

            modelBuilder.Entity<User>()
                .HasMany(u => u.OwnedRestaurants)
                .WithOne()
                .HasForeignKey(r => r.OwnerId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<User>()
                .HasMany(u => u.Reviews)
                .WithOne()
                .HasForeignKey(r => r.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<User>()
                .HasMany(u => u.Reservations)
                .WithOne()
                .HasForeignKey(res => res.UserId)
                .OnDelete(DeleteBehavior.Cascade);
            */

            // Configure Restaurant with decimal precision
            modelBuilder.Entity<Restaurant>(entity =>
            {
                entity.HasKey(r => r.Id);
                entity.Property(r => r.Name).IsRequired().HasMaxLength(100);
                entity.Property(r => r.Cuisine).IsRequired().HasMaxLength(50);
                entity.Property(r => r.Address).IsRequired().HasMaxLength(200);
                entity.Property(r => r.City).IsRequired().HasMaxLength(50);
                entity.Property(r => r.Phone).IsRequired().HasMaxLength(20);
                entity.Property(r => r.Rating).HasPrecision(3, 2); // e.g., 4.50
                entity.Property(r => r.PriceRange).HasPrecision(2, 0); // 1, 2, or 3
                entity.Property(r => r.ImageUrl).HasMaxLength(500);
                entity.Property(r => r.Description).HasMaxLength(500);
                entity.Property(r => r.Latitude).HasPrecision(9, 6); // e.g., 40.712800
                entity.Property(r => r.Longitude).HasPrecision(9, 6); // e.g., -74.006000

                // Configure relationship with ApplicationUser (Owner)
                entity.HasOne(r => r.Owner)
                      .WithMany(u => u.OwnedRestaurants)
                      .HasForeignKey(r => r.OwnerId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // Configure MenuItem with decimal precision
            modelBuilder.Entity<MenuItem>(entity =>
            {
                entity.HasKey(m => m.Id);
                entity.Property(m => m.Category).IsRequired().HasMaxLength(50);
                entity.Property(m => m.Name).IsRequired().HasMaxLength(100);
                entity.Property(m => m.Description).HasMaxLength(300);
                entity.Property(m => m.Price).HasPrecision(18, 2); // e.g., 15.99
                entity.Property(m => m.ImageUrl).HasMaxLength(500);
            });

            // Configure Reservation
            modelBuilder.Entity<Reservation>(entity =>
            {
                entity.HasKey(r => r.Id);
                entity.Property(r => r.CustomerName).IsRequired().HasMaxLength(100);
                entity.Property(r => r.Email).IsRequired().HasMaxLength(100);
                entity.Property(r => r.Phone).IsRequired().HasMaxLength(20);
                entity.Property(r => r.Status).HasMaxLength(20);
                entity.Property(r => r.ReservationCode).HasMaxLength(10);
                entity.Property(r => r.SpecialRequests).HasMaxLength(500);
            });

            // Configure Review
            modelBuilder.Entity<Review>(entity =>
            {
                entity.HasKey(r => r.Id);
                entity.Property(r => r.UserName).IsRequired().HasMaxLength(100);
                entity.Property(r => r.Email).HasMaxLength(100);
                entity.Property(r => r.Comment).HasMaxLength(1000);
            });

            // Configure Favorite
            modelBuilder.Entity<Favorite>(entity =>
            {
                entity.HasKey(f => f.Id);
                entity.Property(f => f.UserSessionId).HasMaxLength(100); // Made nullable since we'll use UserId
            });

            // Configure relationships
            modelBuilder.Entity<Reservation>()
                .HasOne(r => r.Restaurant)
                .WithMany(r => r.Reservations)
                .HasForeignKey(r => r.RestaurantId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Review>()
                .HasOne(r => r.Restaurant)
                .WithMany(r => r.Reviews)
                .HasForeignKey(r => r.RestaurantId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<MenuItem>()
                .HasOne(m => m.Restaurant)
                .WithMany(r => r.MenuItems)
                .HasForeignKey(m => m.RestaurantId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Favorite>()
                .HasOne(f => f.Restaurant)
                .WithMany()
                .HasForeignKey(f => f.RestaurantId)
                .OnDelete(DeleteBehavior.Cascade);

            // Seed initial data
            SeedData(modelBuilder);
        }

        private void SeedData(ModelBuilder modelBuilder)
        {
            // Restaurants
            modelBuilder.Entity<Restaurant>().HasData(
                new Restaurant
                {
                    Id = 1,
                    Name = "Italian Bistro",
                    Cuisine = "Italian",
                    Address = "123 Main St",
                    City = "New York",
                    Phone = "(555) 123-4567",
                    Rating = 4.5m,
                    PriceRange = 2,
                    IsOpen = true,
                    ImageUrl = "/images/italian.jpg",
                    Description = "Authentic Italian cuisine with fresh ingredients",
                    OpeningTime = new TimeSpan(11, 0, 0),
                    ClosingTime = new TimeSpan(22, 0, 0),
                    Latitude = 40.7128m,
                    Longitude = -74.0060m
                },
                new Restaurant
                {
                    Id = 2,
                    Name = "Dragon Palace",
                    Cuisine = "Chinese",
                    Address = "456 Oak Ave",
                    City = "New York",
                    Phone = "(555) 234-5678",
                    Rating = 4.2m,
                    PriceRange = 1,
                    IsOpen = true,
                    ImageUrl = "/images/chinese.jpg",
                    Description = "Traditional Chinese dishes in a modern setting",
                    OpeningTime = new TimeSpan(10, 30, 0),
                    ClosingTime = new TimeSpan(23, 0, 0),
                    Latitude = 40.7282m,
                    Longitude = -73.7949m
                },
                new Restaurant
                {
                    Id = 3,
                    Name = "Le French Café",
                    Cuisine = "French",
                    Address = "789 Pine St",
                    City = "Chicago",
                    Phone = "(555) 345-6789",
                    Rating = 4.8m,
                    PriceRange = 3,
                    IsOpen = true,
                    ImageUrl = "/images/french.jpg",
                    Description = "Elegant French dining experience",
                    OpeningTime = new TimeSpan(17, 0, 0),
                    ClosingTime = new TimeSpan(23, 30, 0),
                    Latitude = 41.8781m,
                    Longitude = -87.6298m
                },
                new Restaurant
                {
                    Id = 4,
                    Name = "Tokyo Sushi",
                    Cuisine = "Japanese",
                    Address = "321 Elm St",
                    City = "Los Angeles",
                    Phone = "(555) 456-7890",
                    Rating = 4.6m,
                    PriceRange = 2,
                    IsOpen = true,
                    ImageUrl = "/images/japanese.jpg",
                    Description = "Fresh sushi and traditional Japanese dishes",
                    OpeningTime = new TimeSpan(12, 0, 0),
                    ClosingTime = new TimeSpan(22, 30, 0),
                    Latitude = 34.0522m,
                    Longitude = -118.2437m
                },
                new Restaurant
                {
                    Id = 5,
                    Name = "Mexican Fiesta",
                    Cuisine = "Mexican",
                    Address = "654 Maple Dr",
                    City = "Chicago",
                    Phone = "(555) 567-8901",
                    Rating = 4.3m,
                    PriceRange = 1,
                    IsOpen = true,
                    ImageUrl = "/images/mexican.jpg",
                    Description = "Vibrant Mexican flavors and atmosphere",
                    OpeningTime = new TimeSpan(11, 0, 0),
                    ClosingTime = new TimeSpan(22, 0, 0),
                    Latitude = 41.8781m,
                    Longitude = -87.6298m
                }
            );

            // Menu Items
            modelBuilder.Entity<MenuItem>().HasData(
                new MenuItem { Id = 1, RestaurantId = 1, Category = "Appetizers", Name = "Bruschetta", Description = "Toasted bread topped with tomatoes, garlic, and basil", Price = 8.99m, IsVegetarian = true },
                new MenuItem { Id = 2, RestaurantId = 1, Category = "Main Course", Name = "Spaghetti Carbonara", Description = "Classic pasta with eggs, cheese, pancetta, and pepper", Price = 16.99m },
                new MenuItem { Id = 3, RestaurantId = 1, Category = "Main Course", Name = "Margherita Pizza", Description = "Traditional pizza with tomato, mozzarella, and basil", Price = 14.99m, IsVegetarian = true },
                new MenuItem { Id = 4, RestaurantId = 1, Category = "Desserts", Name = "Tiramisu", Description = "Classic Italian dessert with coffee-soaked ladyfingers", Price = 7.99m, IsVegetarian = true },

                new MenuItem { Id = 5, RestaurantId = 2, Category = "Appetizers", Name = "Spring Rolls", Description = "Crispy vegetable spring rolls with sweet chili sauce", Price = 6.99m, IsVegetarian = true },
                new MenuItem { Id = 6, RestaurantId = 2, Category = "Main Course", Name = "Kung Pao Chicken", Description = "Spicy stir-fried chicken with peanuts and vegetables", Price = 13.99m, IsSpicy = true },
                new MenuItem { Id = 7, RestaurantId = 2, Category = "Main Course", Name = "Vegetable Lo Mein", Description = "Stir-fried noodles with mixed vegetables", Price = 11.99m, IsVegetarian = true },

                new MenuItem { Id = 8, RestaurantId = 3, Category = "Appetizers", Name = "Escargot", Description = "Snails cooked in garlic herb butter", Price = 12.99m },
                new MenuItem { Id = 9, RestaurantId = 3, Category = "Main Course", Name = "Coq au Vin", Description = "Chicken braised with wine, mushrooms, and bacon", Price = 24.99m },
                new MenuItem { Id = 10, RestaurantId = 3, Category = "Desserts", Name = "Crème Brûlée", Description = "Rich custard topped with caramelized sugar", Price = 9.99m, IsVegetarian = true }
            );

            // Sample Reviews
            modelBuilder.Entity<Review>().HasData(
                new Review { Id = 1, RestaurantId = 1, UserName = "John D.", Email = "john@email.com", Rating = 5, Comment = "Amazing pasta! The service was exceptional.", CreatedDate = DateTime.Now.AddDays(-5), IsVerified = true },
                new Review { Id = 2, RestaurantId = 1, UserName = "Sarah M.", Email = "sarah@email.com", Rating = 4, Comment = "Great atmosphere and food. Will come back!", CreatedDate = DateTime.Now.AddDays(-10), IsVerified = true },
                new Review { Id = 3, RestaurantId = 2, UserName = "Mike T.", Email = "mike@email.com", Rating = 5, Comment = "Best Chinese food in town! The dumplings are incredible.", CreatedDate = DateTime.Now.AddDays(-3), IsVerified = true },
                new Review { Id = 4, RestaurantId = 3, UserName = "Emma L.", Email = "emma@email.com", Rating = 5, Comment = "Romantic atmosphere and exquisite French cuisine.", CreatedDate = DateTime.Now.AddDays(-7), IsVerified = true },
                new Review { Id = 5, RestaurantId = 4, UserName = "Alex K.", Email = "alex@email.com", Rating = 4, Comment = "Fresh sushi and friendly staff. Great experience!", CreatedDate = DateTime.Now.AddDays(-2), IsVerified = true }
            );
        }
    }
}