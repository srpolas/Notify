using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Notify.Domain.Entities;
using Notify.Domain.Common;

namespace Notify.Infrastructure.Persistence;

public class NotifyDbContext : IdentityDbContext<User>
{
    public NotifyDbContext(DbContextOptions<NotifyDbContext> options) : base(options)
    {
    }

    public DbSet<Reminder> Reminders { get; set; } = null!;
    public DbSet<Notification> Notifications { get; set; } = null!;
    public DbSet<NotificationChannel> NotificationChannels { get; set; } = null!;
    public DbSet<UserContact> UserContacts { get; set; } = null!;
    public DbSet<SystemSetting> SystemSettings { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<User>(entity =>
        {
            entity.HasOne(u => u.ContactInfo)
                  .WithOne(c => c.User)
                  .HasForeignKey<UserContact>(c => c.UserId);
        });

        builder.Entity<Reminder>(entity =>
        {
            entity.HasOne(r => r.User)
                  .WithMany(u => u.Reminders)
                  .HasForeignKey(r => r.UserId);

            entity.HasMany(r => r.SelectedChannels)
                  .WithOne()
                  .HasForeignKey(c => c.ReminderId);
        });

        builder.Entity<Notification>(entity =>
        {
            entity.HasOne(n => n.Reminder)
                  .WithMany(r => r.Notifications)
                  .HasForeignKey(n => n.ReminderId);
        });
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        foreach (var entry in ChangeTracker.Entries<BaseEntity>())
        {
            switch (entry.State)
            {
                case EntityState.Added:
                    entry.Entity.CreatedAt = DateTime.UtcNow;
                    break;
                case EntityState.Modified:
                    entry.Entity.LastModifiedAt = DateTime.UtcNow;
                    break;
            }
        }

        return base.SaveChangesAsync(cancellationToken);
    }
}
