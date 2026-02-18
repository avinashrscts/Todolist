using Microsoft.AspNetCore.Mvc;
using Moq;
using Todolist.Api.Controllers;
using Todolist.Application.DTOs;
using Todolist.Application.Interfaces;
using Xunit;

namespace Todolist.Tests.Controllers
{
    public class TodoListControllerTests
    {
        private readonly Mock<ITodoTaskService> _mockService;
        private readonly TodoListController _controller;

        public TodoListControllerTests()
        {
            _mockService = new Mock<ITodoTaskService>();
            _controller = new TodoListController(_mockService.Object);
        }

        #region Create Tests

        [Fact]
        public async Task Create_WithValidDto_ReturnsCreatedAtAction()
        {
            // Arrange
            var taskDto = new TodoTaskDto
            {
                Id = 1,
                Name = "Test Task",
                Description = "Test Description",
                StartDate = DateTime.Now,
                EndDate = DateTime.Now.AddDays(1),
                Status = "Pending",
                TotalEffortRequired = 8
            };

            _mockService.Setup(s => s.AddTaskAsync(It.IsAny<TodoTaskDto>()))
                .ReturnsAsync(taskDto);

            // Act
            var result = await _controller.Create(taskDto);

            // Assert
            var createdResult = Assert.IsType<CreatedAtActionResult>(result);
            Assert.Equal(nameof(TodoListController.Create), createdResult.ActionName);
            Assert.Equal(taskDto.Id, ((TodoTaskDto)createdResult.Value!).Id);
        }

        [Fact]
        public async Task Create_WithInvalidModel_ReturnsBadRequest()
        {
            // Arrange
            var taskDto = new TodoTaskDto();
            _controller.ModelState.AddModelError("Name", "Required");

            // Act
            var result = await _controller.Create(taskDto);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result);
        }

        #endregion

        #region AllTask Tests

        [Fact]
        public async Task AllTask_ReturnsAllTasks()
        {
            // Arrange
            var tasks = new List<TodoTaskDto>
            {
                new TodoTaskDto { Id = 1, Name = "Task 1", Description = "Desc 1", Status = "Pending", StartDate = DateTime.Now, EndDate = DateTime.Now.AddDays(1) },
                new TodoTaskDto { Id = 2, Name = "Task 2", Description = "Desc 2", Status = "In Progress", StartDate = DateTime.Now, EndDate = DateTime.Now.AddDays(2) }
            };

            _mockService.Setup(s => s.GetAllTasksAsync())
                .ReturnsAsync(tasks);

            // Act
            var result = await _controller.AllTask();

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, result.Count());
        }

        #endregion

        #region GetTaskById Tests

        [Fact]
        public async Task GetTaskById_WithValidId_ReturnsOkWithTask()
        {
            // Arrange
            var taskDto = new TodoTaskDto
            {
                Id = 1,
                Name = "Test Task",
                Description = "Test Description",
                Status = "Pending",
                StartDate = DateTime.Now,
                EndDate = DateTime.Now.AddDays(1)
            };

            _mockService.Setup(s => s.GetTaskByIdAsync(1))
                .ReturnsAsync(taskDto);

            // Act
            var result = await _controller.GetTaskById(1);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnedDto = Assert.IsType<TodoTaskDto>(okResult.Value);
            Assert.Equal(1, returnedDto.Id);
        }

        [Fact]
        public async Task GetTaskById_WithInvalidId_ReturnsNotFound()
        {
            // Arrange
            _mockService.Setup(s => s.GetTaskByIdAsync(It.IsAny<int>()))
                .ReturnsAsync((TodoTaskDto)null!);

            // Act
            var result = await _controller.GetTaskById(999);

            // Assert
            Assert.IsType<NotFoundResult>(result);
        }

        #endregion

        #region Update Tests

        [Fact]
        public async Task Update_WithValidIdAndDto_ReturnsOkWithUpdatedTask()
        {
            // Arrange
            var taskDto = new TodoTaskDto
            {
                Id = 1,
                Name = "Updated Task",
                Description = "Updated Description",
                Status = "Completed",
                StartDate = DateTime.Now,
                EndDate = DateTime.Now.AddDays(1)
            };

            _mockService.Setup(s => s.UpdateTaskAsync(It.IsAny<TodoTaskDto>()))
                .ReturnsAsync(taskDto);

            // Act
            var result = await _controller.Update(1, taskDto);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnedDto = Assert.IsType<TodoTaskDto>(okResult.Value);
            Assert.Equal("Updated Task", returnedDto.Name);
        }

        [Fact]
        public async Task Update_WithMismatchedIds_ReturnsBadRequest()
        {
            // Arrange
            var taskDto = new TodoTaskDto { Id = 1 };

            // Act
            var result = await _controller.Update(2, taskDto);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result);
        }

        [Fact]
        public async Task Update_WithNonExistentId_ReturnsNotFound()
        {
            // Arrange
            var taskDto = new TodoTaskDto { Id = 999 };

            _mockService.Setup(s => s.UpdateTaskAsync(It.IsAny<TodoTaskDto>()))
                .ReturnsAsync((TodoTaskDto)null!);

            // Act
            var result = await _controller.Update(999, taskDto);

            // Assert
            Assert.IsType<NotFoundResult>(result);
        }

        #endregion
    }
}