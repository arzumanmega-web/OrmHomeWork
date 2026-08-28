using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace OrmHomeWork.Models;

public partial class AirlaneContext : DbContext
{
    public AirlaneContext()
    {
    }

    public AirlaneContext(DbContextOptions<AirlaneContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Airplane> Airplanes { get; set; }

    public virtual DbSet<City> Cities { get; set; }

    public virtual DbSet<Pilot> Pilots { get; set; }

    public virtual DbSet<Purchase> Purchases { get; set; }

    public virtual DbSet<Schedule> Schedules { get; set; }

    public virtual DbSet<Ticket> Tickets { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=localhost;Database=Airlane;Trusted_Connection=True;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Airplane>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Airplane__3214EC07C0D68EAD");

            entity.HasIndex(e => e.Name, "UQ__Airplane__737584F622BBA994").IsUnique();

            entity.Property(e => e.Name).HasMaxLength(50);
        });

        modelBuilder.Entity<City>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Cities__3214EC07319A6562");

            entity.HasIndex(e => e.Name, "UQ__Cities__737584F6F72BDD2B").IsUnique();

            entity.Property(e => e.Name).HasMaxLength(50);
        });

        modelBuilder.Entity<Pilot>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Pilots__3214EC0757332499");

            entity.Property(e => e.Name).HasMaxLength(50);
            entity.Property(e => e.Surname).HasMaxLength(50);
        });

        modelBuilder.Entity<Purchase>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Purchase__3214EC079062442C");

            entity.HasOne(d => d.Ticket).WithMany(p => p.Purchases)
                .HasForeignKey(d => d.TicketId)
                .HasConstraintName("FK__Purchases__Ticke__5FB337D6");
        });

        modelBuilder.Entity<Schedule>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Schedule__3214EC07331B9EF9");

            entity.Property(e => e.FlyTime).HasColumnType("datetime");
        });

        modelBuilder.Entity<Ticket>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Tickets__3214EC071597E4AB");

            entity.HasOne(d => d.Airplane).WithMany(p => p.Tickets)
                .HasForeignKey(d => d.AirplaneId)
                .HasConstraintName("FK__Tickets__Airplan__5AEE82B9");

            entity.HasOne(d => d.City).WithMany(p => p.Tickets)
                .HasForeignKey(d => d.CityId)
                .HasConstraintName("FK__Tickets__CityId__59FA5E80");

            entity.HasOne(d => d.Pilot).WithMany(p => p.Tickets)
                .HasForeignKey(d => d.PilotId)
                .HasConstraintName("FK__Tickets__PilotId__5BE2A6F2");

            entity.HasOne(d => d.Schedule).WithMany(p => p.Tickets)
                .HasForeignKey(d => d.ScheduleId)
                .HasConstraintName("FK__Tickets__Schedul__5CD6CB2B");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
