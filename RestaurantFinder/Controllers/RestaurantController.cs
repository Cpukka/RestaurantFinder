using Microsoft.AspNetCore.Mvc;
using RestaurantFinder.Models;
using RestaurantFinder.Services;
using Microsoft.Extensions.Configuration;

namespace RestaurantFinder.Controllers
{
    public class RestaurantController : Controller
    {
        private readonly IRestaurantService _restaurantService;
        private readonly IReviewService _reviewService;
        private readonly IFavoriteService _favoriteService;
        private readonly IReservationService _reservationService;
        private readonly IMapService _mapService;
        private readonly IConfiguration _configuration;

        public RestaurantController(
            IRestaurantService restaurantService,
            IReviewService reviewService,
            IFavoriteService favoriteService,
            IReservationService reservationService,
            IMapService mapService,
            IConfiguration configuration)
        {
            _restaurantService = restaurantService;
            _reviewService = reviewService;
            _favoriteService = favoriteService;
            _reservationService = reservationService;
            _mapService = mapService;
            _configuration = configuration;
        }

        public IActionResult Index()
        {
            var restaurants = _restaurantService.GetAllRestaurants();
            var featuredRestaurants = _restaurantService.GetFeaturedRestaurants();

            ViewBag.Cuisines = _restaurantService.GetAvailableCuisines();
            ViewBag.Cities = _restaurantService.GetAvailableCities();
            ViewBag.FeaturedRestaurants = featuredRestaurants;
            ViewBag.SessionId = GetUserSessionId();

            return View(restaurants);
        }

        [HttpPost]
        public IActionResult Search(SearchCriteria criteria)
        {
            var restaurants = _restaurantService.SearchRestaurants(criteria);
            ViewBag.Cuisines = _restaurantService.GetAvailableCuisines();
            ViewBag.Cities = _restaurantService.GetAvailableCities();
            ViewBag.SessionId = GetUserSessionId();

            return View("Index", restaurants);
        }

        public IActionResult Details(int id)
        {
            var restaurant = _restaurantService.GetRestaurantById(id);
            if (restaurant == null)
            {
                return NotFound();
            }

            var reviews = _reviewService.GetRestaurantReviews(id);
            var menuItems = _restaurantService.GetRestaurantMenu(id);
            var averageRating = _reviewService.GetAverageRating(id);
            var reviewCount = _reviewService.GetReviewCount(id);
            var isFavorite = _favoriteService.IsFavorite(id, GetUserSessionId());

            ViewBag.Reviews = reviews;
            ViewBag.MenuItems = menuItems;
            ViewBag.AverageRating = averageRating;
            ViewBag.ReviewCount = reviewCount;
            ViewBag.IsFavorite = isFavorite;
            ViewBag.SessionId = GetUserSessionId();
            ViewBag.GoogleMapsApiKey = _configuration["GoogleMaps:ApiKey"];

            return View(restaurant);
        }

        // Add new action for map view
        public IActionResult Map()
        {
            var restaurants = _restaurantService.GetAllRestaurants()
                .Where(r => r.Latitude.HasValue && r.Longitude.HasValue)
                .ToList();

            ViewBag.GoogleMapsApiKey = _configuration["GoogleMaps:ApiKey"];
            return View(restaurants);
        }

        // Add action for nearby restaurants
        public IActionResult Nearby(decimal? lat, decimal? lng)
        {
            if (!lat.HasValue || !lng.HasValue)
            {
                // Default to New York coordinates
                lat = 40.7128m;
                lng = -74.0060m;
            }

            var nearbyRestaurants = _mapService.GetNearbyRestaurants(lat.Value, lng.Value, 10); // 10km radius

            ViewBag.UserLat = lat;
            ViewBag.UserLng = lng;
            ViewBag.GoogleMapsApiKey = _configuration["GoogleMaps:ApiKey"];

            return View(nearbyRestaurants);
        }

        [HttpPost]
        public IActionResult AddReview(Review review)
        {
            if (ModelState.IsValid && review != null)
            {
                _reviewService.AddReview(review);
                TempData["SuccessMessage"] = "Thank you for your review!";
            }
            else
            {
                TempData["ErrorMessage"] = "Please fill in all required fields.";
            }

            return RedirectToAction("Details", new { id = review?.RestaurantId ?? 0 });
        }

        [HttpPost]
        public IActionResult ToggleFavorite(int restaurantId)
        {
            var sessionId = GetUserSessionId();
            var isCurrentlyFavorite = _favoriteService.IsFavorite(restaurantId, sessionId);

            if (isCurrentlyFavorite)
            {
                _favoriteService.RemoveFromFavorites(restaurantId, sessionId);
                TempData["SuccessMessage"] = "Removed from favorites";
            }
            else
            {
                _favoriteService.AddToFavorites(restaurantId, sessionId);
                TempData["SuccessMessage"] = "Added to favorites!";
            }

            return RedirectToAction("Details", new { id = restaurantId });
        }

        public IActionResult Favorites()
        {
            var sessionId = GetUserSessionId();
            var favorites = _favoriteService.GetFavoriteRestaurants(sessionId);
            ViewBag.SessionId = sessionId;

            return View(favorites);
        }

        private string GetUserSessionId()
        {
            var sessionId = HttpContext.Session.GetString("UserSessionId");
            if (string.IsNullOrEmpty(sessionId))
            {
                sessionId = Guid.NewGuid().ToString();
                HttpContext.Session.SetString("UserSessionId", sessionId);
            }
            return sessionId;
        }
    }
}