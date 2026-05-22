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
        var newItem = new TodoItem { TodoTaskID = 1, Title = "Buy groceries", UserID = 1 };

        // Act
        await _service.Insert(newItem);

        // Assert
        var results = await _service.GetTasks(1);
        Assert.AreEqual(1, results.Count());
        Assert.AreEqual("Buy groceries", results.First().Title);
    }
    [TestMethod]
    public async Task GetAllTasksForUserTest()
    {
        //Arrange

        await _service.Insert(new TodoItem { TodoTaskID = 1, Title = "User 1 Task", UserID = 1 });
        await _service.Insert(new TodoItem { TodoTaskID = 2, Title = "User 2 Task", UserID = 2 });
        await _service.Insert(new TodoItem { TodoTaskID = 3, Title = "User 1 Second Task", UserID = 1 });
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
        await _service.Insert(new TodoItem { TodoTaskID = 1, Title = "First Task", UserID = 1 });
        await _service.Insert(new TodoItem { TodoTaskID = 2, Title = "Second Task", UserID = 1 });

        // Act
        var result = await _service.GetTodoItem(2);

        // Assert
        Assert.IsNotNull(result);
        Assert.AreEqual("Second Task", result.Title);
        Assert.AreEqual(2, result.TodoTaskID);
    }

    [TestMethod]
    public async Task GetTodoItem_ReturnsNullWhenNotFound()
    {
        // Arrange
        await _service.Insert(new TodoItem { TodoTaskID = 1, Title = "First Task", UserID = 1 });

        // Act
        var result = await _service.GetTodoItem(99);

        // Assert
        Assert.IsNull(result);
    }

    [TestMethod]
    public async Task UpdateTodoItem_ChangesTitle()
    {
        // Arrange
        await _service.Insert(new TodoItem { TodoTaskID = 1, Title = "Old Title", UserID = 1 });

        // Act
        await _service.Update(new TodoItem { TodoTaskID = 1, Title = "New Title", UserID = 1 });
        var result = await _service.GetTodoItem(1);

        // Assert
        Assert.IsNotNull(result);
        Assert.AreEqual("New Title", result.Title);
    }

}
