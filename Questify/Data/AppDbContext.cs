using Microsoft.EntityFrameworkCore;
using Questify.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace Questify.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<TodoItem> TodoItems { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionBuilder)
        {
            string appDataPath = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            string dbFolder = Path.Combine(appDataPath, "Questify");

            Directory.CreateDirectory(dbFolder);

            string dbPath = Path.Combine(dbFolder, "Questify.db");
            optionBuilder.UseSqlite($"Data Source={dbPath};Cache=Shared;Journal Mode=WAL;");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<TodoItem>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.title).IsRequired();
                entity.Property(e => e.DueDate).IsRequired();
                entity.Property(e => e.DueTime).IsRequired();
                entity.Property(e => e.IsDone).IsRequired();
            });
        }
    }
}
