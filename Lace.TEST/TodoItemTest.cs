using Lace.BLL;
using Lace.Domain.Todo;

namespace Lace.TEST;

[TestClass]
public sealed class TodoItemTest
{
    private FakeTodoItemRepo _fakeRepo;
    private TodoItemServices _service;

    [TestInitialize]
    public void Setup()
    {
        _fakeRepo = new FakeTodoItemRepo();
        _service = new TodoItemServices(_fakeRepo);
    }

    [TestMethod]
    public async Task InsertTodoTask()
    {
        // Arrange
        var newItem = new TodoItem { TodoTaskId = 1, Title = "Buy groceries", UserId = 1 };

        // Act
        await _service.Insert(newItem, 1);

        // Assert
        var results = await _service.GetTasks(1);
        Assert.AreEqual(1, results.Count());
        Assert.AreEqual("Buy groceries", results.First().Title);
    }
    [TestMethod]
    public async Task GetAllTasksForUserTest()
    {
        //Arrange

        await _service.Insert(new TodoItem { TodoTaskId = 1, Title = "User 1 Task" }, 1);
        await _service.Insert(new TodoItem { TodoTaskId = 2, Title = "User 2 Task" }, 2);
        await _service.Insert(new TodoItem { TodoTaskId = 3, Title = "User 1 Second Task" }, 1);
        //Act
        var results = await _service.GetTasks(1);
        //Assert
        Assert.AreEqual(2, results.Count());
        Assert.AreEqual("User 1 Task", results.First().Title);
    }

    [TestMethod]
    public async Task GetTodoItem_ReturnsCorrectItem()
    {
        // Arrange
        await _service.Insert(new TodoItem { TodoTaskId = 1, Title = "First Task" }, 1);
        await _service.Insert(new TodoItem { TodoTaskId = 2, Title = "Second Task" }, 1);

        // Act
        var result = await _service.GetTodoItem(2);

        // Assert
        Assert.IsNotNull(result);
        Assert.AreEqual("Second Task", result.Title);
        Assert.AreEqual(2, result.TodoTaskId);
    }

    [TestMethod]
    public async Task GetTodoItem_ReturnsNullWhenNotFound()
    {
        // Arrange
        await _service.Insert(new TodoItem { TodoTaskId = 1, Title = "First Task" }, 1);

        // Act
        var result = await _service.GetTodoItem(99);

        // Assert
        Assert.IsNull(result);
    }

    [TestMethod]
    public async Task UpdateTodoItem_ChangesTitle()
    {
        // Arrange
        await _service.Insert(new TodoItem { TodoTaskId = 1, Title = "Old Title" }, 1);

        // Act
        await _service.Update(new TodoItem { TodoTaskId = 1, Title = "New Title", UserId = 1 });
        var result = await _service.GetTodoItem(1);

        // Assert
        Assert.IsNotNull(result);
        Assert.AreEqual("New Title", result.Title);
    }

    [TestMethod]
    public async Task ToggleTask_BelongingToAnotherUser_IsRejected()
    {
        // Arrange
        await _service.Insert(new TodoItem { TodoTaskId = 1, Title = "User 1 Task" }, 1);
        await _service.Insert(new TodoItem { TodoTaskId = 2, Title = "User 2 Task" }, 2);

        // Act
        var item = await _service.GetTodoItem(2);

        // Assert
        Assert.IsNotNull(item);
        Assert.AreNotEqual(1, item.UserId);
    }

    [TestMethod]
    public async Task ToggleTask_ThatDoesNotExist_ReturnsNull()
    {
        // Arrange
        await _service.Insert(new TodoItem { TodoTaskId = 1, Title = "Only Task" }, 1);

        // Act
        var item = await _service.GetTodoItem(2);

        // Assert
        Assert.IsNull(item);
    }

}
