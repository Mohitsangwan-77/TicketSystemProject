using Microsoft.AspNetCore.Identity;

namespace TicketSystem.Models
{
    public class ApplicationUser:IdentityUser
    {
        public string FullName { get; set; }
        public virtual ICollection<TicketComments> TicketComments { get; set; } = new List<TicketComments>();

        public virtual ICollection<TicketStatusHistory> TicketStatusHistory { get; set; } = new List<TicketStatusHistory>();
    }
}
