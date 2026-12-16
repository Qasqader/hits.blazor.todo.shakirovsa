using System.ComponentModel.DataAnnotations;
using System.Net.Sockets;

namespace TicketBookingApp.Data
{
    public class Event
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Название обязательно")]
        public string? Title { get; set; }

        [Required(ErrorMessage = "Описание обязательно")]
        public string? Description { get; set; }

        [Required(ErrorMessage = "Площадка обязательна")]
        public string? Venue { get; set; }

        public string? Category { get; set; }
        public DateTime StartsAt { get; set; }
        public decimal Price { get; set; }
        public int TotalSeats { get; set; }

        public List<Ticket> Tickets { get; set; } = new();
    }
}