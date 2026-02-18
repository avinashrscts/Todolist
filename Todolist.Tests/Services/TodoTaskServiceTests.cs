using Moq;
using Todolist.Application.DTOs;
using Todolist.Application.Services;
using Todolist.Domain.Entities;
using Todolist.Infrastructure.Interfaces;
using Xunit;

namespace Todolist.Tests.Services
{
    public class TodoTaskServiceTests
    {
        private readonly Mock<ITodoTaskRepository> _mockRepository;
        private readonly TodoTaskService _service;

        public TodoTaskServiceTests()
        {
            _mockRepository = new Mock<ITodoTaskRepository>();
            _service = new TodoTaskService(_mockRepository.Object);
        }

        #region AddTaskAsync Tests

        [Fact]
        public async Task AddTaskAsync_WithValidDto_ReturnsAddedTask()
        {
            // Arrange
            var taskDto = new TodoTaskDto
            {
                Name = "Test Task",
                Description = "Test Description",
                StartDate = DateTime.Now,
                EndDate = DateTime.Now.AddDays(1),
                Status = "Pending",
                TotalEffortRequired = 8
            };

            var todoTask = new TodoTask
            {
                Id = 1,
                Name = taskDto.Name,
                Description = taskDto.Description,
                StartDate = taskDto.StartDate.Value,
                EndDate = taskDto.EndDate.Value,
                Status = taskDto.Status,
                TotalEffortRequired = taskDto.TotalEffortRequired
            };

            _mockRepository.Setup(r => r.AddAsync(It.IsAny<TodoTask>()))
                .ReturnsAsync(todoTask);

            // Act
            var result = await _service.AddTaskAsync(taskDto);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(1, result.Id);
            Assert.Equal("Test Task", result.Name);
            _mockRepository.Verify(r => r.AddAsync(It.IsAny<TodoTask>()), Times.Once);
        }

        [Fact]
        public async Task AddTaskAsync_WhenRepositoryReturnsNull_ThrowsException()
        {
            // Arrange
            var taskDto = new TodoTaskDto
            {
                Name = "Test Task",
                Description = "Test Description",
                Status = "Pending"
            };

            _mockRepository.Setup(r => r.AddAsync(It.IsAny<TodoTask>()))
                .ReturnsAsync((TodoTask)null!);

            // Act & Assert
            await Assert.ThrowsAsync<Exception>(() => _service.AddTaskAsync(taskDto));
        }

        [Fact]
        public async Task AddTaskAsync_WithNullDates_UsesCurrentDateTime()
        {
            // Arrange
            var taskDto = new TodoTaskDto
            {
                Name = "Test Task",
                Description = "Test Description",
                StartDate = null,
                EndDate = null,
                Status = "Pending"
            };

            var todoTask = new TodoTask
            {
                Id = 1,
                Name = taskDto.Name,
                Description = taskDto.Description,
                StartDate = DateTime.Now,
                EndDate = DateTime.Now,
                Status = taskDto.Status,
                TotalEffortRequired = 0
            };

            _mockRepository.Setup(r => r.AddAsync(It.IsAny<TodoTask>()))
                .ReturnsAsync(todoTask);

            // Act
            var result = await _service.AddTaskAsync(taskDto);

            // Assert
            Assert.NotNull(result);
            _mockRepository.Verify(r => r.AddAsync(It.Is<TodoTask>(t =>
                t.StartDate.Date == DateTime.Now.Date &&
                t.EndDate.Date == DateTime.Now.Date)), Times.Once);
        }

        #endregion

        #region GetTaskByIdAsync Tests

        [Fact]
        public async Task GetTaskByIdAsync_WithValidId_ReturnsTask()
        {
            // Arrange
            var todoTask = new TodoTask
            {
                Id = 1,
                Name = "Test Task",
                Description = "Test Description",
                StartDate = DateTime.Now,
                EndDate = DateTime.Now.AddDays(1),
                Status = "Pending",
                TotalEffortRequired = 8
            };

            _mockRepository.Setup(r => r.GetByIdAsync(1))
                .ReturnsAsync(todoTask);

            // Act
            var result = await _service.GetTaskByIdAsync(1);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(1, result.Id);
            Assert.Equal("Test Task", result.Name);
        }

        [Fact]
        public async Task GetTaskByIdAsync_WithInvalidId_ReturnsNull()
        {
            // Arrange
            _mockRepository.Setup(r => r.GetByIdAsync(It.IsAny<int>()))
                .ReturnsAsync((TodoTask)null!);

            // Act
            var result = await _service.GetTaskByIdAsync(999);

            // Assert
            Assert.Null(result);
        }

        #endregion

        #region GetAllTasksAsync Tests

        [Fact]
        public async Task GetAllTasksAsync_ReturnsAllTasks()
        {
            // Arrange
            var tasks = new List<TodoTask>
            {
                new TodoTask { Id = 1, Name = "Task 1", Description = "Desc 1", Status = "Pending", StartDate = DateTime.Now, EndDate = DateTime.Now.AddDays(1) },
                new TodoTask { Id = 2, Name = "Task 2", Description = "Desc 2", Status = "In Progress", StartDate = DateTime.Now, EndDate = DateTime.Now.AddDays(2) },
                new TodoTask { Id = 3, Name = "Task 3", Description = "Desc 3", Status = "Completed", StartDate = DateTime.Now, EndDate = DateTime.Now.AddDays(3) }
            };

            _mockRepository.Setup(r => r.GetAllAsync())
                .ReturnsAsync(tasks);

            // Act
            var result = await _service.GetAllTasksAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Equal(3, result.Count());
            _mockRepository.Verify(r => r.GetAllAsync(), Times.Once);
        }

