namespace RestaurantFinder.Models
{
    public class UserSession
    {
        public string SessionId { get; set; } = string.Empty;
        public List<Favorite> Favorites { get; set; } = new List<Favorite>();
        public DateTime LastActivity { get; set; } = DateTime.Now;
    }
}