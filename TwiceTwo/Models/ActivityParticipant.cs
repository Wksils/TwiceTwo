using System;
using System.Collections.Generic;

namespace TwiceTwo.Models;

public partial class ActivityParticipant
{
    public int ActivityId { get; set; }

    public int UserId { get; set; }

    public DateTime JoinedAt { get; set; }

    public virtual Activity Activity { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
