using System;
using System.Collections.Generic;

namespace TicketSystem.Models;

public partial class Tickets
{
    public int Id { get; set; }

    public string TicketNo { get; set; } = null!;

    public string Title { get; set; } = null!;

    public string Description { get; set; } = null!;

    public int CategoryId { get; set; }

    public string Priority { get; set; } = null!;

    public string Status { get; set; } = null!;

    public Guid CreatedByUserId { get; set; }

    public Guid AssignedToAgentId { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdateAt { get; set; }

    public virtual ICollection<TicketStatusHistory> TicketStatusHistory { get; set; } = new List<TicketStatusHistory>();
}
