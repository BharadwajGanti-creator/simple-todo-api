using SimpleTodoApi.Models;

namespace SimpleTodoApi.Services;

public class TodoService
{
    private readonly List<TodoItem> _todos = new();
    private int _nextId = 1;

    public List<TodoItem> GetAll() => _todos;

    public TodoItem? GetById(int id) => _todos.FirstOrDefault(t => t.Id == id);

    public TodoItem Create(TodoItem item)
    {
        item.Id = _nextId++;
        item.CreatedAt = DateTime.UtcNow;
        _todos.Add(item);
        return item;
    }

    public bool Update(int id, TodoItem updatedItem)
    {
        var existing = GetById(id);
        if (existing == null) return false;

        existing.Title = updatedItem.Title;
        existing.Description = updatedItem.Description;
        existing.IsCompleted = updatedItem.IsCompleted;
        return true;
    }

    public bool Delete(int id)
    {
        var item = GetById(id);
        if (item == null) return false;
        return _todos.Remove(item);
    }
}