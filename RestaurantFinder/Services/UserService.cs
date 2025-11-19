using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using RestaurantFinder.Data;
using RestaurantFinder.Models;
using System.Security.Claims;

namespace RestaurantFinder.Services
{
    public interface IUserService
    {
        Task<ApplicationUser?> GetCurrentUserAsync();
        string? GetCurrentUserId();
        bool IsUserAuthenticated();
        Task<List<Reservation>> GetUserReservationsAsync();
        Task<List<Review>> GetUserReviewsAsync();
        Task<List<Restaurant>> GetUserFavoritesAsync();
    }

    public class UserService : IUserService
    {
        private readonly RestaurantDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public UserService(RestaurantDbContext context, UserManager<ApplicationUser> userManager, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _userManager = userManager;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<ApplicationUser?> GetCurrentUserAsync()
        {
            var user = _httpContextAccessor.HttpContext?.User;
            if (user == null || user.Identity?.IsAuthenticated != true)
                return null;

            return await _userManager.GetUserAsync(user);
        }

        public string? GetCurrentUserId()
        {
            var user = _httpContextAccessor.HttpContext?.User;
            if (user == null || user.Identity?.IsAuthenticated != true)
                return null;

            return _userManager.GetUserId(user);
        }

        public bool IsUserAuthenticated()
        {
            return _httpContextAccessor.HttpContext?.User?.Identity?.IsAuthenticated == true;
        }

        public async Task<List<Reservation>> GetUserReservationsAsync()
        {
            var userId = GetCurrentUserId();
            if (string.IsNullOrEmpty(userId))
                return new List<Reservation>();

            return await _context.Reservations
                .Where(r => r.UserId == userId)
                .Include(r => r.Restaurant)
                .OrderByDescending(r => r.ReservationDate)
                .ToListAsync();
        }

        public async Task<List<Review>> GetUserReviewsAsync()
        {
            var userId = GetCurrentUserId();
            if (string.IsNullOrEmpty(userId))
                return new List<Review>();

            return await _context.Reviews
                .Where(r => r.UserId == userId)
                .Include(r => r.Restaurant)
                .OrderByDescending(r => r.CreatedDate)
                .ToListAsync();
        }

        public async Task<List<Restaurant>> GetUserFavoritesAsync()
        {
            var userId = GetCurrentUserId();
            if (string.IsNullOrEmpty(userId))
                return new List<Restaurant>();

            var favoriteIds = await _context.Favorites
                .Where(f => f.UserId == userId)
                .Select(f => f.RestaurantId)
                .ToListAsync();

            return await _context.Restaurants
                .Where(r => favoriteIds.Contains(r.Id))
                .ToListAsync();
        }
    }
}