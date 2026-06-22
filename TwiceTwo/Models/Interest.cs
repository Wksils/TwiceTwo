using System;
using System.Collections.Generic;

namespace TwiceTwo.Models;

public partial class Interest
{
    public int InterestId { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<Activity> Activities { get; set; } = new List<Activity>();

    public virtual ICollection<User> Users { get; set; } = new List<User>();
}
