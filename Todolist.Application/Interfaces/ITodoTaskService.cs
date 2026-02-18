using Todolist.Application.DTOs;

namespace Todolist.Application.Interfaces
{
    public interface ITodoTaskService
    {
        Task<TodoTaskDto> AddTaskAsync(TodoTaskDto taskDto);
        Task<TodoTaskDto?> UpdateTaskAsync(TodoTaskDto taskDto);
        Task<bool> DeleteTaskAsync(int taskId);
        Task<TodoTaskDto?> GetTaskByIdAsync(int taskId);
        //get all tasks with pagination
        Task<IEnumerable<TodoTaskDto>> GetAllTasksPageAsync(int pageNumber, int pageSize);
        Task<IEnumerable<TodoTaskDto>> GetAllTasksAsync();
    }
}