using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace TwiceTwo.Models;

public partial class Interest
{
    public int InterestId { get; set; }

    public string Name { get; set; } = null!;
    [JsonIgnore]
    public virtual ICollection<Activity> Activities { get; set; } = new List<Activity>();
    [JsonIgnore]
    public virtual ICollection<User> Users { get; set; } = new List<User>();
}
