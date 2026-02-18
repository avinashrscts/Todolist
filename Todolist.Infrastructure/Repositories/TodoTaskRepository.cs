using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Todolist.Domain.Entities;
using Todolist.Infrastructure.Data;
using Todolist.Infrastructure.Interfaces;

namespace Todolist.Infrastructure.Repositories
{
    public class TodoTaskRepository : ITodoTaskRepository
    {
        private readonly TodolistDbContext _context;

        public TodoTaskRepository(TodolistDbContext context)
        {
            _context = context;
        }
        public async Task<TodoTask> AddAsync(TodoTask todoTask)
        {
            _context.TodoTasks.Add(todoTask);
            await _context.SaveChangesAsync();
            return todoTask;
        }

        public async Task DeleteAsync(int id)
        {
          var task =  await _context.TodoTasks.FindAsync(id).AsTask();
            if(task == null)
            {
                throw new KeyNotFoundException($"TodoTask with id {id} not found.");
            }
            _context.TodoTasks.Remove(task);
            await  _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<TodoTask>> GetAllAsync()
        {
            return await _context.TodoTasks.ToListAsync();
        }

        public async Task<TodoTask?> GetByIdAsync(int id)
        {
            return await _context.TodoTasks.FindAsync(id).AsTask();
        }

        public async Task UpdateAsync(TodoTask todoTask)
        {
            _context.TodoTasks.Update(todoTask);
            await _context.SaveChangesAsync();
        }
    }
}
