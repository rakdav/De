using System;
using System.Collections.Generic;

namespace De.Models;

public partial class Order
{
    public int Id { get; set; }

    public int Number { get; set; }

    public DateOnly DateOrder { get; set; }

    public string Login { get; set; } = null!;

    public string TovarName { get; set; } = null!;

    public double Size { get; set; }

    public int Quantity { get; set; }

    public double Price { get; set; }

    public virtual UserTable LoginNavigation { get; set; } = null!;

    public virtual Product TovarNameNavigation { get; set; } = null!;
}
