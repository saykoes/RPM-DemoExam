using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Lab2027DESaikou.Models;

public partial class Lab8ShopSaikouContext : DbContext
{
    public Lab8ShopSaikouContext()
    {
    }

    public Lab8ShopSaikouContext(DbContextOptions<Lab8ShopSaikouContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Category> Categories { get; set; }

    public virtual DbSet<Manufacturer> Manufacturers { get; set; }

    public virtual DbSet<Order> Orders { get; set; }

    public virtual DbSet<OrderProduct> OrderProducts { get; set; }

    public virtual DbSet<Product> Products { get; set; }

    public virtual DbSet<ProductStock> ProductStocks { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<Size> Sizes { get; set; }

    public virtual DbSet<Subcategory> Subcategories { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Data Source=37.192.73.171;Initial Catalog=Lab8_Shop_Saikou;User ID=sa;Password=windows10!;Trust Server Certificate=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Category>(entity =>
        {
            entity.HasKey(e => e.PkId).HasName("PK__Categori__F4A24B222AB8E87D");

            entity.HasIndex(e => e.CategoryName, "UQ__Categori__8517B2E0B242551E").IsUnique();

            entity.Property(e => e.PkId)
                .ValueGeneratedNever()
                .HasColumnName("PK_Id");
            entity.Property(e => e.CategoryName).HasMaxLength(255);
        });

        modelBuilder.Entity<Manufacturer>(entity =>
        {
            entity.HasKey(e => e.PkId).HasName("PK__Manufact__F4A24B22EC378B02");

            entity.HasIndex(e => e.ManufacturerName, "UQ__Manufact__3B9CDE2E69E5365D").IsUnique();

            entity.Property(e => e.PkId)
                .ValueGeneratedNever()
                .HasColumnName("PK_Id");
            entity.Property(e => e.ManufacturerName).HasMaxLength(255);
        });

        modelBuilder.Entity<Order>(entity =>
        {
            entity.HasKey(e => e.PkId).HasName("PK__Orders__C3905BCF329BE5B6");

            entity.Property(e => e.PkId)
                .ValueGeneratedNever()
                .HasColumnName("PK_Id");
            entity.Property(e => e.Date).HasColumnType("datetime");
            entity.Property(e => e.FkUserId).HasColumnName("FK_UserId");

            entity.HasOne(d => d.FkUser).WithMany(p => p.Orders)
                .HasForeignKey(d => d.FkUserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Orders__FK_UserI__5441852A");
        });

        modelBuilder.Entity<OrderProduct>(entity =>
        {
            entity.HasKey(e => new { e.FkOrderId, e.FkProductStockId }).HasName("PK__OrderPro__48C7BA64AE63A877");

            entity.Property(e => e.FkOrderId).HasColumnName("FK_OrderId");
            entity.Property(e => e.FkProductStockId).HasColumnName("FK_ProductStockId");

            entity.HasOne(d => d.FkOrder).WithMany(p => p.OrderProducts)
                .HasForeignKey(d => d.FkOrderId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__OrderProd__FK_Or__6477ECF3");

            entity.HasOne(d => d.FkProductStock).WithMany(p => p.OrderProducts)
                .HasForeignKey(d => d.FkProductStockId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__OrderProd__FK_Pr__656C112C");
        });

        modelBuilder.Entity<Product>(entity =>
        {
            entity.HasKey(e => e.PkId).HasName("PK__Products__F4A24B22CF1C4E21");

            entity.Property(e => e.PkId)
                .ValueGeneratedNever()
                .HasColumnName("PK_Id");
            entity.Property(e => e.Description).HasMaxLength(255);
            entity.Property(e => e.FkCategoryId).HasColumnName("FK_CategoryId");
            entity.Property(e => e.FkManufacturerId).HasColumnName("FK_ManufacturerId");
            entity.Property(e => e.FkSubcategoryId).HasColumnName("FK_SubcategoryId");
            entity.Property(e => e.Image).HasMaxLength(255);
            entity.Property(e => e.Materials).HasMaxLength(255);
            entity.Property(e => e.ProductName).HasMaxLength(255);

            entity.HasOne(d => d.FkCategory).WithMany(p => p.Products)
                .HasForeignKey(d => d.FkCategoryId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Products__FK_Cat__4BAC3F29");

            entity.HasOne(d => d.FkManufacturer).WithMany(p => p.Products)
                .HasForeignKey(d => d.FkManufacturerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Products__FK_Man__4D94879B");

            entity.HasOne(d => d.FkSubcategory).WithMany(p => p.Products)
                .HasForeignKey(d => d.FkSubcategoryId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Products__FK_Sub__4CA06362");
        });

        modelBuilder.Entity<ProductStock>(entity =>
        {
            entity.HasKey(e => e.PkId).HasName("PK__ProductS__F4A24B2227910EE9");

            entity.ToTable("ProductStock");

            entity.Property(e => e.PkId)
                .ValueGeneratedNever()
                .HasColumnName("PK_Id");
            entity.Property(e => e.FkProductId).HasColumnName("FK_ProductId");
            entity.Property(e => e.FkSizeId).HasColumnName("FK_SizeId");

            entity.HasOne(d => d.FkProduct).WithMany(p => p.ProductStocks)
                .HasForeignKey(d => d.FkProductId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__ProductSt__FK_Pr__5070F446");

            entity.HasOne(d => d.FkSize).WithMany(p => p.ProductStocks)
                .HasForeignKey(d => d.FkSizeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__ProductSt__FK_Si__5165187F");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.PkId).HasName("PK__Roles__F4A24B22E7CC56AC");

            entity.HasIndex(e => e.RoleName, "UQ__Roles__8A2B616052C9AF98").IsUnique();

            entity.Property(e => e.PkId)
                .ValueGeneratedNever()
                .HasColumnName("PK_Id");
            entity.Property(e => e.RoleName).HasMaxLength(255);
        });

        modelBuilder.Entity<Size>(entity =>
        {
            entity.HasKey(e => e.PkId).HasName("PK__Sizes__F4A24B2203D9C22D");

            entity.HasIndex(e => e.Size1, "UQ__Sizes__A3250D064B4AD288").IsUnique();

            entity.Property(e => e.PkId)
                .ValueGeneratedNever()
                .HasColumnName("PK_Id");
            entity.Property(e => e.Size1).HasColumnName("Size");
        });

        modelBuilder.Entity<Subcategory>(entity =>
        {
            entity.HasKey(e => e.PkId).HasName("PK__Subcateg__F4A24B22729A51C2");

            entity.HasIndex(e => e.SubcategoryName, "UQ__Subcateg__9BAD5E87D6C1DF7C").IsUnique();

            entity.Property(e => e.PkId)
                .ValueGeneratedNever()
                .HasColumnName("PK_Id");
            entity.Property(e => e.SubcategoryName).HasMaxLength(255);
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.PkId).HasName("PK__Users__F4A24B2200F2CE64");

            entity.Property(e => e.PkId)
                .ValueGeneratedNever()
                .HasColumnName("PK_Id");
            entity.Property(e => e.FkRoleId).HasColumnName("FK_RoleId");
            entity.Property(e => e.Login).HasMaxLength(255);
            entity.Property(e => e.Name).HasMaxLength(255);
            entity.Property(e => e.Patronim).HasMaxLength(255);
            entity.Property(e => e.Surname).HasMaxLength(255);

            entity.HasOne(d => d.FkRole).WithMany(p => p.Users)
                .HasForeignKey(d => d.FkRoleId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Users__FK_RoleId__3A81B327");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
