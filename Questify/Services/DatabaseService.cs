using Microsoft.EntityFrameworkCore;
using Questify.Data;
using Questify.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Questify.Services
{
    public class DatabaseService
    {
        public async Task<List<TodoItem>> GetByDateAsync(DateTime date)
        {
            using var db = new AppDbContext();
            var targetDate = date.Date;
            return await db.TodoItems
                .Where(t => t.DueDate.Date == targetDate)
                .OrderBy(t => t.DueTime)
                .ToListAsync();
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
    }
}
