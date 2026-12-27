using LagerGate.Core;
using Microsoft.EntityFrameworkCore;

namespace LagerGate.Infrastructure.Persistence;

public class LagerGateDbContext(DbContextOptions<LagerGateDbContext> options) : DbContext(options)
{
    public DbSet<Item> Items => Set<Item>();
    public DbSet<Bin> Bins => Set<Bin>();
    public DbSet<StockBalance> StockBalances => Set<StockBalance>();
    public DbSet<StockMovement> StockMovements => Set<StockMovement>();
    public DbSet<InboundOrder> InboundOrders => Set<InboundOrder>();
    public DbSet<InboundOrderLine> InboundOrderLines => Set<InboundOrderLine>();
    public DbSet<PickOrder> PickOrders => Set<PickOrder>();
    public DbSet<PickOrderLine> PickOrderLines => Set<PickOrderLine>();
    public DbSet<ImportJob> ImportJobs => Set<ImportJob>();
    public DbSet<ImportJobError> ImportJobErrors => Set<ImportJobError>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // EF Core's SQLite provider stores decimal values as TEXT. That keeps decimal arithmetic
        // exact after materialization, but SQL-side SUM/ORDER BY/comparisons need explicit care.
        // Enums are stored as strings so ledger rows remain readable and survive member reordering.

        modelBuilder.Entity<Item>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Sku).HasMaxLength(64).IsRequired();
            entity.Property(x => x.Description).HasMaxLength(256).IsRequired();
            entity.HasIndex(x => x.Sku).IsUnique();
        });

        modelBuilder.Entity<Bin>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Code).HasMaxLength(64).IsRequired();
            entity.Property(x => x.Zone).HasConversion<string>().HasMaxLength(32).IsRequired();
            entity.HasIndex(x => x.Code).IsUnique();
        });

        modelBuilder.Entity<StockBalance>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.LotNumber).HasMaxLength(64).IsRequired();
            entity.Property(x => x.Version).IsConcurrencyToken();
            entity.HasIndex(x => new { x.BinId, x.ItemId, x.LotNumber }).IsUnique();
            entity.HasOne(x => x.Bin)
                .WithMany()
                .HasForeignKey(x => x.BinId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(x => x.Item)
                .WithMany()
                .HasForeignKey(x => x.ItemId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<StockMovement>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.MovementType).HasConversion<string>().HasMaxLength(32).IsRequired();
            entity.Property(x => x.LotNumber).HasMaxLength(64).IsRequired();
            entity.Property(x => x.ReferenceDoc).HasMaxLength(64).IsRequired();
            entity.Property(x => x.StationId).HasMaxLength(64).IsRequired();
            entity.Property(x => x.ReasonCode).HasMaxLength(64).IsRequired();
            // Never cascade-delete ledger history when master data is removed.
            entity.HasOne(x => x.Item)
                .WithMany()
                .HasForeignKey(x => x.ItemId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(x => x.FromBin)
                .WithMany()
                .HasForeignKey(x => x.FromBinId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(x => x.ToBin)
                .WithMany()
                .HasForeignKey(x => x.ToBinId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<InboundOrder>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.AsnNumber).HasMaxLength(64).IsRequired();
            entity.Property(x => x.IdempotencyKey).HasMaxLength(128).IsRequired();
            entity.Property(x => x.Status).HasConversion<string>().HasMaxLength(32).IsRequired();
            entity.HasIndex(x => x.AsnNumber).IsUnique();
            entity.HasIndex(x => x.IdempotencyKey).IsUnique();
        });

        modelBuilder.Entity<InboundOrderLine>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.LotNumber).HasMaxLength(64).IsRequired();
            entity.HasOne(x => x.InboundOrder)
                .WithMany(x => x.Lines)
                .HasForeignKey(x => x.InboundOrderId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(x => x.Item)
                .WithMany()
                .HasForeignKey(x => x.ItemId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<PickOrder>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.OrderNumber).HasMaxLength(64).IsRequired();
            entity.Property(x => x.IdempotencyKey).HasMaxLength(128).IsRequired();
            entity.Property(x => x.Status).HasConversion<string>().HasMaxLength(32).IsRequired();
            entity.HasIndex(x => x.OrderNumber).IsUnique();
            entity.HasIndex(x => x.IdempotencyKey).IsUnique();
        });

        modelBuilder.Entity<PickOrderLine>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.LotNumber).HasMaxLength(64).IsRequired();
            entity.HasOne(x => x.PickOrder)
                .WithMany(x => x.Lines)
                .HasForeignKey(x => x.PickOrderId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(x => x.Item)
                .WithMany()
                .HasForeignKey(x => x.ItemId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<ImportJob>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.SourceName).HasMaxLength(128).IsRequired();
            entity.Property(x => x.PayloadHash).HasMaxLength(128).IsRequired();
            entity.Property(x => x.Status).HasConversion<string>().HasMaxLength(32).IsRequired();
        });

        modelBuilder.Entity<ImportJobError>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.ErrorCode).HasMaxLength(32).IsRequired();
            entity.Property(x => x.RawLine).IsRequired();
            entity.Property(x => x.Message).IsRequired();
            entity.HasOne(x => x.ImportJob)
                .WithMany(x => x.Errors)
                .HasForeignKey(x => x.ImportJobId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
