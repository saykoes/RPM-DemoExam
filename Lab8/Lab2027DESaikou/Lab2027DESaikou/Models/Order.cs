using System;
using System.Collections.Generic;

namespace Lab2027DESaikou.Models;

public partial class Order
{
    public int PkId { get; set; }

    public DateTime Date { get; set; }

    public int FkUserId { get; set; }

    public virtual User FkUser { get; set; } = null!;

    public virtual ICollection<OrderProduct> OrderProducts { get; set; } = new List<OrderProduct>();
}
