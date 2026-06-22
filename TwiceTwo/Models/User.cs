using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace TwiceTwo.Models;

public partial class User
{
    public int UserId { get; set; }

    public string Username { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string PasswordHash { get; set; } = null!;

    public string FirstName { get; set; } = null!;

    public byte? Age { get; set; }

    public string? Gender { get; set; }

    public string? PhoneNumber { get; set; }

    public string? City { get; set; }

    public bool HasSubscription { get; set; }

    public DateTime CreatedAt { get; set; }

    public bool IsActive { get; set; }
    [JsonIgnore]
    public virtual ICollection<Activity> Activities { get; set; } = new List<Activity>();
    [JsonIgnore]
    public virtual ICollection<Interest> Interests { get; set; } = new List<Interest>();
}
