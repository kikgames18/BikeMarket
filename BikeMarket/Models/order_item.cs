using System;
using System.Collections.Generic;

namespace BikeMarket.Models;

public partial class order_item
{
    public int id { get; set; }

    public int? order_id { get; set; }

    public string? product_article { get; set; }

    public int? quantity { get; set; }

    public virtual order? order { get; set; }

    public virtual product? product_articleNavigation { get; set; }
}
