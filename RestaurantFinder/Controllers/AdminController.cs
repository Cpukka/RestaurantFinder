using Microsoft.AspNetCore.Mvc;
using RestaurantFinder.Models;
using RestaurantFinder.Services;

namespace RestaurantFinder.Controllers
{
    public class AdminController : Controller
    {
        private readonly IAdminService _adminService;
        private readonly IRestaurantService _restaurantService;
        private readonly IReservationService _reservationService;

        public AdminController(IAdminService adminService, IRestaurantService restaurantService, IReservationService reservationService)
        {
            _adminService = adminService;
            _restaurantService = restaurantService;
            _reservationService = reservationService;
        }

        public IActionResult Index()
        {
            var restaurants = _restaurantService.GetAllRestaurants();
            var reservations = _adminService.GetAllReservations();
            var reviews = _adminService.GetAllReviews();

            ViewBag.RestaurantCount = restaurants.Count();
            ViewBag.ReservationCount = reservations.Count();
            ViewBag.ReviewCount = reviews.Count();

            return View();
        }

        public IActionResult ManageRestaurants()
        {
            var restaurants = _restaurantService.GetAllRestaurants();
            return View(restaurants);
        }

        public IActionResult ManageReservations()
        {
            var reservations = _adminService.GetAllReservations();
            return View(reservations);
        }

        public IActionResult ManageReviews()
        {
            var reviews = _adminService.GetAllReviews();
            return View(reviews);
        }

        [HttpPost]
        public IActionResult DeleteRestaurant(int id)
        {
            _adminService.DeleteRestaurant(id);
            TempData["SuccessMessage"] = "Restaurant deleted successfully.";
            return RedirectToAction("ManageRestaurants");
        }
    }
}