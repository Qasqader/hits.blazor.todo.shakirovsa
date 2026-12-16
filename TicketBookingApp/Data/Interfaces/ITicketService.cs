namespace TicketBookingApp.Data.Interfaces
{
    public interface ITicketService
    {
        Task<IEnumerable<Event>> SearchEventsAsync(string? query = null, string? category = null, DateTime? from = null);
        Task<IEnumerable<string>> GetCategoriesAsync();
        Task<Event?> GetEventAsync(int id);
        Task<IEnumerable<Ticket>> GetAvailableTicketsAsync(int eventId);
        Task<Booking> PurchaseAsync(int eventId, int ticketCount, string userId, string email, string userName);
        Task<IEnumerable<Booking>> GetUserBookingsAsync(string userId);
    }
}
