using System;
using System.Collections.Generic;

namespace BikeMarket.Models;

public partial class order
{
    public int id { get; set; }

    public int? order_number { get; set; }

    public DateOnly? order_date { get; set; }

    public DateOnly? delivery_date { get; set; }

    public int? pickup_point_id { get; set; }

    public int? user_id { get; set; }

    public int? pickup_code { get; set; }

    public string? order_status { get; set; }

    public virtual ICollection<order_item> order_items { get; set; } = new List<order_item>();

    public virtual pickup_point? pickup_point { get; set; }

    public virtual user? user { get; set; }
}
