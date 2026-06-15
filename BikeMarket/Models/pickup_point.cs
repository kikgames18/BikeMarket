using System;
using System.Collections.Generic;

namespace BikeMarket.Models;

public partial class pickup_point
{
    public int id { get; set; }

    public string? address { get; set; }

    public virtual ICollection<order> orders { get; set; } = new List<order>();
}
