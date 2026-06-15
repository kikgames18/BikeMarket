using System;
using System.Collections.Generic;

namespace BikeMarket.Models;

public partial class user
{
    public int id { get; set; }

    public string? user_name { get; set; }

    public string? role { get; set; }

    public string? login { get; set; }

    public string? password { get; set; }

    public virtual ICollection<order> orders { get; set; } = new List<order>();
}
