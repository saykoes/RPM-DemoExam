using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace Lab2027DESaikou.Models;

public partial class ProductStock
{
    public int PkId { get; set; }

    public int FkProductId { get; set; }

    public int FkSizeId { get; set; }

    public int? Quantity { get; set; }

    [NotMapped]
    public int? CurrentQuantity { get; set; }

    public virtual Product FkProduct { get; set; } = null!;

    public virtual Size FkSize { get; set; } = null!;

    public virtual ICollection<OrderProduct> OrderProducts { get; set; } = new List<OrderProduct>();
}
