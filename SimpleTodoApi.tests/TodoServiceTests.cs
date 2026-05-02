using Xunit;
using SimpleTodoApi.Models;
using SimpleTodoApi.Services;

namespace SimpleTodoApi.tests;

public class TodoServiceTests
{
    [Fact]
    public void Create_AddsTodoItem_ReturnsItemWithId()
    {
        var service = new TodoService();
        var item = new TodoItem { Title = "Test Task", Description = "Test description" };

        var result = service.Create(item);

        Assert.NotNull(result);
        Assert.Equal(1, result.Id);
        Assert.Equal("Test Task", result.Title);
        Assert.True(result.CreatedAt <= DateTime.UtcNow);
    }

    [Fact]
    public void GetById_ExistingId_ReturnsCorrectItem()
    {
        var service = new TodoService();
        var created = service.Create(new TodoItem { Title = "Test" });

        var result = service.GetById(created.Id);

        Assert.NotNull(result);
        Assert.Equal(created.Id, result.Id);
        Assert.Equal("Test", result.Title);
    }

    [Fact]
    public void GetById_NonExistingId_ReturnsNull()
    {
        var service = new TodoService();

        var result = service.GetById(999);

        Assert.Null(result);
    }

    [Fact]
    public void Update_ExistingItem_ReturnsTrue_UpdatesValues()
    {
        var service = new TodoService();
        var created = service.Create(new TodoItem { Title = "Original" });
        var updated = new TodoItem { Title = "Updated", IsCompleted = true };

        var result = service.Update(created.Id, updated);

        Assert.True(result);
        var retrieved = service.GetById(created.Id);
        Assert.Equal("Updated", retrieved!.Title);
        Assert.True(retrieved.IsCompleted);
    }

    [Fact]
    public void Delete_ExistingItem_ReturnsTrue_RemovesItem()
    {
        var service = new TodoService();
        var created = service.Create(new TodoItem { Title = "To Delete" });

        var deleteResult = service.Delete(created.Id);
        var retrieveResult = service.GetById(created.Id);

        Assert.True(deleteResult);
        Assert.Null(retrieveResult);
    }

    [Fact]
    public void Delete_NonExistingItem_ReturnsFalse()
    {
        var service = new TodoService();

        var result = service.Delete(999);

        Assert.False(result);
    }

    [Fact]
    public void GetAll_MultipleItems_ReturnsAllItems()
    {
        var service = new TodoService();
        service.Create(new TodoItem { Title = "Task 1" });
        service.Create(new TodoItem { Title = "Task 2" });
        service.Create(new TodoItem { Title = "Task 3" });

        var result = service.GetAll();

        Assert.Equal(3, result.Count);
    }
}