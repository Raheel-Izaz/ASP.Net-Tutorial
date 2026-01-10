using CRUDInNetMVC.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace CRUDInNetMVC.Data
{
    public class AppDbContext : IdentityDbContext<ApplicationUser>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
            
        }

        public DbSet<Product> Products { get; set; }
       
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<ApplicationUser>()
                .Property(u => u.Gender)
                .HasConversion<string>();

            builder.Entity<IdentityRole>().HasData(
                new IdentityRole
                {
                    Id = "a18be9c0-aa65-4af5-bd17-00bd9344e575",
                    Name = "Admin",
                    NormalizedName = "ADMIN"
                },
                new IdentityRole
                {
                    Id = "a18be9c0-aa65-4af5-bd17-00bd9344e576",
                    Name = "User",
                    NormalizedName = "USER"
                }
            );

            var admin = new ApplicationUser
            {
                Id = "100", // fixed Id for reference
                UserName = "admin@example.com",
                NormalizedUserName = "ADMIN@EXAMPLE.COM",
                Email = "admin@example.com",
                NormalizedEmail = "ADMIN@EXAMPLE.COM",
                EmailConfirmed = true,
                FirstName = "Admin",
                LastName = "User",
                Gender = ApplicationUser.GenderType.Male,
                SecurityStamp = "a18be9c0-aa65-4af5-bd17-00bd9344e533"
            };

            var passwordHasher = new PasswordHasher<ApplicationUser>();
            admin.PasswordHash = passwordHasher.HashPassword(admin, "Admin123");

            builder.Entity<ApplicationUser>().HasData(admin);

            // Assign admin user to Admin role
            builder.Entity<IdentityUserRole<string>>().HasData(
                new IdentityUserRole<string>
                {
                    RoleId = "a18be9c0-aa65-4af5-bd17-00bd9344e575",       // Admin role Id
                    UserId = "100"      // Admin user Id
                }
            );
        }
    }
}
