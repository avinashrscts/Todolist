using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Todolist.Domain.Entities;

namespace Todolist.Infrastructure.Interfaces
{
    public interface ITodoTaskRepository
    {
        Task<TodoTask> AddAsync(TodoTask todoTask);
        Task UpdateAsync(TodoTask todoTask);
        Task<TodoTask?> GetByIdAsync(int id);
        Task<IEnumerable<TodoTask>> GetAllAsync();
        Task DeleteAsync(int id);

    }
}
