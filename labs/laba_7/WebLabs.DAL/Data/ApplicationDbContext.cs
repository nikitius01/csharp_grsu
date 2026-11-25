using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using WebLabs.DAL.Entities;

namespace WebLabs.DAL.Data;

public sealed class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
    : IdentityDbContext<ApplicationUser>(options)
{
    public DbSet<Lesson> Lessons => Set<Lesson>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.Entity<Lesson>(entity =>
        {
            entity.Property(x => x.Subject).HasMaxLength(120);
            entity.Property(x => x.Teacher).HasMaxLength(100);
            entity.Property(x => x.Room).HasMaxLength(80);
            entity.Property(x => x.Kind).HasMaxLength(30);
            entity.HasIndex(x => new { x.UserId, x.Day });
            entity.HasOne(x => x.User).WithMany().HasForeignKey(x => x.UserId);
        });
        builder.Entity<ApplicationUser>().Property(user => user.DisplayName).HasMaxLength(80);
    }
}
