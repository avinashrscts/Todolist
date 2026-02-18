using Microsoft.EntityFrameworkCore;
using Todolist.Domain.Entities;
using Todolist.Infrastructure.Data;
using Todolist.Infrastructure.Repositories;
using Xunit;

namespace Todolist.Tests.Repositories
{
    public class TodoTaskRepositoryTests : IDisposable
    {
        private readonly DbContextOptions<TodolistDbContext> _options;
        private readonly TodolistDbContext _context;
        private readonly TodoTaskRepository _repository;

        public TodoTaskRepositoryTests()
        {
            _options = new DbContextOptionsBuilder<TodolistDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            _context = new TodolistDbContext(_options);
            _repository = new TodoTaskRepository(_context);
        }

        #region AddAsync Tests

        [Fact]
        public async Task AddAsync_WithValidTask_AddsTaskToDatabase()
        {
            // Arrange
            var task = new TodoTask
            {
                Name = "Test Task",
                Description = "Test Description",
                StartDate = DateTime.Now,
                EndDate = DateTime.Now.AddDays(1),
                Status = "Pending",
                TotalEffortRequired = 8
            };

            // Act
            var result = await _repository.AddAsync(task);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            var savedTask = await _context.TodoTasks.FirstOrDefaultAsync(t => t.Id == result.Id);
            Assert.NotNull(savedTask);
            Assert.Equal("Test Task", savedTask.Name);
        }

        #endregion

        #region GetByIdAsync Tests

        [Fact]
        public async Task GetByIdAsync_WithValidId_ReturnsTask()
        {
            // Arrange
            var task = new TodoTask
            {
                Name = "Test Task",
                Description = "Test Description",
                StartDate = DateTime.Now,
                EndDate = DateTime.Now.AddDays(1),
                Status = "Pending",
                TotalEffortRequired = 8
            };
            await _repository.AddAsync(task);

            // Act
            var result = await _repository.GetByIdAsync(task.Id);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Test Task", result.Name);
        }

        [Fact]
        public async Task GetByIdAsync_WithInvalidId_ReturnsNull()
        {
            // Act
            var result = await _repository.GetByIdAsync(999);

            // Assert
            Assert.Null(result);
        }

        #endregion

        #region GetAllAsync Tests

        [Fact]
        public async Task GetAllAsync_ReturnsAllTasks()
        {
            // Arrange
            var tasks = new List<TodoTask>
            {
                new TodoTask { Name = "Task 1", Description = "Desc 1", Status = "Pending", StartDate = DateTime.Now, EndDate = DateTime.Now.AddDays(1) },
                new TodoTask { Name = "Task 2", Description = "Desc 2", Status = "In Progress", StartDate = DateTime.Now, EndDate = DateTime.Now.AddDays(2) },
                new TodoTask { Name = "Task 3", Description = "Desc 3", Status = "Completed", StartDate = DateTime.Now, EndDate = DateTime.Now.AddDays(3) }
            };

            foreach (var task in tasks)
            {
                await _repository.AddAsync(task);
            }

            // Act
            var result = await _repository.GetAllAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Equal(3, result.Count());
        }

        [Fact]
        public async Task GetAllAsync_WithNoTasks_ReturnsEmptyList()
        {
            // Act
            var result = await _repository.GetAllAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Empty(result);
        }

        #endregion

        #region UpdateAsync Tests

        [Fact]
        public async Task UpdateAsync_WithValidTask_UpdatesTaskInDatabase()
        {
            // Arrange
            var task = new TodoTask
            {
                Name = "Original Task",
                Description = "Original Description",
                StartDate = DateTime.Now,
                EndDate = DateTime.Now.AddDays(1),
                Status = "Pending",
                TotalEffortRequired = 8
            };
            var addedTask = await _repository.AddAsync(task);

            addedTask.Name = "Updated Task";
            addedTask.Status = "Completed";

            // Act
            await _repository.UpdateAsync(addedTask);

            // Assert
            var updatedTask = await _repository.GetByIdAsync(addedTask.Id);
            Assert.NotNull(updatedTask);
            Assert.Equal("Updated Task", updatedTask.Name);
            Assert.Equal("Completed", updatedTask.Status);
        }

        #endregion

        #region DeleteAsync Tests

        [Fact]
        public async Task DeleteAsync_WithValidId_DeletesTaskFromDatabase()
        {
            // Arrange
            var task = new TodoTask
            {
                Name = "Test Task",
                Description = "Test Description",
                StartDate = DateTime.Now,
                EndDate = DateTime.Now.AddDays(1),
                Status = "Pending",
                TotalEffortRequired = 8
            };
            var addedTask = await _repository.AddAsync(task);

            // Act
            await _repository.DeleteAsync(addedTask.Id);

            // Assert
            var deletedTask = await _repository.GetByIdAsync(addedTask.Id);
            Assert.Null(deletedTask);
        }

        #endregion

        public void Dispose()
        {
            _context?.Dispose();
        }
    }
}