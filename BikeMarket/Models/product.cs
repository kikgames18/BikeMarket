using System;
using System.Collections.Generic;

namespace BikeMarket.Models;

public partial class product
{
    public int id { get; set; }

    public string article { get; set; } = null!;

    public string? product_name { get; set; }

    public string? unit { get; set; }

    public int? price { get; set; }

    public string? supplier { get; set; }

    public string? manufacturer { get; set; }

    public string? product_type { get; set; }

    public int? current_discount { get; set; }

    public int? quantity_in_stock { get; set; }

    public string? product_description { get; set; }

    public string? product_photo_name { get; set; }

    public virtual ICollection<order_item> order_items { get; set; } = new List<order_item>();
}
