using RestaurantFinder.Models;
using RestaurantFinder.Data;
using Microsoft.EntityFrameworkCore;

namespace RestaurantFinder.Services
{
    public interface IAdminService
    {
        IEnumerable<Reservation> GetAllReservations();
        Task<IEnumerable<Reservation>> GetAllReservationsAsync();
        IEnumerable<Review> GetAllReviews();
        Task<IEnumerable<Review>> GetAllReviewsAsync();
        void DeleteRestaurant(int restaurantId);
        Task DeleteRestaurantAsync(int restaurantId);
        void UpdateRestaurant(Restaurant restaurant);
        Task UpdateRestaurantAsync(Restaurant restaurant);
    }

    public class AdminService : IAdminService
    {
        private readonly RestaurantDbContext _context;

        public AdminService(RestaurantDbContext context)
        {
            _context = context;
        }

        // Sync methods
        public IEnumerable<Reservation> GetAllReservations()
        {
            return _context.Reservations
                .Include(r => r.Restaurant)
                .OrderByDescending(r => r.CreatedDate)
                .ToList();
        }

        public IEnumerable<Review> GetAllReviews()
        {
            return _context.Reviews
                .Include(r => r.Restaurant)
                .OrderByDescending(r => r.CreatedDate)
                .ToList();
        }

        public void DeleteRestaurant(int restaurantId)
        {
            var restaurant = _context.Restaurants.Find(restaurantId);
            if (restaurant != null)
            {
                _context.Restaurants.Remove(restaurant);
                _context.SaveChanges();
            }
        }

        public void UpdateRestaurant(Restaurant restaurant)
        {
            _context.Restaurants.Update(restaurant);
            _context.SaveChanges();
        }

        // Async methods
        public async Task<IEnumerable<Reservation>> GetAllReservationsAsync()
        {
            return await _context.Reservations
                .Include(r => r.Restaurant)
                .OrderByDescending(r => r.CreatedDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<Review>> GetAllReviewsAsync()
        {
            return await _context.Reviews
                .Include(r => r.Restaurant)
                .OrderByDescending(r => r.CreatedDate)
                .ToListAsync();
        }

        public async Task DeleteRestaurantAsync(int restaurantId)
        {
            var restaurant = await _context.Restaurants.FindAsync(restaurantId);
            if (restaurant != null)
            {
                _context.Restaurants.Remove(restaurant);
                await _context.SaveChangesAsync();
            }
        }

        public async Task UpdateRestaurantAsync(Restaurant restaurant)
        {
            _context.Restaurants.Update(restaurant);
            await _context.SaveChangesAsync();
        }
    }
}