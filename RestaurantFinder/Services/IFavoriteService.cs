using RestaurantFinder.Models;
using RestaurantFinder.Data;
using Microsoft.EntityFrameworkCore;

namespace RestaurantFinder.Services
{
    public interface IFavoriteService
    {
        void AddToFavorites(int restaurantId, string sessionId);
        void RemoveFromFavorites(int restaurantId, string sessionId);
        bool IsFavorite(int restaurantId, string sessionId);
        List<Restaurant> GetFavoriteRestaurants(string sessionId);
    }

    public class FavoriteService : IFavoriteService
    {
        private readonly RestaurantDbContext _context;

        public FavoriteService(RestaurantDbContext context)
        {
            _context = context;
        }

        public void AddToFavorites(int restaurantId, string sessionId)
        {
            if (!_context.Favorites.Any(f => f.RestaurantId == restaurantId && f.UserSessionId == sessionId))
            {
                _context.Favorites.Add(new Favorite
                {
                    RestaurantId = restaurantId,
                    UserSessionId = sessionId,
                    AddedDate = DateTime.Now
                });
                _context.SaveChanges();
            }
        }

        public void RemoveFromFavorites(int restaurantId, string sessionId)
        {
            var favorite = _context.Favorites
                .FirstOrDefault(f => f.RestaurantId == restaurantId && f.UserSessionId == sessionId);

            if (favorite != null)
            {
                _context.Favorites.Remove(favorite);
                _context.SaveChanges();
            }
        }

        public bool IsFavorite(int restaurantId, string sessionId)
        {
            return _context.Favorites
                .Any(f => f.RestaurantId == restaurantId && f.UserSessionId == sessionId);
        }

        public List<Restaurant> GetFavoriteRestaurants(string sessionId)
        {
            var favoriteIds = _context.Favorites
                .Where(f => f.UserSessionId == sessionId)
                .Select(f => f.RestaurantId)
                .ToList();

            return _context.Restaurants
                .Where(r => favoriteIds.Contains(r.Id))
                .ToList();
        }
    }
}