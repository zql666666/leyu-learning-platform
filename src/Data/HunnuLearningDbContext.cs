using LearnWebsiteHUNNU2024TX.Models;
using Microsoft.EntityFrameworkCore;
namespace LearnWebsiteHUNNU2024TX.Data
{
    public class HunnuLearningDbContext : DbContext
    {
        public HunnuLearningDbContext(DbContextOptions<HunnuLearningDbContext> options) : base(options)
        {
            Database.EnsureCreated();
        }
        public DbSet<User> Users { get; set; }
        public DbSet<Question> Questions { get; set; }
        public DbSet<ErrorQuestion> ErrorQuestions { get; set; }
        public DbSet<UserSettings> UserSettings { get; set; }
        public DbSet<CommunityPost> CommunityPosts { get; set; }
        public DbSet<StudyDailyTemp> StudyDailyTemp { get; set; }
        public DbSet<StudyPlan> StudyPlan { get; set; }
        public DbSet<StudyClock> StudyClock { get; set; }
        public DbSet<QuestionStatistic> QuestionStatistics { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<StudyDailyTemp>()
               .HasKey(t => new { t.Username, t.Date });
            modelBuilder.Entity<ErrorQuestion>()
            .HasIndex(e => new { e.UserName, e.Title, e.Category })
            .IsUnique();
            modelBuilder.Entity<User>().ToTable("user");
            modelBuilder.Entity<Question>().ToTable("question");
            modelBuilder.Entity<User>(entity =>
            {
                entity.Property(e => e.Username).HasColumnName("username");
                entity.Property(e => e.Password).HasColumnName("password");
                entity.Property(e => e.AvatarUrl).HasColumnName("avatar_url"); 
            });

        }
    }
}
