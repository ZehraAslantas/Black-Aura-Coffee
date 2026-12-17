using BlackAuraCoffee.Api.Entities;
using Microsoft.EntityFrameworkCore;

namespace BlackAuraCoffee.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<PasswordResetToken> PasswordResetTokens => Set<PasswordResetToken>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<ProductSize> ProductSizes => Set<ProductSize>();
    public DbSet<Option> Options => Set<Option>();
    public DbSet<ProductOption> ProductOptions => Set<ProductOption>();
    public DbSet<CartItem> CartItems => Set<CartItem>();
    public DbSet<CartItemOption> CartItemOptions => Set<CartItemOption>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();
    public DbSet<OrderItemOption> OrderItemOptions => Set<OrderItemOption>();
    public DbSet<Payment> Payments => Set<Payment>();
    public DbSet<AssistantUsage> AssistantUsages => Set<AssistantUsage>();

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        configurationBuilder.Properties<decimal>().HavePrecision(10, 2);
        configurationBuilder.Properties<DateTime>().HaveConversion<UtcDateTimeConverter>();
        configurationBuilder.Properties<DateTime?>().HaveConversion<UtcDateTimeConverter>();
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>(e =>
        {
            e.HasIndex(u => u.Email).IsUnique();
            e.HasIndex(u => u.Phone).IsUnique();
            e.Property(u => u.Role).HasConversion<string>().HasMaxLength(20);
        });

        modelBuilder.Entity<ProductOption>().HasKey(po => new { po.ProductId, po.OptionId });
        modelBuilder.Entity<CartItemOption>().HasKey(co => new { co.CartItemId, co.OptionId });

        modelBuilder.Entity<Order>(e =>
        {
            e.HasIndex(o => o.OrderNumber).IsUnique();
            e.Property(o => o.Status).HasConversion<string>().HasMaxLength(20);

            e.HasOne(o => o.User).WithMany(u => u.Orders)
                .HasForeignKey(o => o.UserId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(o => o.PreparedByUser).WithMany()
                .HasForeignKey(o => o.PreparedByUserId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(o => o.CancelledByUser).WithMany()
                .HasForeignKey(o => o.CancelledByUserId).OnDelete(DeleteBehavior.Restrict);

            e.HasOne(o => o.Payment).WithOne(p => p.Order)
                .HasForeignKey<Payment>(p => p.OrderId);
        });

        modelBuilder.Entity<Payment>(e =>
        {
            e.HasIndex(p => p.IyzicoPaymentId).IsUnique();
            e.Property(p => p.Status).HasConversion<string>().HasMaxLength(20);
        });

        modelBuilder.Entity<OrderItem>()
            .HasOne(oi => oi.Product).WithMany()
            .HasForeignKey(oi => oi.ProductId).OnDelete(DeleteBehavior.SetNull);
    }
}