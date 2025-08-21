using Microsoft.EntityFrameworkCore;
using LMS.Domain;

namespace LMS.Infrastructure
{
    public class LmsDbContext : DbContext
    {
        public LmsDbContext(DbContextOptions<LmsDbContext> options) : base(options) { }

        public DbSet<Course> Courses { get; set; }
        public DbSet<Quiz> Quizzes { get; set; }
        public DbSet<User> Users { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Course: Name required, max length 100; Description max length 500
            modelBuilder.Entity<Course>(entity =>
            {
                entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Description).HasMaxLength(500);
                entity.HasMany(e => e.Quizzes)
                      .WithOne(q => q.Course)
                      .HasForeignKey(q => q.CourseId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // Quiz: Title required, max length 100
            modelBuilder.Entity<Quiz>(entity =>
            {
                entity.Property(e => e.Title).IsRequired().HasMaxLength(100);
            });

            // User: Username required, max length 50; PasswordHash required, max length 256; Role required, max length 20
            modelBuilder.Entity<User>(entity =>
            {
                entity.Property(e => e.Username).IsRequired().HasMaxLength(50);
                entity.Property(e => e.PasswordHash).IsRequired().HasMaxLength(256);
                entity.Property(e => e.Role).IsRequired().HasMaxLength(20);
            });
        }
    }
}
