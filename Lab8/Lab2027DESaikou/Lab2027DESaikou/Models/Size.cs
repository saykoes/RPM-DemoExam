using System;
using System.Collections.Generic;

namespace Lab2027DESaikou.Models;

public partial class Size
{
    public int PkId { get; set; }

    public double Size1 { get; set; }

    public virtual ICollection<ProductStock> ProductStocks { get; set; } = new List<ProductStock>();
}
