using RestaurantFinder.Models;
using RestaurantFinder.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace RestaurantFinder.Services
{
    public class MapService : IMapService
    {
        private readonly RestaurantDbContext _context;
        private readonly IConfiguration _configuration;
        private readonly HttpClient _httpClient;

        public MapService(RestaurantDbContext context, IConfiguration configuration, HttpClient httpClient)
        {
            _context = context;
            _configuration = configuration;
            _httpClient = httpClient;
        }

        public async Task<(decimal Lat, decimal Lng)> GetCoordinatesAsync(string address, string city)
        {
            var apiKey = _configuration["GoogleMaps:ApiKey"];
            if (string.IsNullOrEmpty(apiKey))
            {
                return GetDefaultCoordinates(city);
            }

            var fullAddress = $"{address}, {city}";
            var encodedAddress = Uri.EscapeDataString(fullAddress);

            var url = $"https://maps.googleapis.com/maps/api/geocode/json?address={encodedAddress}&key={apiKey}";

            try
            {
                var response = await _httpClient.GetFromJsonAsync<GoogleGeocodingResponse>(url);

                if (response?.Status == "OK" && response.Results?.Count > 0)
                {
                    var location = response.Results[0].Geometry.Location;
                    return ((decimal)location.Lat, (decimal)location.Lng);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Geocoding error: {ex.Message}");
            }

            return GetDefaultCoordinates(city);
        }

        public async Task<string> GetAddressAsync(decimal latitude, decimal longitude)
        {
            var apiKey = _configuration["GoogleMaps:ApiKey"];
            if (string.IsNullOrEmpty(apiKey))
                return "Address not available";

            var url = $"https://maps.googleapis.com/maps/api/geocode/json?latlng={latitude},{longitude}&key={apiKey}";

            try
            {
                var response = await _httpClient.GetFromJsonAsync<GoogleGeocodingResponse>(url);

                if (response?.Status == "OK" && response.Results?.Count > 0)
                {
                    return response.Results[0].FormattedAddress;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Reverse geocoding error: {ex.Message}");
            }

            return "Address not found";
        }

        public double CalculateDistance(decimal lat1, decimal lng1, decimal lat2, decimal lng2)
        {
            // Haversine formula to calculate distance between two coordinates
            var R = 6371; // Earth's radius in kilometers
            var dLat = ToRadians((double)(lat2 - lat1));
            var dLon = ToRadians((double)(lng2 - lng1));

            var a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                    Math.Cos(ToRadians((double)lat1)) * Math.Cos(ToRadians((double)lat2)) *
                    Math.Sin(dLon / 2) * Math.Sin(dLon / 2);

            var c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
            var distance = R * c;

            return distance;
        }

        public List<Restaurant> GetNearbyRestaurants(decimal userLat, decimal userLng, double radiusKm = 10)
        {
            var restaurants = _context.Restaurants
                .Where(r => r.Latitude.HasValue && r.Longitude.HasValue)
                .ToList();

            var nearbyRestaurants = restaurants
                .Where(r => r.Latitude.HasValue && r.Longitude.HasValue &&
                            CalculateDistance(userLat, userLng, r.Latitude.Value, r.Longitude.Value) <= radiusKm)
                .OrderBy(r => CalculateDistance(
                    userLat, 
                    userLng, 
                    r.Latitude.GetValueOrDefault(), 
                    r.Longitude.GetValueOrDefault()))
                .ToList();

            return nearbyRestaurants;
        }

        private double ToRadians(double degrees) => degrees * Math.PI / 180;

        private (decimal Lat, decimal Lng) GetDefaultCoordinates(string city)
        {
            return city?.ToLower() switch
            {
                "new york" => (40.7128m, -74.0060m),
                "chicago" => (41.8781m, -87.6298m),
                "los angeles" => (34.0522m, -118.2437m),
                _ => (40.7128m, -74.0060m)
            };
        }
    }
}