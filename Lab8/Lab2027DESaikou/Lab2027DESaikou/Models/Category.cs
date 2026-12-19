using System;
using System.Collections.Generic;

namespace Lab2027DESaikou.Models;

public partial class Category
{
    public int PkId { get; set; }

    public string CategoryName { get; set; } = null!;

    public virtual ICollection<Product> Products { get; set; } = new List<Product>();
}
