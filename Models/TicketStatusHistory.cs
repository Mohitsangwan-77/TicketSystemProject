using System;
using System.Collections.Generic;
using TicketSystem.Models;

namespace TicketSystem.Models;

public partial class TicketStatusHistory
{
    public int Id { get; set; }

    public int TicketId { get; set; }

    public DateTime OldStatus { get; set; }

    public string NewStatus { get; set; } = null!;

    public string ChangeByUserId { get; set; } = null!;

    public DateTime ChangeAt { get; set; }

    public virtual ApplicationUser ChangeByUser { get; set; } = null!;

    public virtual Tickets Ticket { get; set; } = null!;
}
