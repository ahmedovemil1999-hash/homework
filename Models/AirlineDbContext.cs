using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace ConsoleApp25.Models;

public partial class AirlineDbContext : DbContext
{
    public AirlineDbContext()
    {
    }

    public AirlineDbContext(DbContextOptions<AirlineDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Airplane> Airplanes { get; set; }

    public virtual DbSet<City> Cities { get; set; }

    public virtual DbSet<Pilot> Pilots { get; set; }

    public virtual DbSet<Schedule> Schedules { get; set; }

    public virtual DbSet<Ticket> Tickets { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Data Source=DESKTOP-9EAU3BB\\SQLEXPRESS ;Initial Catalog=AirlineDB;Integrated Security=True;TrustServerCertificate=True;Encrypt=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Airplane>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Airplane__3214EC077F2EEAFB");

            entity.Property(e => e.ModelName).HasMaxLength(50);
        });

        modelBuilder.Entity<City>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Cities__3214EC07D0BFF516");

            entity.Property(e => e.Name).HasMaxLength(50);
        });

        modelBuilder.Entity<Pilot>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Pilots__3214EC0775FB9878");

            entity.HasIndex(e => e.LicenseNo, "UQ__Pilots__72D7E870807EBFE6").IsUnique();

            entity.Property(e => e.FullName).HasMaxLength(100);
            entity.Property(e => e.LicenseNo).HasMaxLength(20);
        });

        modelBuilder.Entity<Schedule>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Schedule__3214EC074F04FC94");

            entity.Property(e => e.FlightTime).HasColumnType("datetime");
            entity.Property(e => e.Price).HasColumnType("decimal(10, 2)");

            entity.HasOne(d => d.Pilot).WithMany(p => p.Schedules)
                .HasForeignKey(d => d.PilotId)
                .HasConstraintName("FK__Schedules__Pilot__534D60F1");

            entity.HasOne(d => d.Plane).WithMany(p => p.Schedules)
                .HasForeignKey(d => d.PlaneId)
                .HasConstraintName("FK__Schedules__Plane__52593CB8");

            entity.HasOne(d => d.ToCity).WithMany(p => p.Schedules)
                .HasForeignKey(d => d.ToCityId)
                .HasConstraintName("FK__Schedules__ToCit__5165187F");
        });

        modelBuilder.Entity<Ticket>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Tickets__3214EC0728C312D9");

            entity.Property(e => e.FinalPrice).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.PassengerName).HasMaxLength(100);
            entity.Property(e => e.Type).HasMaxLength(20);

            entity.HasOne(d => d.Schedule).WithMany(p => p.Tickets)
                .HasForeignKey(d => d.ScheduleId)
                .HasConstraintName("FK__Tickets__Schedul__5629CD9C");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
