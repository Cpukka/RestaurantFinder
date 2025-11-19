using RestaurantFinder.Models;

namespace RestaurantFinder.Services
{
    public interface IMapService
    {
        Task<(decimal Lat, decimal Lng)> GetCoordinatesAsync(string address, string city);
        Task<string> GetAddressAsync(decimal latitude, decimal longitude);
        double CalculateDistance(decimal lat1, decimal lng1, decimal lat2, decimal lng2);
        List<Restaurant> GetNearbyRestaurants(decimal userLat, decimal userLng, double radiusKm = 10);
    }
}