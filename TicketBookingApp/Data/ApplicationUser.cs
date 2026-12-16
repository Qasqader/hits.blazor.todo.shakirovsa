using Microsoft.AspNetCore.Identity;

namespace TicketBookingApp.Data
{
    public class ApplicationUser : IdentityUser
    {
        public string? FullName { get; set; }
    }
}