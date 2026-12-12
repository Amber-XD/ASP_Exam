
using Domain.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace DLL.Context
{
    public class AppDbContext : IdentityDbContext<User>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Movie> Movies { get; set; }
        public DbSet<MovieComment> MovieComments { get; set; }
        public DbSet<RefreshToken> RefreshTokens { get; set; }
        public DbSet<MovieSession> MovieSessions { get; set; }
        public DbSet<SubscriptionPlan> SubscriptionPlans { get; set; }
        public DbSet<UserSubscription> UserSubscriptions { get; set; }
        public DbSet<PaymentTransaction> PaymentTransactions { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Movie>()
                .HasMany(m => m.Comments)
                .WithOne(c => c.Movie)
                .HasForeignKey(c => c.MovieId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<RefreshToken>()
                .HasIndex(x => x.TokenHash)
                .IsUnique();

            builder.Entity<Movie>()
                .HasMany(m => m.Sessions)
                .WithOne(s => s.Movie)
                .HasForeignKey(s => s.MovieId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<MovieSession>()
                .Property(s => s.Price)
                .HasPrecision(10, 2);

            // SubscriptionPlan

            builder.Entity<SubscriptionPlan>()
                .Property(p => p.Price)
                .HasPrecision(10, 2);

            builder.Entity<SubscriptionPlan>()
                .HasIndex(p => p.Name)
                .IsUnique();

            builder.Entity<SubscriptionPlan>().HasData(
                new SubscriptionPlan
                {
                    Id = 1,
                    Name = "Free",
                    Tier = Domain.Enums.SubscriptionTier.Free,
                    Price = 0m,
                    DurationDays = 0,
                    IsActive = true
                },
                new SubscriptionPlan
                {
                    Id = 2,
                    Name = "Standard",
                    Tier = Domain.Enums.SubscriptionTier.Standard,
                    Price = 29.99m,
                    DurationDays = 30,
                    IsActive = true
                },
                new SubscriptionPlan
                {
                    Id = 3,
                    Name = "Premium",
                    Tier = Domain.Enums.SubscriptionTier.Premium,
                    Price = 49.99m,
                    DurationDays = 30,
                    IsActive = true
                }
            );

            // UserSubscription

            builder.Entity<UserSubscription>()
                .HasIndex(s => s.UserId)
                .IsUnique();

            builder.Entity<UserSubscription>()
                .HasOne(s => s.SubscriptionPlan)
                .WithMany(p => p.UserSubscriptions)
                .HasForeignKey(s => s.SubscriptionPlanId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<UserSubscription>()
                .HasOne<User>()
                .WithMany()
                .HasForeignKey(s => s.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // PaymentTransaction

            builder.Entity<PaymentTransaction>()
                .Property(p => p.Amount)
                .HasPrecision(10, 2);

            builder.Entity<PaymentTransaction>()
                .HasIndex(p => p.StripeSessionId)
                .IsUnique();

            builder.Entity<PaymentTransaction>()
                .HasOne<User>()
                .WithMany()
                .HasForeignKey(p => p.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<PaymentTransaction>()
                .HasOne<SubscriptionPlan>()
                .WithMany()
                .HasForeignKey(p => p.SubscriptionPlanId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<PaymentTransaction>()
                .HasIndex(p => p.StripeEventId)
                .IsUnique()
                .HasFilter("[StripeEventId] IS NOT NULL");

        }
    }
}
