using Microsoft.EntityFrameworkCore;
using TicketBookingApp.Data.Interfaces;

namespace TicketBookingApp.Data.Services
{
    public class MSSQLTicketService(ApplicationDbContext context, IEmailService emailService) : ITicketService
    {
        public async Task<IEnumerable<Event>> SearchEventsAsync(string? query = null, string? category = null, DateTime? from = null)
        {
            var q = context.Events.Include(e => e.Tickets).AsQueryable();
            if (!string.IsNullOrWhiteSpace(query))
                q = q.Where(e => e.Title!.Contains(query) || e.Description!.Contains(query) || e.Venue!.Contains(query));
            if (!string.IsNullOrWhiteSpace(category))
                q = q.Where(e => e.Category == category);
            if (from.HasValue)
                q = q.Where(e => e.StartsAt >= from.Value);
            return await q.OrderBy(e => e.StartsAt).ToArrayAsync();
        }

        public async Task<IEnumerable<string>> GetCategoriesAsync()
            => await context.Events.Select(e => e.Category!).Distinct().OrderBy(c => c).ToArrayAsync();

        public async Task<Event?> GetEventAsync(int id)
            => await context.Events.Include(e => e.Tickets).FirstOrDefaultAsync(e => e.Id == id);

        public async Task<IEnumerable<Ticket>> GetAvailableTicketsAsync(int eventId)
            => await context.Tickets.Where(t => t.EventId == eventId && t.Status == TicketStatus.Available)
                                    .OrderBy(t => t.SeatNumber).ToArrayAsync();

        public async Task<Booking> PurchaseAsync(int eventId, int ticketCount, string userId, string email, string userName)
        {
            if (ticketCount <= 0) throw new ArgumentException("Количество билетов должно быть положительным.");

            var ev = await context.Events.Include(e => e.Tickets).FirstAsync(e => e.Id == eventId);
            var selected = ev.Tickets.Where(t => t.Status == TicketStatus.Available)
                                     .OrderBy(t => t.SeatNumber).Take(ticketCount).ToList();
            if (selected.Count < ticketCount)
                throw new InvalidOperationException("Недостаточно свободных билетов.");

            var booking = new Booking
            {
                UserId = userId,
                EventId = eventId,
                Event = ev,
                CreatedAt = DateTime.Now,
                ContactEmail = email,
                ConfirmationCode = Guid.NewGuid().ToString("N")[..8].ToUpper(),
                TotalPrice = selected.Sum(t => t.Price)
            };

            foreach (var t in selected)
            {
                t.Status = TicketStatus.Sold;
                t.Booking = booking;
            }

            context.Bookings.Add(booking);
            await context.SaveChangesAsync();
            await emailService.SendBookingConfirmationAsync(email, userName, booking);
            return booking;
        }

        public async Task<IEnumerable<Booking>> GetUserBookingsAsync(string userId)
            => await context.Bookings.Include(b => b.Event).Include(b => b.Tickets)
                                     .Where(b => b.UserId == userId)
                                     .OrderByDescending(b => b.CreatedAt).ToArrayAsync();
    }
}