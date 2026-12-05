using System;
using System.Collections.Generic;

namespace lab9.DB;

public partial class Manufacturer
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<ShoeModel> ShoeModels { get; set; } = new List<ShoeModel>();
}
