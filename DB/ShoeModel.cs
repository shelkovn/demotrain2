using System;
using System.Collections.Generic;

namespace lab9.DB;

public partial class ShoeModel
{
    public int Id { get; set; }

    public int CategoryId { get; set; }

    public int SubcategoryId { get; set; }

    public string ImagePath { get; set; } = null!;

    public string Name { get; set; } = null!;

    public int ManufacturerId { get; set; }

    public string Description { get; set; } = null!;

    public string Material { get; set; } = null!;

    public double Price { get; set; }

    public virtual Category Category { get; set; } = null!;

    public virtual Manufacturer Manufacturer { get; set; } = null!;

    public virtual ICollection<Shoe> Shoes { get; set; } = new List<Shoe>();

    public virtual Subcategory Subcategory { get; set; } = null!;
}
