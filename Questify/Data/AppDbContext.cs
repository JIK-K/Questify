using System.IO;
using Microsoft.EntityFrameworkCore;
using Questify.Models;

namespace Questify.Data
{
    public class AppDbContext : DbContext
    {
        /// <summary>기본값은 %AppData%\Questify. QUESTIFY_DATA_DIR 환경변수로 바꿀 수 있다(테스트용).</summary>
        public static string DataFolder { get; } =
            Environment.GetEnvironmentVariable("QUESTIFY_DATA_DIR") is { Length: > 0 } custom
                ? custom
                : Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Questify");

        public static string DbPath { get; } = Path.Combine(DataFolder, "Questify.db");

        public DbSet<TodoItem> TodoItems => Set<TodoItem>();

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            Directory.CreateDirectory(DataFolder);
            optionsBuilder.UseSqlite($"Data Source={DbPath};Cache=Shared");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<TodoItem>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Title).IsRequired().HasMaxLength(200);
                entity.Property(e => e.DueDate).IsRequired();
                entity.Property(e => e.DueTime).IsRequired();
                entity.Property(e => e.IsDone).IsRequired();
                entity.Property(e => e.CreatedAt).IsRequired();
                entity.HasIndex(e => e.DueDate);
            });
        }
    }
}
