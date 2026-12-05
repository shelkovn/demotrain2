using System;
using System.Collections.Generic;

namespace lab9.DB;

public partial class ShoeSize
{
    public int Id { get; set; }

    public double Size { get; set; }

    public virtual ICollection<Shoe> Shoes { get; set; } = new List<Shoe>();
}
