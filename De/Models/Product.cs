using System;
using System.Collections.Generic;

namespace De.Models;

public partial class Product
{
    public string TovarName { get; set; } = null!;

    public string Image { get; set; } = null!;

    public string Facrory { get; set; } = null!;

    public string Description { get; set; } = null!;

    public string Compound { get; set; } = null!;

    public float Price { get; set; }

    public string Category { get; set; } = null!;

    public string Supcategory { get; set; } = null!;

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();

    public virtual ICollection<Stock> Stocks { get; set; } = new List<Stock>();
}
