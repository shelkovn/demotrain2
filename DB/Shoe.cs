using System;
using System.Collections.Generic;

namespace lab9.DB;

public partial class Shoe
{
    public int Id { get; set; }

    public int ModelId { get; set; }

    public int SizeId { get; set; }

    public int AmountInStock { get; set; }

    public virtual ShoeModel Model { get; set; } = null!;

    public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();

    public virtual ShoeSize Size { get; set; } = null!;
}
