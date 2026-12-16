namespace TicketBookingApp.Data.Interfaces
{
    public interface IEmailService
    {
        Task SendBookingConfirmationAsync(string toEmail, string userName, Booking booking);
    }
}