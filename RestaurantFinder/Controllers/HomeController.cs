using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using RestaurantFinder.Models;
using RestaurantFinder.Data;

namespace RestaurantFinder.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RestaurantDbContext _context;

        public HomeController(
            ILogger<HomeController> logger,
            UserManager<ApplicationUser> userManager,
            RestaurantDbContext context)
        {
            _logger = logger;
            _userManager = userManager;
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        [Authorize]
        public async Task<IActionResult> Dashboard()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return RedirectToAction("Login", "Account");
            }

            // Get user-specific data for the dashboard
            var reservationsCount = _context.Reservations.Count(r => r.UserId == user.Id);
            var favoritesCount = _context.Favorites.Count(f => f.UserId == user.Id);
            var reviewsCount = _context.Reviews.Count(r => r.UserId == user.Id);

            int restaurantsCount = 0;
            if (user.Role == "RestaurantOwner")
            {
                restaurantsCount = _context.Restaurants.Count(r => r.OwnerId == user.Id);
            }

            // Pass data to view
            ViewBag.UserName = user.UserName;
            ViewBag.UserRole = user.Role;
            ViewBag.FullName = user.FullName;
            ViewBag.Email = user.Email;
            ViewBag.PhoneNumber = user.PhoneNumber;
            ViewBag.MemberSince = user.CreatedAt.ToString("MMMM dd, yyyy");

            // Stats
            ViewBag.ReservationsCount = reservationsCount;
            ViewBag.FavoritesCount = favoritesCount;
            ViewBag.ReviewsCount = reviewsCount;
            ViewBag.RestaurantsCount = restaurantsCount;

            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}