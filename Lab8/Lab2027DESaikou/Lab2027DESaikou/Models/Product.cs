using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace Lab2027DESaikou.Models;

public partial class Product
{
    public int PkId { get; set; }

    public int FkCategoryId { get; set; }

    public int FkSubcategoryId { get; set; }

    public string? Image { get; set; }

    public string ProductName { get; set; } = null!;

    public int FkManufacturerId { get; set; }

    public string? Description { get; set; }

    public string? Materials { get; set; }

    public double Price { get; set; }

    [NotMapped]
    public double FinalPrice
    {
        get
        {
            var lastMonth = DateTime.Today.AddMonths(-1);
            bool orderedLastMonth = ProductStocks.Any(ps =>
                ps.OrderProducts.Any(op =>
                    op.FkOrder != null &&
                    op.FkOrder.Date.Year == lastMonth.Year &&
                    op.FkOrder.Date.Month == lastMonth.Month));

            return orderedLastMonth ? Price : Price * 0.75;
        }
    }

    public virtual Category FkCategory { get; set; } = null!;

    public virtual Manufacturer FkManufacturer { get; set; } = null!;

    public virtual Subcategory FkSubcategory { get; set; } = null!;

    public virtual ICollection<ProductStock> ProductStocks { get; set; } = new List<ProductStock>();
}
