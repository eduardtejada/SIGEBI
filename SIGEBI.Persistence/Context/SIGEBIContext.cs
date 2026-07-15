using Microsoft.EntityFrameworkCore;
using SIGEBI.Domain.Entities.Catalog;
using SIGEBI.Domain.Entities.Loans;
using SIGEBI.Domain.Entities.Notifications;
using SIGEBI.Domain.Entities.Penalties;
using SIGEBI.Domain.Entities.Reports;
using SIGEBI.Domain.Entities.Returns;
using SIGEBI.Domain.Entities.Users;

namespace SIGEBI.Persistence.Context;

/// <summary>
/// Contexto de base de datos de SIGEBI (Sistema de Gestión Bibliotecaria).
/// Centraliza el mapeo de todas las entidades del dominio hacia la base de datos
/// mediante Entity Framework Core.
/// </summary>
public class SIGEBIContext : DbContext
{
    public SIGEBIContext(DbContextOptions<SIGEBIContext> options) : base(options)
    {
    }

    public DbSet<Book> Books => Set<Book>();
    public DbSet<Loan> Loans => Set<Loan>();
    public DbSet<Notification> Notifications => Set<Notification>();
    public DbSet<Penalty> Penalties => Set<Penalty>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();
    public DbSet<Return> Returns => Set<Return>();
    public DbSet<User> Users => Set<User>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        ConfigureBook(modelBuilder);
        ConfigureLoan(modelBuilder);
        ConfigureNotification(modelBuilder);
        ConfigurePenalty(modelBuilder);
        ConfigureAuditLog(modelBuilder);
        ConfigureReturn(modelBuilder);
        ConfigureUser(modelBuilder);
    }

    private static void ConfigureBook(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Book>(builder =>
        {
            builder.ToTable("Books", "Catalog");
            builder.HasKey(b => b.Id);
            builder.Property(b => b.ISBN).IsRequired().HasMaxLength(20);
            builder.Property(b => b.Title).IsRequired().HasMaxLength(250);
            builder.Property(b => b.Author).IsRequired().HasMaxLength(150);
            builder.Property(b => b.Category).HasMaxLength(100);
            builder.Property(b => b.Status).HasConversion<string>().HasMaxLength(20);
            builder.HasIndex(b => b.ISBN).IsUnique();
        });
    }

    private static void ConfigureLoan(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Loan>(builder =>
        {
            builder.ToTable("Loans", "Loans");
            builder.HasKey(l => l.Id);
            builder.Property(l => l.Status).HasConversion<string>().HasMaxLength(20);
            builder.HasIndex(l => l.UserId);
            builder.HasIndex(l => l.BookId);
        });
    }

    private static void ConfigureNotification(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Notification>(builder =>
        {
            builder.ToTable("Notifications", "Notifications");
            builder.HasKey(n => n.Id);
            builder.Property(n => n.Type).HasConversion<string>().HasMaxLength(30);
            builder.Property(n => n.Message).IsRequired().HasMaxLength(500);
            builder.HasIndex(n => n.UserId);
        });
    }

    private static void ConfigurePenalty(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Penalty>(builder =>
        {
            builder.ToTable("Penalties", "Penalties");
            builder.HasKey(p => p.Id);
            builder.Property(p => p.Reason).IsRequired().HasMaxLength(300);
            builder.Property(p => p.Status).HasConversion<string>().HasMaxLength(20);
            builder.Property(p => p.ResolvedBy).HasMaxLength(150);
            builder.Property(p => p.ResolutionReason).HasMaxLength(300);
            builder.HasIndex(p => p.UserId);
            builder.HasIndex(p => p.LoanId);
        });
    }

    private static void ConfigureAuditLog(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AuditLog>(builder =>
        {
            builder.ToTable("AuditLogs", "Reports");
            builder.HasKey(a => a.Id);
            builder.Property(a => a.Actor).IsRequired().HasMaxLength(150);
            builder.Property(a => a.ActionType).IsRequired().HasMaxLength(50);
            builder.Property(a => a.Module).IsRequired().HasMaxLength(50);
            builder.Property(a => a.Description).HasMaxLength(500);
            builder.HasIndex(a => a.Module);
            builder.HasIndex(a => a.Timestamp);
        });
    }

    private static void ConfigureReturn(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Return>(builder =>
        {
            builder.ToTable("Returns", "Returns");
            builder.HasKey(r => r.Id);
            builder.Property(r => r.Observations).HasMaxLength(300);
            builder.HasIndex(r => r.LoanId);
        });
    }

    private static void ConfigureUser(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(builder =>
        {
            builder.ToTable("Users", "Users");
            builder.HasKey(u => u.Id);
            builder.Property(u => u.FullName).IsRequired().HasMaxLength(200);
            builder.Property(u => u.InstitutionalId).IsRequired().HasMaxLength(50);
            builder.Property(u => u.Email).IsRequired().HasMaxLength(200);
            builder.Property(u => u.Type).HasConversion<string>().HasMaxLength(30);
            builder.Property(u => u.Status).HasConversion<string>().HasMaxLength(20);
            builder.HasIndex(u => u.InstitutionalId).IsUnique();
            builder.HasIndex(u => u.Email).IsUnique();
        });
    }
}
