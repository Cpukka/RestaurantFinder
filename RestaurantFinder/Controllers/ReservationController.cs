using Microsoft.AspNetCore.Mvc;
using RestaurantFinder.Models;
using RestaurantFinder.Services;

namespace RestaurantFinder.Controllers
{
    public class ReservationController : Controller
    {
        private readonly IReservationService _reservationService;
        private readonly IRestaurantService _restaurantService;

        public ReservationController(IReservationService reservationService, IRestaurantService restaurantService)
        {
            _reservationService = reservationService;
            _restaurantService = restaurantService;
        }

        public IActionResult Create(int restaurantId)
        {
            var restaurant = _restaurantService.GetRestaurantById(restaurantId);
            if (restaurant == null)
            {
                return NotFound();
            }

            var reservation = new Reservation
            {
                RestaurantId = restaurantId,
                ReservationDate = DateTime.Today.AddDays(1),
                ReservationTime = new TimeSpan(19, 0, 0) // 7:00 PM default
            };

            ViewBag.Restaurant = restaurant;
            return View(reservation);
        }

        [HttpPost]
        public IActionResult Create(Reservation reservation)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    _reservationService.CreateReservation(reservation);
                    return RedirectToAction("Confirmation", new { code = reservation.ReservationCode });
                }
                catch (Exception)
                {
                    ModelState.AddModelError("", "There was an error creating your reservation. Please try again.");
                }
            }

            // If we got this far, something failed; redisplay form
            var restaurant = _restaurantService.GetRestaurantById(reservation.RestaurantId);
            if (restaurant != null)
            {
                ViewBag.Restaurant = restaurant;
            }
            return View(reservation);
        }

        public IActionResult Confirmation(string code)
        {
            var reservation = _reservationService.GetReservationByCode(code);
            if (reservation == null)
            {
                return NotFound();
            }

            var restaurant = _restaurantService.GetRestaurantById(reservation.RestaurantId);
            ViewBag.Restaurant = restaurant;

            return View(reservation);
        }

        public IActionResult CheckAvailability(int restaurantId, DateTime date, TimeSpan time, int partySize)
        {
            // Simple availability check - in real app, check against actual reservations
            var isAvailable = true;
            var message = "Table available!";

            // Demo logic: Assume restaurant can handle the party size
            // and there's no overbooking for demo purposes
            if (partySize > 10)
            {
                isAvailable = false;
                message = "For parties larger than 10, please call the restaurant directly.";
            }
            else if (time < new TimeSpan(11, 0, 0) || time > new TimeSpan(22, 0, 0))
            {
                isAvailable = false;
                message = "Reservation time must be during restaurant operating hours (11:00 AM - 10:00 PM).";
            }

            return Json(new { available = isAvailable, message });
        }
    }
}