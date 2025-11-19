using RestaurantFinder.Models;
using RestaurantFinder.Data;
using Microsoft.EntityFrameworkCore;

namespace RestaurantFinder.Services
{
    public interface IRestaurantService
    {
        // Keep both sync and async versions for now to avoid breaking changes
        IEnumerable<Restaurant> GetAllRestaurants();
        Task<IEnumerable<Restaurant>> GetAllRestaurantsAsync();

        IEnumerable<Restaurant> SearchRestaurants(SearchCriteria criteria);
        Task<IEnumerable<Restaurant>> SearchRestaurantsAsync(SearchCriteria criteria);

        Restaurant? GetRestaurantById(int id);
        Task<Restaurant?> GetRestaurantByIdAsync(int id);

        IEnumerable<string> GetAvailableCuisines();
        Task<IEnumerable<string>> GetAvailableCuisinesAsync();

        IEnumerable<string> GetAvailableCities();
        Task<IEnumerable<string>> GetAvailableCitiesAsync();

        IEnumerable<MenuItem> GetRestaurantMenu(int restaurantId);
        Task<IEnumerable<MenuItem>> GetRestaurantMenuAsync(int restaurantId);

        IEnumerable<Restaurant> GetFeaturedRestaurants();
        Task<IEnumerable<Restaurant>> GetFeaturedRestaurantsAsync();

        Task AddRestaurantAsync(Restaurant restaurant);
        Task UpdateRestaurantAsync(Restaurant restaurant);
        Task DeleteRestaurantAsync(int id);
    }

    public class RestaurantService : IRestaurantService
    {
        private readonly RestaurantDbContext _context;

        public RestaurantService(RestaurantDbContext context)
        {
            _context = context;
        }

        // Sync methods (for existing code)
        public IEnumerable<Restaurant> GetAllRestaurants()
        {
            return _context.Restaurants
                .Include(r => r.MenuItems)
                .Include(r => r.Reviews)
                .ToList();
        }

        public Restaurant? GetRestaurantById(int id)
        {
            return _context.Restaurants
                .Include(r => r.MenuItems)
                .Include(r => r.Reviews)
                .FirstOrDefault(r => r.Id == id);
        }

        public IEnumerable<Restaurant> SearchRestaurants(SearchCriteria criteria)
        {
            var query = _context.Restaurants.AsQueryable();

            if (!string.IsNullOrEmpty(criteria.Name))
                query = query.Where(r => r.Name.Contains(criteria.Name));

            if (!string.IsNullOrEmpty(criteria.Cuisine))
                query = query.Where(r => r.Cuisine == criteria.Cuisine);

            if (!string.IsNullOrEmpty(criteria.City))
                query = query.Where(r => r.City == criteria.City);

            if (criteria.MinRating.HasValue)
                query = query.Where(r => r.Rating >= criteria.MinRating.Value);

            if (criteria.MaxPrice.HasValue)
                query = query.Where(r => r.PriceRange <= criteria.MaxPrice.Value);

            if (criteria.IsOpenNow.HasValue && criteria.IsOpenNow.Value)
            {
                var now = DateTime.Now.TimeOfDay;
                query = query.Where(r => r.IsOpen && now >= r.OpeningTime && now <= r.ClosingTime);
            }

            return query
                .Include(r => r.Reviews)
                .ToList();
        }

        public IEnumerable<string> GetAvailableCuisines()
        {
            return _context.Restaurants
                .Select(r => r.Cuisine)
                .Distinct()
                .OrderBy(c => c)
                .ToList();
        }

        public IEnumerable<string> GetAvailableCities()
        {
            return _context.Restaurants
                .Select(r => r.City)
                .Distinct()
                .OrderBy(c => c)
                .ToList();
        }

        public IEnumerable<MenuItem> GetRestaurantMenu(int restaurantId)
        {
            return _context.MenuItems
                .Where(m => m.RestaurantId == restaurantId)
                .OrderBy(m => m.Category)
                .ThenBy(m => m.Name)
                .ToList();
        }

        public IEnumerable<Restaurant> GetFeaturedRestaurants()
        {
            return _context.Restaurants
                .Where(r => r.Rating >= 4.5m)
                .OrderByDescending(r => r.Rating)
                .Take(3)
                .Include(r => r.Reviews)
                .ToList();
        }

        // Async methods (for new code)
        public async Task<IEnumerable<Restaurant>> GetAllRestaurantsAsync()
        {
            return await _context.Restaurants
                .Include(r => r.MenuItems)
                .Include(r => r.Reviews)
                .ToListAsync();
        }

        public async Task<Restaurant?> GetRestaurantByIdAsync(int id)
        {
            return await _context.Restaurants
                .Include(r => r.MenuItems)
                .Include(r => r.Reviews)
                .FirstOrDefaultAsync(r => r.Id == id);
        }

        public async Task<IEnumerable<Restaurant>> SearchRestaurantsAsync(SearchCriteria criteria)
        {
            var query = _context.Restaurants.AsQueryable();

            if (!string.IsNullOrEmpty(criteria.Name))
                query = query.Where(r => r.Name.Contains(criteria.Name));

            if (!string.IsNullOrEmpty(criteria.Cuisine))
                query = query.Where(r => r.Cuisine == criteria.Cuisine);

            if (!string.IsNullOrEmpty(criteria.City))
                query = query.Where(r => r.City == criteria.City);

            if (criteria.MinRating.HasValue)
                query = query.Where(r => r.Rating >= criteria.MinRating.Value);

            if (criteria.MaxPrice.HasValue)
                query = query.Where(r => r.PriceRange <= criteria.MaxPrice.Value);

            if (criteria.IsOpenNow.HasValue && criteria.IsOpenNow.Value)
            {
                var now = DateTime.Now.TimeOfDay;
                query = query.Where(r => r.IsOpen && now >= r.OpeningTime && now <= r.ClosingTime);
            }

            return await query
                .Include(r => r.Reviews)
                .ToListAsync();
        }

        public async Task<IEnumerable<string>> GetAvailableCuisinesAsync()
        {
            return await _context.Restaurants
                .Select(r => r.Cuisine)
                .Distinct()
                .OrderBy(c => c)
                .ToListAsync();
        }

        public async Task<IEnumerable<string>> GetAvailableCitiesAsync()
        {
            return await _context.Restaurants
                .Select(r => r.City)
                .Distinct()
                .OrderBy(c => c)
                .ToListAsync();
        }

        public async Task<IEnumerable<MenuItem>> GetRestaurantMenuAsync(int restaurantId)
        {
            return await _context.MenuItems
                .Where(m => m.RestaurantId == restaurantId)
                .OrderBy(m => m.Category)
                .ThenBy(m => m.Name)
                .ToListAsync();
        }

        public async Task<IEnumerable<Restaurant>> GetFeaturedRestaurantsAsync()
        {
            return await _context.Restaurants
                .Where(r => r.Rating >= 4.5m)
                .OrderByDescending(r => r.Rating)
                .Take(3)
                .Include(r => r.Reviews)
                .ToListAsync();
        }

        public async Task AddRestaurantAsync(Restaurant restaurant)
        {
            await _context.Restaurants.AddAsync(restaurant);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateRestaurantAsync(Restaurant restaurant)
        {
            _context.Restaurants.Update(restaurant);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteRestaurantAsync(int id)
        {
            var restaurant = await GetRestaurantByIdAsync(id);
            if (restaurant != null)
            {
                _context.Restaurants.Remove(restaurant);
                await _context.SaveChangesAsync();
            }
        }
    }
}