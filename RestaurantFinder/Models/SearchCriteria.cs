namespace RestaurantFinder.Models
{
    public class SearchCriteria
    {
        public string? Name { get; set; }
        public string? Cuisine { get; set; }
        public string? City { get; set; }
        public decimal? MinRating { get; set; }
        public decimal? MaxPrice { get; set; }
        public bool? IsOpenNow { get; set; }

        // New filters
        public bool? IsVegetarian { get; set; }
        public bool? IsVegan { get; set; }
        public bool? IsGlutenFree { get; set; }
        public bool? HasDelivery { get; set; }
        public bool? HasTakeout { get; set; }
        public string? SortBy { get; set; } // rating, price, name
        public string? SortOrder { get; set; } // asc, desc
    }
}