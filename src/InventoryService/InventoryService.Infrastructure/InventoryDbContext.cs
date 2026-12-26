using InventoryService.Domain;
using Microsoft.EntityFrameworkCore;

namespace InventoryService.Infrastructure;

public sealed class InventoryDbContext : DbContext
{
    public InventoryDbContext(DbContextOptions<InventoryDbContext> options) : base(options) { }

    public DbSet<InventoryItem> InventoryItems => Set<InventoryItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<InventoryItem>(builder =>
        {
            builder.ToTable("inventory_items");
            builder.HasKey(item => item.ProductId);
            builder.Property(item => item.AvailableQuantity).IsRequired();
            builder.Property(item => item.ReservedQuantity).IsRequired();
            builder.Property(item => item.UpdatedAt).IsRequired();

            builder.ToTable(table => table.HasCheckConstraint(
                "CK_inventory_items_quantities",
                "\"AvailableQuantity\" >= 0 AND \"ReservedQuantity\" >= 0"));
        });
    }
}
