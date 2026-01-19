using Microsoft.EntityFrameworkCore;
using MiniErp.Domain.Inventory;

namespace MiniErp.Infra.Db;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) {}

    public DbSet<InventoryBalance> InventoryBalances => Set<InventoryBalance>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<InventoryBalance>(e =>
        {
            // MAPS: IDX1_ZAI(COM08,Z03,Z01,Z02,Z031) + Z011 を含める（あなたのキー定義に合わせる）
            e.HasKey(x => new
            {
                x.SiteCode,
                x.WarehouseCode,
                x.SubCode,
                x.ItemCode,
                x.LocationType,
                x.LotNo
            });

            e.Property(x => x.SiteCode).HasMaxLength(10).IsRequired();
            e.Property(x => x.WarehouseCode).HasMaxLength(10).IsRequired();
            e.Property(x => x.SubCode).HasMaxLength(10).IsRequired();
            e.Property(x => x.ItemCode).HasMaxLength(25).IsRequired();
            e.Property(x => x.LotNo).HasMaxLength(25).IsRequired();

            // decimal 精度（MAPSの S9(12)V999 相当）
            e.Property(x => x.PrevMonthQty).HasPrecision(15, 3);
            e.Property(x => x.InQtyThisMonth).HasPrecision(15, 3);
            e.Property(x => x.OutQtyThisMonth).HasPrecision(15, 3);
            e.Property(x => x.CurrentQty).HasPrecision(15, 3);
            e.Property(x => x.AllocatableQty).HasPrecision(15, 3);

            e.Property(x => x.CertificateNo).HasMaxLength(10);

            // 監査カラム
            e.Property(x => x.CreatedBy).HasMaxLength(20);
            e.Property(x => x.CreatedApp).HasMaxLength(20);
            e.Property(x => x.UpdatedBy).HasMaxLength(20);
            e.Property(x => x.UpdatedApp).HasMaxLength(20);
        });
    }
}
