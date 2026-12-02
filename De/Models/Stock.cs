using System;
using System.Collections.Generic;

namespace De.Models;

public partial class Stock
{
    public int Id { get; set; }

    public string TovarName { get; set; } = null!;

    public double Size { get; set; }

    public int Quantity { get; set; }

    public virtual Product TovarNameNavigation { get; set; } = null!;
}
