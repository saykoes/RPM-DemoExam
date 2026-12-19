using System;
using System.Collections.Generic;

namespace Lab2027DESaikou.Models;

public partial class OrderProduct
{
    public int FkOrderId { get; set; }

    public int FkProductStockId { get; set; }

    public int OrderQuantity { get; set; }

    public double FinalProductPrice { get; set; }

    public virtual Order FkOrder { get; set; } = null!;

    public virtual ProductStock FkProductStock { get; set; } = null!;
}
