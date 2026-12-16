namespace TicketBookingApp.Data
{
    public class Booking
    {
        public int Id { get; set; }

        public string UserId { get; set; } = "";
        public ApplicationUser? User { get; set; }

        public int EventId { get; set; }
        public Event? Event { get; set; }

        public DateTime CreatedAt { get; set; }
        public decimal TotalPrice { get; set; }
        public string ConfirmationCode { get; set; } = "";
        public string ContactEmail { get; set; } = "";

        public List<Ticket> Tickets { get; set; } = new();
    }
}
