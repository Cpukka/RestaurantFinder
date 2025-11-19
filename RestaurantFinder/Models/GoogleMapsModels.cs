namespace RestaurantFinder.Models
{
    public class GoogleGeocodingResponse
    {
        public List<GeocodingResult> Results { get; set; } = new List<GeocodingResult>();
        public string Status { get; set; } = string.Empty;
    }

    public class GeocodingResult
    {
        public string FormattedAddress { get; set; } = string.Empty;
        public Geometry Geometry { get; set; } = new Geometry();
    }

    public class Geometry
    {
        public Location Location { get; set; } = new Location();
    }

    public class Location
    {
        public double Lat { get; set; }
        public double Lng { get; set; }
    }
}