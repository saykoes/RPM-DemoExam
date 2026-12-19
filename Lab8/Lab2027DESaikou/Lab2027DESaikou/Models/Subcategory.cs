using System;
using System.Collections.Generic;

namespace Lab2027DESaikou.Models;

public partial class Subcategory
{
    public int PkId { get; set; }

    public string SubcategoryName { get; set; } = null!;

    public virtual ICollection<Product> Products { get; set; } = new List<Product>();
}
