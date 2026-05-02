using Microsoft.AspNetCore.Mvc;
using SimpleTodoApi.Models;
using SimpleTodoApi.Services;

namespace SimpleTodoApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TodoController : ControllerBase
{
    private readonly TodoService _todoService;

    public TodoController(TodoService todoService)
    {
        _todoService = todoService;
    }

    [HttpGet]
    public ActionResult<List<TodoItem>> GetAll() => Ok(_todoService.GetAll());

    [HttpGet("{id}")]
    public ActionResult<TodoItem> GetById(int id)
    {
        var item = _todoService.GetById(id);
        return item == null ? NotFound() : Ok(item);
    }

    [HttpPost]
    public ActionResult<TodoItem> Create(TodoItem item)
    {
        var created = _todoService.Create(item);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id}")]
    public IActionResult Update(int id, TodoItem item)
    {
        return _todoService.Update(id, item) ? NoContent() : NotFound();
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        return _todoService.Delete(id) ? NoContent() : NotFound();
    }
}