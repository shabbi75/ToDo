using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;
using TodoApi.Models;
using TodoApi.Services;

namespace TodoApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TodosController : ControllerBase
    {
        private readonly ITodoRepository _repo;

        public TodosController(ITodoRepository repo)
        {
            _repo = repo;
        }

        // GET: /api/Todos
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var items = await _repo.GetAllAsync();
            return Ok(items);
        }

        // POST: /api/Todos
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] TodoItemCreateDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto?.Title))
                return BadRequest("Title is required.");

            var item = await _repo.AddAsync(dto.Title.Trim());
            return CreatedAtAction(nameof(Get), new { id = item.Id }, item);
        }

        // DELETE: /api/Todos/{id}
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var deleted = await _repo.DeleteAsync(id);
            if (!deleted) return NotFound();
            return NoContent();
        }
    }

    public record TodoItemCreateDto
    {
        public string Title { get; init; } = string.Empty;
    }

}
