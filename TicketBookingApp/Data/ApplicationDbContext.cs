using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace TicketBookingApp.Data
{
    public class ApplicationDbContext(DbContextOptions options) : IdentityDbContext<ApplicationUser>(options)
    {
        public virtual DbSet<Event> Events { get; set; }
        public virtual DbSet<Ticket> Tickets { get; set; }
        public virtual DbSet<Booking> Bookings { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Event>().HasData(
                new() { Id = 1, Title = "Концерт «Симфония рока»", Description = "Живой оркестр и рок-хиты в одном вечере.", Venue = "КЗ «Октябрьский»", Category = "Концерт", StartsAt = new DateTime(2026, 12, 20, 19, 0, 0), Price = 2500m, TotalSeats = 6 },
                new() { Id = 2, Title = "Спектакль «Вишнёвый сад»", Description = "Классическая постановка по Чехову.", Venue = "Драмтеатр", Category = "Театр", StartsAt = new DateTime(2026, 12, 27, 18, 30, 0), Price = 1800m, TotalSeats = 6 },
                new() { Id = 3, Title = "Стендап-вечер", Description = "Открытый микрофон и лучшие комики города.", Venue = "Клуб «Атмосфера»", Category = "Стендап", StartsAt = new DateTime(2027, 1, 10, 20, 0, 0), Price = 3200m, TotalSeats = 6 }
            );

            var prices = new[] { 2500m, 1800m, 3200m };
            var tickets = new List<Ticket>();
            int id = 1;
            for (int ev = 1; ev <= 3; ev++)
                for (int s = 1; s <= 6; s++)
                    tickets.Add(new()
                    {
                        Id = id++,
                        EventId = ev,
                        SeatNumber = $"Ряд {(s - 1) / 3 + 1}, место {(s - 1) % 3 + 1}",
                        Price = prices[ev - 1],
                        Status = TicketStatus.Available
                    });
            builder.Entity<Ticket>().HasData(tickets);
        }
    }
}