using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Todolist.Application.DTOs;
using Todolist.Application.Interfaces;
using Todolist.Domain.Entities;
using Todolist.Infrastructure.Interfaces;

namespace Todolist.Application.Services
{
    public class TodoTaskService : ITodoTaskService
    {
        private readonly ITodoTaskRepository _repository;
        public TodoTaskService(ITodoTaskRepository repository)
        {
            _repository = repository;
        }
        public async Task<TodoTaskDto> AddTaskAsync(TodoTaskDto taskDto)
        {
            var entity = new TodoTask
            {
                Name = taskDto.Name,
                Description = taskDto.Description,
                StartDate = taskDto.StartDate.HasValue ? taskDto.StartDate.Value : DateTime.Now,
                EndDate = taskDto.EndDate.HasValue ? taskDto.EndDate.Value : DateTime.Now,
                Status = taskDto.Status,
                TotalEffortRequired = taskDto.TotalEffortRequired
            };
            var result = await _repository.AddAsync(entity);

            if (result == null)
            {
                throw new Exception("Failed to add the task.");
            }

            return new TodoTaskDto(result);
        }

        public Task<bool> DeleteTaskAsync(int taskId)
        {
            var existingTask = _repository.GetByIdAsync(taskId).Result;
            if (existingTask == null)
            {
                return Task.FromResult(false);
            }
            _repository.DeleteAsync(taskId);
            return Task.FromResult(true);
        }

        public Task<IEnumerable<TodoTaskDto>> GetAllTasksAsync()
        {
            var tasks = _repository.GetAllAsync().Result                
                .Select(t => new TodoTaskDto(t));
            return Task.FromResult(tasks);
        }

        public Task<IEnumerable<TodoTaskDto>> GetAllTasksPageAsync(int pageNumber, int pageSize)
        {
            var tasks = _repository.GetAllAsync().Result
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(t => new TodoTaskDto(t));
            return Task.FromResult(tasks);
        }

        public Task<TodoTaskDto?> GetTaskByIdAsync(int taskId)
        {
            var task = _repository.GetByIdAsync(taskId).Result;
            if (task == null)
            {
                return Task.FromResult<TodoTaskDto?>(null);
            }
            return Task.FromResult<TodoTaskDto?>(new TodoTaskDto(task));
        }

        public async Task<TodoTaskDto?> UpdateTaskAsync(TodoTaskDto taskDto)
        {
            var existingTask = await _repository.GetByIdAsync(taskDto.Id);
            if (existingTask == null)
            {
                return null;
            }

            existingTask.Name = string.IsNullOrEmpty(taskDto.Name) ? existingTask.Name : taskDto.Name;
            existingTask.Description = string.IsNullOrEmpty(taskDto.Description) ? existingTask.Description : taskDto.Description;
            existingTask.StartDate = taskDto.StartDate == null ? existingTask.StartDate : taskDto.StartDate.Value;
            existingTask.EndDate = taskDto.EndDate == null ? existingTask.EndDate : taskDto.EndDate.Value;
            existingTask.Status = string.IsNullOrEmpty(taskDto.Status) ? existingTask.Status : taskDto.Status;
            existingTask.TotalEffortRequired = taskDto.TotalEffortRequired == default ? existingTask.TotalEffortRequired : taskDto.TotalEffortRequired;

            await _repository.UpdateAsync(existingTask);
            return new TodoTaskDto(existingTask);
        }
    }
}
