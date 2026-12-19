using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace Lab2027DESaikou.Models;

public partial class User
{
    public int PkId { get; set; }

    public string Surname { get; set; } = null!;

    public string Name { get; set; } = null!;

    public string? Patronim { get; set; }

    [NotMapped]
    public string FullName => string.Join(" ", new[] { Surname, Name, Patronim }
    .Where(s => !string.IsNullOrWhiteSpace(s)));

    public string Login { get; set; } = null!;

    public int FkRoleId { get; set; }

    public virtual Role FkRole { get; set; } = null!;

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
}
