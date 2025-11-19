using RestaurantFinder.Models;
using RestaurantFinder.Data;
using Microsoft.EntityFrameworkCore;

namespace RestaurantFinder.Services
{
    public interface IReviewService
    {
        IEnumerable<Review> GetRestaurantReviews(int restaurantId);
        Task<IEnumerable<Review>> GetRestaurantReviewsAsync(int restaurantId);
        void AddReview(Review review);
        Task AddReviewAsync(Review review);
        decimal GetAverageRating(int restaurantId);
        Task<decimal> GetAverageRatingAsync(int restaurantId);
        int GetReviewCount(int restaurantId);
        Task<int> GetReviewCountAsync(int restaurantId);
    }

    public class ReviewService : IReviewService
    {
        private readonly RestaurantDbContext _context;

        public ReviewService(RestaurantDbContext context)
        {
            _context = context;
        }

        // Sync methods
        public IEnumerable<Review> GetRestaurantReviews(int restaurantId)
        {
            return _context.Reviews
                .Where(r => r.RestaurantId == restaurantId)
                .OrderByDescending(r => r.CreatedDate)
                .ToList();
        }

        public void AddReview(Review review)
        {
            _context.Reviews.Add(review);
            _context.SaveChanges();
        }

        public decimal GetAverageRating(int restaurantId)
        {
            var reviews = _context.Reviews.Where(r => r.RestaurantId == restaurantId).ToList();
            if (!reviews.Any()) return 0;

            return Math.Round((decimal)reviews.Average(r => r.Rating), 1);
        }

        public int GetReviewCount(int restaurantId)
        {
            return _context.Reviews.Count(r => r.RestaurantId == restaurantId);
        }

        // Async methods
        public async Task<IEnumerable<Review>> GetRestaurantReviewsAsync(int restaurantId)
        {
            return await _context.Reviews
                .Where(r => r.RestaurantId == restaurantId)
                .OrderByDescending(r => r.CreatedDate)
                .ToListAsync();
        }

        public async Task AddReviewAsync(Review review)
        {
            await _context.Reviews.AddAsync(review);
            await _context.SaveChangesAsync();
        }

        public async Task<decimal> GetAverageRatingAsync(int restaurantId)
        {
            var reviews = await _context.Reviews
                .Where(r => r.RestaurantId == restaurantId)
                .ToListAsync();

            if (!reviews.Any()) return 0;

            return Math.Round((decimal)reviews.Average(r => r.Rating), 1);
        }

        public async Task<int> GetReviewCountAsync(int restaurantId)
        {
            return await _context.Reviews
                .CountAsync(r => r.RestaurantId == restaurantId);
        }
    }
}