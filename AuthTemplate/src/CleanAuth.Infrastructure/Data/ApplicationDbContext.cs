using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using CleanAuth.Domain.Entities;
using CleanAuth.Domain.Common;

namespace CleanAuth.Infrastructure.Data;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser, ApplicationRole, string>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    public DbSet<Permission> Permissions { get; set; }
    public DbSet<RolePermission> RolePermissions { get; set; }
    public DbSet<UserPermission> UserPermissions { get; set; }
    public DbSet<RefreshToken> RefreshTokens { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<ApplicationUser>(entity =>
        {
            entity.Property(e => e.FirstName).HasMaxLength(100).IsRequired();
            entity.Property(e => e.LastName).HasMaxLength(100).IsRequired();
            entity.Property(e => e.ProfileImageUrl).HasMaxLength(500);
            entity.HasIndex(e => e.Email).IsUnique();
            entity.HasIndex(e => e.CreatedAt);
        });

        builder.Entity<ApplicationRole>(entity =>
        {
            entity.Property(e => e.Description).HasMaxLength(500);
            entity.HasIndex(e => e.Name).IsUnique();
        });

        builder.Entity<Permission>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).HasMaxLength(100).IsRequired();
            entity.Property(e => e.Description).HasMaxLength(500);
            entity.Property(e => e.Module).HasMaxLength(50).IsRequired();
            entity.HasIndex(e => new { e.Module, e.Name }).IsUnique();
        });

        builder.Entity<RolePermission>(entity =>
        {
            entity.HasKey(e => new { e.RoleId, e.PermissionId });
            entity.HasOne(e => e.Role)
                .WithMany(r => r.RolePermissions)
                .HasForeignKey(e => e.RoleId);
            entity.HasOne(e => e.Permission)
                .WithMany(p => p.RolePermissions)
                .HasForeignKey(e => e.PermissionId);
        });

        builder.Entity<UserPermission>(entity =>
        {
            entity.HasKey(e => new { e.UserId, e.PermissionId });
            entity.HasOne(e => e.User)
                .WithMany(u => u.UserPermissions)
                .HasForeignKey(e => e.UserId);
            entity.HasOne(e => e.Permission)
                .WithMany(p => p.UserPermissions)
                .HasForeignKey(e => e.PermissionId);
        });

        builder.Entity<RefreshToken>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Token).HasMaxLength(500).IsRequired();
            entity.Property(e => e.IpAddress).HasMaxLength(50);
            entity.Property(e => e.UserAgent).HasMaxLength(500);
            entity.HasIndex(e => e.Token).IsUnique();
            entity.HasIndex(e => e.ExpiresAt);
            entity.HasOne(e => e.User)
                .WithMany(u => u.RefreshTokens)
                .HasForeignKey(e => e.UserId);
        });

        SeedData(builder);
    }

    private void SeedData(ModelBuilder builder)
    {
        var adminRoleId = "a1b2c3d4-e5f6-7890-abcd-ef1234567890";
        var managerRoleId = "b2c3d4e5-f607-8901-bcde-f12345678901";
        var userRoleId = "c3d4e5f6-0718-9012-cdef-012345678902";

        builder.Entity<ApplicationRole>().HasData(
            new ApplicationRole
            {
                Id = adminRoleId,
                Name = "Admin",
                NormalizedName = "ADMIN",
                Description = "System Administrator",
                CreatedAt = DateTimeOffset.UtcNow,
                UpdatedAt = DateTimeOffset.UtcNow,
                IsActive = true
            },
            new ApplicationRole
            {
                Id = managerRoleId,
                Name = "Manager",
                NormalizedName = "MANAGER",
                Description = "System Manager",
                CreatedAt = DateTimeOffset.UtcNow,
                UpdatedAt = DateTimeOffset.UtcNow,
                IsActive = true
            },
            new ApplicationRole
            {
                Id = userRoleId,
                Name = "User",
                NormalizedName = "USER",
                Description = "Regular User",
                CreatedAt = DateTimeOffset.UtcNow,
                UpdatedAt = DateTimeOffset.UtcNow,
                IsActive = true
            }
        );

        var permissions = new[]
        {
            new Permission { Id = Guid.Parse("d4e5f607-1829-0123-def0-123456789001"), Name = "Users.Create", Description = "Create users", Module = "Users", CreatedAt = DateTimeOffset.UtcNow, UpdatedAt = DateTimeOffset.UtcNow },
            new Permission { Id = Guid.Parse("d4e5f607-1829-0123-def0-123456789002"), Name = "Users.Read", Description = "Read users", Module = "Users", CreatedAt = DateTimeOffset.UtcNow, UpdatedAt = DateTimeOffset.UtcNow },
            new Permission { Id = Guid.Parse("d4e5f607-1829-0123-def0-123456789003"), Name = "Users.Update", Description = "Update users", Module = "Users", CreatedAt = DateTimeOffset.UtcNow, UpdatedAt = DateTimeOffset.UtcNow },
            new Permission { Id = Guid.Parse("d4e5f607-1829-0123-def0-123456789004"), Name = "Users.Delete", Description = "Delete users", Module = "Users", CreatedAt = DateTimeOffset.UtcNow, UpdatedAt = DateTimeOffset.UtcNow },
            new Permission { Id = Guid.Parse("d4e5f607-1829-0123-def0-123456789005"), Name = "Roles.Create", Description = "Create roles", Module = "Roles", CreatedAt = DateTimeOffset.UtcNow, UpdatedAt = DateTimeOffset.UtcNow },
            new Permission { Id = Guid.Parse("d4e5f607-1829-0123-def0-123456789006"), Name = "Roles.Read", Description = "Read roles", Module = "Roles", CreatedAt = DateTimeOffset.UtcNow, UpdatedAt = DateTimeOffset.UtcNow },
            new Permission { Id = Guid.Parse("d4e5f607-1829-0123-def0-123456789007"), Name = "Roles.Update", Description = "Update roles", Module = "Roles", CreatedAt = DateTimeOffset.UtcNow, UpdatedAt = DateTimeOffset.UtcNow },
            new Permission { Id = Guid.Parse("d4e5f607-1829-0123-def0-123456789008"), Name = "Roles.Delete", Description = "Delete roles", Module = "Roles", CreatedAt = DateTimeOffset.UtcNow, UpdatedAt = DateTimeOffset.UtcNow }
        };

        builder.Entity<Permission>().HasData(permissions);

        foreach (var permission in permissions)
        {
            builder.Entity<RolePermission>().HasData(
                new RolePermission
                {
                    RoleId = adminRoleId,
                    PermissionId = permission.Id,
                    AssignedAt = DateTimeOffset.UtcNow
                }
            );
        }

        builder.Entity<RolePermission>().HasData(
            new RolePermission { RoleId = managerRoleId, PermissionId = Guid.Parse("d4e5f607-1829-0123-def0-123456789002"), AssignedAt = DateTimeOffset.UtcNow },
            new RolePermission { RoleId = managerRoleId, PermissionId = Guid.Parse("d4e5f607-1829-0123-def0-123456789003"), AssignedAt = DateTimeOffset.UtcNow },
            new RolePermission { RoleId = userRoleId, PermissionId = Guid.Parse("d4e5f607-1829-0123-def0-123456789002"), AssignedAt = DateTimeOffset.UtcNow }
        );
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        foreach (var entry in ChangeTracker.Entries<BaseEntity>())
        {
            switch (entry.State)
            {
                case EntityState.Added:
                    entry.Entity.CreatedAt = DateTimeOffset.UtcNow;
                    entry.Entity.UpdatedAt = DateTimeOffset.UtcNow;
                    break;
                case EntityState.Modified:
                    entry.Entity.UpdatedAt = DateTimeOffset.UtcNow;
                    break;
            }
        }

        return base.SaveChangesAsync(cancellationToken);
    }
}