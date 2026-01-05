using BankLoanSystem.Domain.Entities;
using BankLoanSystem.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace BankLoanSystem.Infrastructure.Data;

/// <summary>
/// Contexto de base de datos con Entity Framework Core
/// </summary>
public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users { get; set; }
    public DbSet<Loan> Loans { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configuración de User
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Email).IsRequired().HasMaxLength(255);
            entity.HasIndex(e => e.Email).IsUnique();
            entity.Property(e => e.PasswordHash).IsRequired();
            entity.Property(e => e.FullName).IsRequired().HasMaxLength(255);
            entity.Property(e => e.Role).IsRequired();
            entity.Property(e => e.CreatedAt).IsRequired();
        });

        // Configuración de Loan
        modelBuilder.Entity<Loan>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Amount).HasColumnType("decimal(18,2)").IsRequired();
            entity.Property(e => e.TermMonths).IsRequired();
            entity.Property(e => e.Status).IsRequired();
            entity.Property(e => e.RequestedAt).IsRequired();
            entity.Property(e => e.RejectionReason).HasMaxLength(500);

            // Relación con User
            entity.HasOne(e => e.User)
                .WithMany(u => u.Loans)
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            // Relación con Processor (Admin)
            entity.HasOne(e => e.Processor)
                .WithMany()
                .HasForeignKey(e => e.ProcessedBy)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Datos iniciales (seed)
        SeedData(modelBuilder);
    }

    private void SeedData(ModelBuilder modelBuilder)
    {
        var userId = Guid.Parse("11111111-1111-1111-1111-111111111111");
        var adminId = Guid.Parse("22222222-2222-2222-2222-222222222222");

        // Usuarios por defecto
        modelBuilder.Entity<User>().HasData(
            new User
            {
                Id = userId,
                Email = "usuario@test.com",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("123"),
                FullName = "Usuario Test",
                Role = UserRole.User,
                CreatedAt = DateTime.UtcNow
            },
            new User
            {
                Id = adminId,
                Email = "admin@test.com",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("123"),
                FullName = "Administrador",
                Role = UserRole.Admin,
                CreatedAt = DateTime.UtcNow
            }
        );

        // Préstamos de ejemplo
        modelBuilder.Entity<Loan>().HasData(
            new Loan
            {
                Id = Guid.Parse("33333333-3333-3333-3333-333333333333"),
                UserId = userId,
                Amount = 10000,
                TermMonths = 12,
                Status = LoanStatus.Pending,
                RequestedAt = DateTime.UtcNow.AddDays(-2)
            },
            new Loan
            {
                Id = Guid.Parse("44444444-4444-4444-4444-444444444444"),
                UserId = userId,
                Amount = 25000,
                TermMonths = 24,
                Status = LoanStatus.Approved,
                RequestedAt = DateTime.UtcNow.AddDays(-5),
                ProcessedAt = DateTime.UtcNow.AddDays(-4),
                ProcessedBy = adminId
            }
        );
    }
}
