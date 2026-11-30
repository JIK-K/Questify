using Microsoft.EntityFrameworkCore;
using Questify.Data;
using Questify.Models;

namespace Questify.Services
{
    public class DatabaseService
    {
        /// <summary>앱 시작 시 한 번 호출해 DB 파일과 스키마를 최신으로 맞춘다.</summary>
        public static void Initialize()
        {
            using var db = new AppDbContext();
            db.Database.Migrate();
            // WAL은 DB 파일에 영구 저장되는 설정이라 연결 문자열이 아닌 PRAGMA로 켠다.
            db.Database.ExecuteSqlRaw("PRAGMA journal_mode=WAL;");
        }

        public async Task<List<TodoItem>> GetByDateAsync(DateOnly date)
        {
            using var db = new AppDbContext();
            return await db.TodoItems
                .AsNoTracking()
                .Where(t => t.DueDate == date)
                .OrderBy(t => t.IsDone)
                .ThenBy(t => t.DueTime)
                .ThenBy(t => t.Id)
                .ToListAsync();
        }

        public async Task<TodoItem> AddAsync(TodoItem item)
        {
            using var db = new AppDbContext();
            item.Id = 0;
            item.CreatedAt = DateTime.Now;
            db.TodoItems.Add(item);
            await db.SaveChangesAsync();
            return item;
        }

        public async Task UpdateAsync(TodoItem item)
        {
            using var db = new AppDbContext();
            var target = await db.TodoItems.FindAsync(item.Id);
            if (target == null) return;

            target.Title = item.Title;
            target.DueDate = item.DueDate;
            target.DueTime = item.DueTime;
            target.IsDone = item.IsDone;
            await db.SaveChangesAsync();
        }

        public async Task UpdateIsDoneAsync(int id, bool isDone)
        {
            using var db = new AppDbContext();
            var item = await db.TodoItems.FindAsync(id);
            if (item == null) return;

            item.IsDone = isDone;
            await db.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            using var db = new AppDbContext();
            var item = await db.TodoItems.FindAsync(id);
            if (item == null) return;

            db.TodoItems.Remove(item);
            await db.SaveChangesAsync();
        }

        public async Task<int> DeleteDoneByDateAsync(DateOnly date)
        {
            using var db = new AppDbContext();
            return await db.TodoItems
                .Where(t => t.DueDate == date && t.IsDone)
                .ExecuteDeleteAsync();
        }
    }
}
