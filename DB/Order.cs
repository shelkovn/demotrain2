using System;
using System.Collections.Generic;

namespace lab9.DB;

public partial class Order
{
    public int Id { get; set; }

    public DateOnly Date { get; set; }

    public int UserId { get; set; }

    public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();

    public virtual User User { get; set; } = null!;
}
