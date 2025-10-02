using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TodoApi.Models;
using TodoApi.Repositories;

namespace TodoApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TodoController : ControllerBase
    {
        [HttpGet]
        public ActionResult<IEnumerable<TodoItem>> GetAll()
        {
            return Ok(TodoRepository.GetAll());
        }

        [HttpGet("{id}")]
        public ActionResult<TodoItem> GetById(int id)
        {
            var todo = TodoRepository.GetById(id);
            if (todo == null) return NotFound();
            return Ok(todo);
        }

        [HttpPost]
        public ActionResult<TodoItem> Create(TodoItem todo)
        {
            TodoRepository.Add(todo);
            return CreatedAtAction(nameof(GetById), new { id = todo.Id }, todo);
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, TodoItem todo)
        {
            if (id != todo.Id) return BadRequest();

            var existing = TodoRepository.GetById(id);
            if (existing == null) return NotFound();

            TodoRepository.Update(todo);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var existing = TodoRepository.GetById(id);
            if (existing == null) return NotFound();

            TodoRepository.Delete(id);
            return NoContent();
        }
    }
}
