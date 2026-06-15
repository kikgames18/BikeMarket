using System;
using System.Collections.Generic;
using BikeMarket.Models;
using Microsoft.EntityFrameworkCore;

namespace BikeMarket.Data;

public partial class BikeMarketDbContext : DbContext
{
    public BikeMarketDbContext(DbContextOptions<BikeMarketDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<order> orders { get; set; }

    public virtual DbSet<order_item> order_items { get; set; }

    public virtual DbSet<pickup_point> pickup_points { get; set; }

    public virtual DbSet<product> products { get; set; }

    public virtual DbSet<user> users { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<order>(entity =>
        {
            entity.HasKey(e => e.id).HasName("orders_pkey");

            entity.HasIndex(e => e.pickup_code, "orders_pickup_code_key").IsUnique();

            entity.Property(e => e.order_status).HasMaxLength(50);

            entity.HasOne(d => d.pickup_point).WithMany(p => p.orders)
                .HasForeignKey(d => d.pickup_point_id)
                .HasConstraintName("orders_pickup_point_id_fkey");

            entity.HasOne(d => d.user).WithMany(p => p.orders)
                .HasForeignKey(d => d.user_id)
                .HasConstraintName("orders_user_id_fkey");
        });

        modelBuilder.Entity<order_item>(entity =>
        {
            entity.HasKey(e => e.id).HasName("order_items_pkey");

            entity.Property(e => e.product_article).HasMaxLength(100);

            entity.HasOne(d => d.order).WithMany(p => p.order_items)
                .HasForeignKey(d => d.order_id)
                .HasConstraintName("order_items_order_id_fkey");

            entity.HasOne(d => d.product_articleNavigation).WithMany(p => p.order_items)
                .HasPrincipalKey(p => p.article)
                .HasForeignKey(d => d.product_article)
                .HasConstraintName("order_items_product_article_fkey");
        });

        modelBuilder.Entity<pickup_point>(entity =>
        {
            entity.HasKey(e => e.id).HasName("pickup_points_pkey");

            entity.HasIndex(e => e.address, "pickup_points_address_key").IsUnique();

            entity.Property(e => e.address).HasMaxLength(100);
        });

        modelBuilder.Entity<product>(entity =>
        {
            entity.HasKey(e => e.id).HasName("products_pkey");

            entity.HasIndex(e => e.article, "products_article_key").IsUnique();

            entity.Property(e => e.article).HasMaxLength(100);
            entity.Property(e => e.manufacturer).HasMaxLength(100);
            entity.Property(e => e.product_name).HasMaxLength(100);
            entity.Property(e => e.product_photo_name).HasMaxLength(100);
            entity.Property(e => e.product_type).HasMaxLength(100);
            entity.Property(e => e.supplier).HasMaxLength(100);
            entity.Property(e => e.unit).HasMaxLength(100);
        });

        modelBuilder.Entity<user>(entity =>
        {
            entity.HasKey(e => e.id).HasName("users_pkey");

            entity.HasIndex(e => e.login, "users_login_key").IsUnique();

            entity.HasIndex(e => e.user_name, "users_user_name_key").IsUnique();

            entity.Property(e => e.login).HasMaxLength(100);
            entity.Property(e => e.password).HasMaxLength(100);
            entity.Property(e => e.role).HasMaxLength(100);
            entity.Property(e => e.user_name).HasMaxLength(100);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
