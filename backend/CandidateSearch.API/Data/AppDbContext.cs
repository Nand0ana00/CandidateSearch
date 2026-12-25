using CandidateSearch.API.Models;
using Microsoft.EntityFrameworkCore;

namespace CandidateSearch.API.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Tenant> Tenants => Set<Tenant>();

    public DbSet<User> Users => Set<User>();

    public DbSet<Candidate> Candidates => Set<Candidate>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // ---------------- TENANTS ----------------

        modelBuilder.Entity<Tenant>(entity =>
        {
            entity.ToTable("tenants");

            entity.HasKey(t => t.Id);

            entity.Property(t => t.Id)
                .HasColumnName("id");

            entity.Property(t => t.Name)
                .HasColumnName("name")
                .HasMaxLength(150)
                .IsRequired();

            entity.Property(t => t.CreatedAt)
                .HasColumnName("created_at")
                .HasDefaultValueSql("CURRENT_TIMESTAMP");
        });

        // ---------------- USERS ----------------

        modelBuilder.Entity<User>(entity =>
        {
            entity.ToTable("users");

            entity.HasKey(u => u.Id);

            entity.HasAlternateKey(u => new
            {
                u.Id,
                u.TenantId
            });

            entity.Property(u => u.Id)
                .HasColumnName("id");

            entity.Property(u => u.TenantId)
                .HasColumnName("tenant_id");

            entity.Property(u => u.Email)
                .HasColumnName("email")
                .HasMaxLength(320)
                .IsRequired();

            entity.Property(u => u.NormalizedEmail)
                .HasColumnName("normalized_email")
                .HasMaxLength(320)
                .IsRequired();

            entity.Property(u => u.PasswordHash)
                .HasColumnName("password_hash")
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(u => u.CreatedAt)
                .HasColumnName("created_at")
                .HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.HasIndex(u => new
            {
                u.TenantId,
                u.NormalizedEmail
            })
            .IsUnique()
            .HasDatabaseName("ux_users_tenant_email");

            entity.HasOne(u => u.Tenant)
                .WithMany(t => t.Users)
                .HasForeignKey(u => u.TenantId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(u => u.Candidate)
                .WithOne(c => c.User)
                .HasForeignKey<Candidate>(c => new
                {
                    c.UserId,
                    c.TenantId
                })
                .HasPrincipalKey<User>(u => new
                {
                    u.Id,
                    u.TenantId
                });
        });

        // ---------------- CANDIDATES ----------------

        modelBuilder.Entity<Candidate>(entity =>
        {
            entity.ToTable("candidates");

            entity.HasKey(c => c.Id);

            entity.Property(c => c.Id)
                .HasColumnName("id")
                .UseIdentityAlwaysColumn();

            entity.Property(c => c.UserId)
                .HasColumnName("user_id");

            entity.Property(c => c.TenantId)
                .HasColumnName("tenant_id");

            entity.Property(c => c.Name)
                .HasColumnName("name")
                .HasMaxLength(150);

            entity.Property(c => c.DateOfBirth)
                .HasColumnName("date_of_birth")
                .HasColumnType("date");

            entity.Property(c => c.Gender)
                .HasColumnName("gender")
                .HasMaxLength(30);

            entity.Property(c => c.Education)
                .HasColumnName("education")
                .HasMaxLength(100);

            entity.Property(c => c.Location)
                .HasColumnName("location")
                .HasMaxLength(150);

            entity.Property(c => c.CreatedAt)
                .HasColumnName("created_at")
                .HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.Property(c => c.LastLoginAt)
                .HasColumnName("last_login_at");

            // Tenant-aware indexes for candidate searches.

            entity.HasIndex(c => new
            {
                c.TenantId,
                c.CreatedAt
            })
            .HasDatabaseName("ix_candidates_tenant_created");

            entity.HasIndex(c => new
            {
                c.TenantId,
                c.LastLoginAt
            })
            .HasDatabaseName("ix_candidates_tenant_last_login");

            entity.HasIndex(c => new
            {
                c.TenantId,
                c.DateOfBirth
            })
            .HasDatabaseName("ix_candidates_tenant_dob");

            entity.HasIndex(c => new
            {
                c.TenantId,
                c.Gender
            })
            .HasDatabaseName("ix_candidates_tenant_gender");

            entity.HasIndex(c => new
            {
                c.TenantId,
                c.Location
            })
            .HasDatabaseName("ix_candidates_tenant_location");

            entity.HasIndex(c => new
            {
                c.TenantId,
                c.Education
            })
            .HasDatabaseName("ix_candidates_tenant_education");
        });

        // ---------------- TENANT SEED DATA ----------------

        modelBuilder.Entity<Tenant>().HasData(
            new Tenant
            {
                Id = TenantIds.TenantOne,
                Name = "Organization One",
                CreatedAt = new DateTimeOffset(
                    2026, 1, 1, 0, 0, 0, TimeSpan.Zero)
            },
            new Tenant
            {
                Id = TenantIds.TenantTwo,
                Name = "Organization Two",
                CreatedAt = new DateTimeOffset(
                    2026, 1, 1, 0, 0, 0, TimeSpan.Zero)
            }
        );
    }
}
