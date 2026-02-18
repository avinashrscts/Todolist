using Microsoft.AspNetCore.Mvc;
using Todolist.Application.DTOs;
using Todolist.Application.Interfaces;

namespace Todolist.Api.Controllers
{
    [ApiController]

    [Route("api/[controller]")]
    public class TodoListController : Controller
    {
        private readonly ITodoTaskService _todoTaskService;

        public TodoListController(ITodoTaskService todoTaskService)
        {
            _todoTaskService = todoTaskService;
        }

        [HttpPost]
        [Route("/add-list")]
        public async Task<IActionResult> Create([FromBody] TodoTaskDto todoTaskDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var result = await _todoTaskService.AddTaskAsync(todoTaskDto);

            return CreatedAtAction(nameof(Create), new { id = result.Id }, result);
        }

        [HttpGet]
        [Route("/list/all")]
        public async Task<IEnumerable<TodoTaskDto>> AllTask()
        {
            var tasks = await _todoTaskService.GetAllTasksAsync();
            return tasks;
        }

        [HttpGet]
        [Route("/list/{id}")]
        public async Task<IActionResult> GetTaskById(int id)
        {
            var task = await _todoTaskService.GetTaskByIdAsync(id);
            if (task == null)
            {
                return NotFound();
            }
            return Ok(task);
        }

        [HttpPut]
        [Route("/update/{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] TodoTaskDto todoTaskDto)
        {
            if (id != todoTaskDto.Id)
            {
                return BadRequest("task id mismatch");
            }

            var update = await _todoTaskService.UpdateTaskAsync(todoTaskDto);
            if (update == null)
                return NotFound();
            return Ok(update);
        }
    }
}
