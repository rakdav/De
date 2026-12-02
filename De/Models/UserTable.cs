using System;
using System.Collections.Generic;

namespace De.Models;

public partial class UserTable
{
    public string Login { get; set; } = null!;

    public string FisstName { get; set; } = null!;

    public string LastName { get; set; } = null!;

    public string? MidlleName { get; set; }

    public string Role { get; set; } = null!;

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
}
