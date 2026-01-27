using KASHOP.DAL.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;

namespace KASHOP.DAL.DATA
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public DbSet<Category> Categories { get; set; }
        public DbSet<CategoryTrnslation> categoryTrnslations { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<ProductTrnslation> productTrnslations { get; set; }
        public DbSet<ProductImage> ProductImages { get; set; }
        public DbSet<Cart> Carts { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options, IHttpContextAccessor httpContextAccessor)
            : base(options)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<ApplicationUser>().ToTable("Users");
            builder.Entity<IdentityRole>().ToTable("Roles");
            builder.Entity<IdentityUserRole<string>>().ToTable("UserRoles");
            builder.Entity<IdentityUserClaim<string>>().ToTable("UserClaims");
            builder.Entity<IdentityUserLogin<string>>().ToTable("UserLogins");
            builder.Entity<IdentityRoleClaim<string>>().ToTable("RoleClaims");
            builder.Entity<IdentityUserToken<string>>().ToTable("UserTokens");
            builder.Entity<Category>()
              .HasOne(c=>c.User)
              .WithMany()
               .HasForeignKey(c=>c.CreatedBy)
                .OnDelete(DeleteBehavior.NoAction);
            builder.Entity<Cart>()
          .HasOne(c => c.User)
          .WithMany()
           .HasForeignKey(c => c.UserId)
            .OnDelete(DeleteBehavior.NoAction);
            builder.Entity<Product>()
           .HasOne(c => c.User)
           .WithMany()
            .HasForeignKey(c => c.CreatedBy)
             .OnDelete(DeleteBehavior.NoAction);
            builder.Entity<Order>()
          .HasOne(c => c.User)
          .WithMany()
           .HasForeignKey(c => c.UserId)
            .OnDelete(DeleteBehavior.NoAction);


        }
        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            var entries = ChangeTracker.Entries<BaseModel>();

            if (_httpContextAccessor.HttpContext != null)
            {
                var currentUser = _httpContextAccessor.HttpContext.User
                    .FindFirstValue(ClaimTypes.NameIdentifier) ?? "SYSTEM";

                foreach (var entry in entries)
                {
                    if (entry.State == EntityState.Added)
                    {
                        entry.Property(e => e.CreatedAt).CurrentValue = DateTime.Now;
                        entry.Property(e => e.CreatedBy).CurrentValue = currentUser;
                    }
                    else if (entry.State == EntityState.Modified)
                    {
                        entry.Property(e => e.UpdatedAt).CurrentValue = DateTime.Now;
                        entry.Property(e => e.UpdatedBy).CurrentValue = currentUser;
                    }
                }
            }

            return base.SaveChangesAsync(cancellationToken);
        }


        public override int SaveChanges()
        {
            var entries = ChangeTracker.Entries<BaseModel>();

            if (_httpContextAccessor.HttpContext != null)
            {
                var currentUser = _httpContextAccessor.HttpContext.User
                    .FindFirstValue(ClaimTypes.NameIdentifier) ?? "SYSTEM";

                foreach (var entry in entries)
                {
                    if (entry.State == EntityState.Added)
                    {
                        entry.Property(e => e.CreatedAt).CurrentValue = DateTime.Now;
                        entry.Property(e => e.CreatedBy).CurrentValue = currentUser;
                    }
                    else if (entry.State == EntityState.Modified)
                    {
                        entry.Property(e => e.UpdatedAt).CurrentValue = DateTime.Now;
                        entry.Property(e => e.UpdatedBy).CurrentValue = currentUser;
                    }
                }
            }

            return base.SaveChanges();
        }

    }
}