        [Fact]
        public async Task GetAllTasksAsync_WithEmptyList_ReturnsEmptyEnumerable()
        {
            // Arrange
            _mockRepository.Setup(r => r.GetAllAsync())
                .ReturnsAsync(new List<TodoTask>());

            // Act
            var result = await _service.GetAllTasksAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Empty(result);
        }

        #endregion

        #region UpdateTaskAsync Tests

        [Fact]
        public async Task UpdateTaskAsync_WithValidDto_UpdatesTask()
        {
            // Arrange
            var taskDto = new TodoTaskDto
            {
                Id = 1,
                Name = "Updated Task",
                Description = "Updated Description",
                Status = "In Progress"
            };

            var existingTask = new TodoTask
            {
                Id = 1,
                Name = "Old Task",
                Description = "Old Description",
                Status = "Pending",
                StartDate = DateTime.Now,
                EndDate = DateTime.Now.AddDays(1)
            };

            _mockRepository.Setup(r => r.GetByIdAsync(1))
                .ReturnsAsync(existingTask);

            _mockRepository.Setup(r => r.UpdateAsync(It.IsAny<TodoTask>()))
                .Returns(Task.CompletedTask);

            // Act
            var result = await _service.UpdateTaskAsync(taskDto);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Updated Task", result.Name);
            Assert.Equal("Updated Description", result.Description);
            _mockRepository.Verify(r => r.UpdateAsync(It.IsAny<TodoTask>()), Times.Once);
        }

        [Fact]
        public async Task UpdateTaskAsync_WithNonExistentId_ReturnsNull()
        {
            // Arrange
            var taskDto = new TodoTaskDto { Id = 999, Name = "Test" };

            _mockRepository.Setup(r => r.GetByIdAsync(999))
                .ReturnsAsync((TodoTask)null!);

            // Act
            var result = await _service.UpdateTaskAsync(taskDto);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task UpdateTaskAsync_WithPartialUpdate_KeepsExistingValues()
        {
            // Arrange
            var taskDto = new TodoTaskDto
            {
                Id = 1,
                Name = "", // Empty, should keep existing
                Description = "", // Empty, should keep existing
                Status = "Completed"
            };

            var existingTask = new TodoTask
            {
                Id = 1,
                Name = "Original Name",
                Description = "Original Description",
                Status = "Pending",
                StartDate = DateTime.Now,
                EndDate = DateTime.Now.AddDays(1),
                TotalEffortRequired = 5
            };

            _mockRepository.Setup(r => r.GetByIdAsync(1))
                .ReturnsAsync(existingTask);

            _mockRepository.Setup(r => r.UpdateAsync(It.IsAny<TodoTask>()))
                .Returns(Task.CompletedTask);

            // Act
            var result = await _service.UpdateTaskAsync(taskDto);

            // Assert
            Assert.Equal("Original Name", result.Name);
            Assert.Equal("Original Description", result.Description);
            Assert.Equal("Completed", result.Status);
        }

        #endregion

        #region DeleteTaskAsync Tests

        [Fact]
        public async Task DeleteTaskAsync_WithValidId_DeletesTask()
        {
            // Arrange
            var todoTask = new TodoTask { Id = 1, Name = "Test Task", Status = "Pending", StartDate = DateTime.Now, EndDate = DateTime.Now };

            _mockRepository.Setup(r => r.GetByIdAsync(1))
                .ReturnsAsync(todoTask);

            _mockRepository.Setup(r => r.DeleteAsync(1))
                .Returns(Task.CompletedTask);

            // Act
            var result = await _service.DeleteTaskAsync(1);

            // Assert
            Assert.True(result);
            _mockRepository.Verify(r => r.DeleteAsync(1), Times.Once);
        }

        [Fact]
        public async Task DeleteTaskAsync_WithInvalidId_ReturnsFalse()
        {
            // Arrange
            _mockRepository.Setup(r => r.GetByIdAsync(999))
                .ReturnsAsync((TodoTask)null!);

            // Act
            var result = await _service.DeleteTaskAsync(999);

            // Assert
            Assert.False(result);
        }

        #endregion

        #region GetAllTasksPageAsync Tests

        [Fact]
        public async Task GetAllTasksPageAsync_WithValidPageNumber_ReturnsPaginatedTasks()
        {
            // Arrange
            var tasks = new List<TodoTask>
            {
                new TodoTask { Id = 1, Name = "Task 1", Status = "Pending", StartDate = DateTime.Now, EndDate = DateTime.Now },
                new TodoTask { Id = 2, Name = "Task 2", Status = "Pending", StartDate = DateTime.Now, EndDate = DateTime.Now },
                new TodoTask { Id = 3, Name = "Task 3", Status = "Pending", StartDate = DateTime.Now, EndDate = DateTime.Now },
                new TodoTask { Id = 4, Name = "Task 4", Status = "Pending", StartDate = DateTime.Now, EndDate = DateTime.Now }
            };

            _mockRepository.Setup(r => r.GetAllAsync())
                .ReturnsAsync(tasks);

            // Act
            var result = await _service.GetAllTasksPageAsync(1, 2);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, result.Count());
        }

        #endregion
    }
}