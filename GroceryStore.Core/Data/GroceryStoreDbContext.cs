using System;
using System.Collections.Generic;
using GroceryStore.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace GroceryStore.Core.Data;

public partial class GroceryStoreDbContext : DbContext
{
    public GroceryStoreDbContext()
    {
    }

    public GroceryStoreDbContext(DbContextOptions<GroceryStoreDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Category> Categories { get; set; }

    public virtual DbSet<Inventorybatch> Inventorybatches { get; set; }

    public virtual DbSet<Login> Logins { get; set; }

    public virtual DbSet<Order> Orders { get; set; }

    public virtual DbSet<Orderitem> Orderitems { get; set; }

    public virtual DbSet<Product> Products { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<Unit> Units { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseOracle("Data Source=(DESCRIPTION=(ADDRESS=(PROTOCOL=TCP)(HOST=localhost)(PORT=1521))(CONNECT_DATA=(SERVER=DEDICATED)(SERVICE_NAME=XEPDB1)));User Id=Grocery_Store;Password=12345678;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .HasDefaultSchema("GROCERY_STORE")
            .UseCollation("USING_NLS_COMP");

        modelBuilder.Entity<Category>(entity =>
        {
            entity.HasKey(e => e.CategoryId).HasName("SYS_C008347");

            entity.Property(e => e.CategoryId).ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<Inventorybatch>(entity =>
        {
            entity.HasKey(e => e.BatchId).HasName("SYS_C008367");

            entity.Property(e => e.BatchId).ValueGeneratedOnAdd();
            entity.Property(e => e.ReceivedAt).HasDefaultValueSql("SYSDATE ");

            entity.HasOne(d => d.Product).WithMany(p => p.Inventorybatches)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("SYS_C008368");
        });

        modelBuilder.Entity<Login>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("SYS_C008338");

            entity.Property(e => e.UserId).ValueGeneratedOnAdd();
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("SYSTIMESTAMP ");
            entity.Property(e => e.IsActive).HasDefaultValueSql("1 ");

            entity.HasOne(d => d.Role).WithMany(p => p.Logins)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("SYS_C008340");
        });

        modelBuilder.Entity<Order>(entity =>
        {
            entity.HasKey(e => e.OrderId).HasName("SYS_C008379");

            entity.Property(e => e.OrderId).ValueGeneratedOnAdd();
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("SYSTIMESTAMP ");
            entity.Property(e => e.PaymentMethod).HasDefaultValueSql("'COD' ");
            entity.Property(e => e.Status).HasDefaultValueSql("'PENDING' ");
            entity.Property(e => e.TotalAmount).HasDefaultValueSql("0 ");

            entity.HasOne(d => d.User).WithMany(p => p.Orders).HasConstraintName("SYS_C008380");
        });

        modelBuilder.Entity<Orderitem>(entity =>
        {
            entity.HasKey(e => e.OrderItemId).HasName("SYS_C008388");

            entity.Property(e => e.OrderItemId).ValueGeneratedOnAdd();

            entity.HasOne(d => d.Order).WithMany(p => p.Orderitems).HasConstraintName("SYS_C008389");

            entity.HasOne(d => d.Product).WithMany(p => p.Orderitems)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("SYS_C008390");
        });

        modelBuilder.Entity<Product>(entity =>
        {
            entity.HasKey(e => e.ProductId).HasName("SYS_C008358");

            entity.Property(e => e.ProductId).ValueGeneratedOnAdd();
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("SYSTIMESTAMP ");
            entity.Property(e => e.IsActive).HasDefaultValueSql("1 ");

            entity.HasOne(d => d.Category).WithMany(p => p.Products)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("SYS_C008359");

            entity.HasOne(d => d.Unit).WithMany(p => p.Products)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("SYS_C008360");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.RoleId).HasName("SYS_C008328");

            entity.Property(e => e.RoleId).ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<Unit>(entity =>
        {
            entity.HasKey(e => e.UnitId).HasName("SYS_C008343");

            entity.Property(e => e.UnitId).ValueGeneratedOnAdd();
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
