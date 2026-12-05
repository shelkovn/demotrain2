using System;
using System.Collections.Generic;

namespace lab9.DB;

public partial class OrderItem
{
    public int Id { get; set; }

    public int OrderId { get; set; }

    public int ShoesId { get; set; }

    public int Amount { get; set; }

    public double Price { get; set; }

    public virtual Order Order { get; set; } = null!;

    public virtual Shoe Shoes { get; set; } = null!;
}
