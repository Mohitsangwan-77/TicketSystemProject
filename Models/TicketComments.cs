using System;
using System.Collections.Generic;

namespace TicketSystem.Models;

public partial class TicketComments
{
    public int Id { get; set; }

    public int TicketId { get; set; }

    public string CommentText { get; set; } = null!;

    public string CreatedByUserId { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    public virtual ApplicationUser CreatedByUser { get; set; } = null!;
}
