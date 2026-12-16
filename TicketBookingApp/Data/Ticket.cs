namespace TicketBookingApp.Data
{
    public class Ticket
    {
        public int Id { get; set; }
        public int EventId { get; set; }
        public Event? Event { get; set; }

        public string SeatNumber { get; set; } = "";
        public decimal Price { get; set; }
        public TicketStatus Status { get; set; } = TicketStatus.Available;

        public int? BookingId { get; set; }
        public Booking? Booking { get; set; }
    }
}