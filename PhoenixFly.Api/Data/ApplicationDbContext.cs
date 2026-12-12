using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using PhoenixFly.Api.Models.Authorization;
using PhoenixFly.Api.Models.Identity;
using PhoenixFly.Api.Models.Staff;

namespace PhoenixFly.Api.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser, ApplicationRole, Guid>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Permission> Permissions { get; set; }

        public DbSet<StaffProfile> StaffProfiles { get; set; }

        public DbSet<RolePermission> RolePermissions { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // StaffProfile primary key
            builder.Entity<StaffProfile>()
                .HasKey(s => s.UserId);

            // One-to-one relationship between ApplicationUser and StaffProfile
            builder.Entity<ApplicationUser>()
                .HasOne(u => u.StaffProfile)
                .WithOne(s => s.User)
                .HasForeignKey<StaffProfile>(s => s.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // Role-Permission composite primary key
            builder.Entity<RolePermission>()
                .HasKey(rp => new { rp.RoleId, rp.PermissionId });

            // Role relationship
            builder.Entity<RolePermission>()
                .HasOne(rp => rp.Role)
                .WithMany()
                .HasForeignKey(rp => rp.RoleId)
                .OnDelete(DeleteBehavior.Cascade);

            // Permission relationship
            builder.Entity<RolePermission>()
                .HasOne(rp => rp.Permission)
                .WithMany()
                .HasForeignKey(rp => rp.PermissionId)
                .OnDelete(DeleteBehavior.Cascade);

            // Permission code must be unique
            builder.Entity<Permission>()
                .HasIndex(p => p.Code)
                .IsUnique();

            // Permission code configuration
            builder.Entity<Permission>()
                .Property(p => p.Code)
                .HasMaxLength(100)
                .IsRequired();

            // Permission description configuration
            builder.Entity<Permission>()
                .Property(p => p.Description)
                .HasMaxLength(250)
                .IsRequired();

            builder.Entity<StaffProfile>()
                .Property(s => s.FirstName)
                .HasMaxLength(100)
                .IsRequired();

            builder.Entity<StaffProfile>()
                .Property(s => s.LastName)
                .HasMaxLength(100)
                .IsRequired();
        }
    }
}