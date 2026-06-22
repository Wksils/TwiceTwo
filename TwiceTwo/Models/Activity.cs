using System;
using System.Collections.Generic;

namespace TwiceTwo.Models;

public partial class Activity
{
    public int ActivityId { get; set; }

    public string Title { get; set; } = null!;

    public string? Description { get; set; }

    public string? About { get; set; }

    public int OrganizerId { get; set; }

    public DateTime StartDate { get; set; }

    public string? Location { get; set; }

    public int? MaxParticipants { get; set; }

    public byte? AgeRestriction { get; set; }

    public string? ImageUrl { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual ICollection<ActivityParticipant> ActivityParticipants { get; set; } = new List<ActivityParticipant>();

    public virtual User Organizer { get; set; } = null!;

    public virtual ICollection<Interest> Interests { get; set; } = new List<Interest>();
}
