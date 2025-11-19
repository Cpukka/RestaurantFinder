using RestaurantFinder.Models;

namespace RestaurantFinder.Data
{
    public interface IRestaurantData
    {
        IEnumerable<Restaurant> GetRestaurants();
        Restaurant? GetRestaurantById(int id);
    }

    public class RestaurantData : IRestaurantData
    {
        private readonly List<Restaurant> _restaurants;

        public RestaurantData()
        {
            _restaurants = new List<Restaurant>
            {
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
                    ClosingTime = new TimeSpan(22, 0, 0)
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
                    ClosingTime = new TimeSpan(23, 0, 0)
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
                    ClosingTime = new TimeSpan(23, 30, 0)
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
                    ClosingTime = new TimeSpan(22, 30, 0)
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
                    ClosingTime = new TimeSpan(22, 0, 0)
                },
                new Restaurant
                {
                    Id = 6,
                    Name = "Burger Haven",
                    Cuisine = "American",
                    Address = "555 Burger Lane",
                    City = "Los Angeles",
                    Phone = "(555) 678-9012",
                    Rating = 4.1m,
                    PriceRange = 1,
                    IsOpen = true,
                    ImageUrl = "/images/american.jpg",
                    Description = "Classic American burgers and fries",
                    OpeningTime = new TimeSpan(10, 0, 0),
                    ClosingTime = new TimeSpan(24, 0, 0)
                },
                new Restaurant
                {
                    Id = 7,
                    Name = "Spice Garden",
                    Cuisine = "Indian",
                    Address = "777 Curry Road",
                    City = "New York",
                    Phone = "(555) 789-0123",
                    Rating = 4.7m,
                    PriceRange = 2,
                    IsOpen = true,
                    ImageUrl = "/images/indian.jpg",
                    Description = "Authentic Indian spices and flavors",
                    OpeningTime = new TimeSpan(11, 30, 0),
                    ClosingTime = new TimeSpan(23, 0, 0)
                }
            };
        }

        public IEnumerable<Restaurant> GetRestaurants()
        {
            return _restaurants;
        }

        public Restaurant? GetRestaurantById(int id)
        {
            return _restaurants.FirstOrDefault(r => r.Id == id);
        }
    }
}