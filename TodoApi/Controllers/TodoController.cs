using Microsoft.AspNetCore.Mvc;
using TodoApi.Dtos;
using TodoApi.Interfaces;
using TodoApi.Models;

namespace TodoApi.Controllers
{
    [ApiController]
    [Route("api/todos")]
    public class TodoController: ControllerBase
    {
        private readonly ITodoService _service;

        public TodoController(ITodoService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var todos =await _service.GetAllAsync();

            return Ok(todos);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var todo =await _service.GetByIdAsync(id);

            if (todo == null)
            {
                return NotFound();
            }

            return Ok(todo);
        }

        [HttpPost]
        public async Task<IActionResult>Create(CreateTodoRequest request)
        {
            var todo =
                new Todo
                {
                    Title =request.Title,
                    Description =request.Description,
                    IsCompleted = request.IsCompleted
                };

            var result =await _service.CreateAsync(todo);

            return CreatedAtAction(nameof(GetById),
                new
                {
                    id = result.Id
                },
                result
            );
        }

        [HttpPut("{id}")]
        public async Task<IActionResult>Update(int id,UpdateTodoRequest request)
        {
            var todo =
                new Todo
                {
                    Id = id,Title =request.Title,
                    Description =request.Description,
                    IsCompleted =request.IsCompleted
                };

            var updated =await _service.UpdateAsync(id,todo);

            if (!updated)
            {
                return NotFound();
            }

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult>Delete(int id)
        {
            var deleted =await _service.DeleteAsync(id);

            if (!deleted)
            {
                return NotFound();
            }
            return NoContent();
        }
    }
}