using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Todolist.Infrastructure.Data
{
    public class TodolistDbContextFactory : IDesignTimeDbContextFactory<TodolistDbContext>
    {
        public TodolistDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<TodolistDbContext>();
            optionsBuilder.UseSqlServer("Server=LTIN294952\\SQLEXPRESS;Database=TodoListDB;Trusted_Connection=True;TrustServerCertificate=True;");

            return new TodolistDbContext(optionsBuilder.Options);
        }
    }
}
