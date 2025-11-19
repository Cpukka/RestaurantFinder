using Microsoft.EntityFrameworkCore;
using RestaurantFinder.Data;
using RestaurantFinder.Models;

namespace RestaurantFinder.Services
{
    public interface IReservationService
    {
        void CreateReservation(Reservation reservation);
        Task CreateReservationAsync(Reservation reservation);
        IEnumerable<Reservation> GetRestaurantReservations(int restaurantId);
        Task<IEnumerable<Reservation>> GetRestaurantReservationsAsync(int restaurantId);
        Reservation? GetReservationByCode(string code);
        Task<Reservation?> GetReservationByCodeAsync(string code);
        void UpdateReservationStatus(int reservationId, string status);
        Task UpdateReservationStatusAsync(int reservationId, string status);
    }

    public class ReservationService : IReservationService
    {
        private readonly RestaurantDbContext _context;
        private readonly Random _random = new Random();

        public ReservationService(RestaurantDbContext context)
        {
            _context = context;
        }

        // Sync methods
        public void CreateReservation(Reservation reservation)
        {
            reservation.ReservationCode = GenerateReservationCode();
            reservation.Status = "Confirmed";
            reservation.CreatedDate = DateTime.Now;

            _context.Reservations.Add(reservation);
            _context.SaveChanges();
        }

        public IEnumerable<Reservation> GetRestaurantReservations(int restaurantId)
        {
            return _context.Reservations
                .Where(r => r.RestaurantId == restaurantId)
                .OrderByDescending(r => r.ReservationDate)
                .ToList();
        }

        public Reservation? GetReservationByCode(string code)
        {
            return _context.Reservations
                .FirstOrDefault(r => r.ReservationCode == code);
        }

        public void UpdateReservationStatus(int reservationId, string status)
        {
            var reservation = _context.Reservations.FirstOrDefault(r => r.Id == reservationId);
            if (reservation != null)
            {
                reservation.Status = status;
                _context.SaveChanges();
            }
        }

        // Async methods
        public async Task CreateReservationAsync(Reservation reservation)
        {
            reservation.ReservationCode = GenerateReservationCode();
            reservation.Status = "Confirmed";
            reservation.CreatedDate = DateTime.Now;

            await _context.Reservations.AddAsync(reservation);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<Reservation>> GetRestaurantReservationsAsync(int restaurantId)
        {
            return await _context.Reservations
                .Where(r => r.RestaurantId == restaurantId)
                .OrderByDescending(r => r.ReservationDate)
                .ToListAsync();
        }

        public async Task<Reservation?> GetReservationByCodeAsync(string code)
        {
            return await _context.Reservations
                .FirstOrDefaultAsync(r => r.ReservationCode == code);
        }

        public async Task UpdateReservationStatusAsync(int reservationId, string status)
        {
            var reservation = await _context.Reservations
                .FirstOrDefaultAsync(r => r.Id == reservationId);

            if (reservation != null)
            {
                reservation.Status = status;
                await _context.SaveChangesAsync();
            }
        }

        private string GenerateReservationCode()
        {
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
            return new string(Enumerable.Repeat(chars, 8)
                .Select(s => s[_random.Next(s.Length)]).ToArray());
        }
    }
}