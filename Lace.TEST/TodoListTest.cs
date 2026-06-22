using Lace.Domain.Todo;

namespace Lace.TEST;

[TestClass]
public sealed class TodoListTest
{
    private FakeTodoListRepo _listRepo;
    private FakeCollectionItemRepo _collectionRepo;
    private FakeTodoItemRepo _todoItemRepo;
    private TodoListService _service;

    [TestInitialize]
    public void Setup()
    {
        _listRepo = new FakeTodoListRepo();
        _collectionRepo = new FakeCollectionItemRepo();
        _todoItemRepo = new FakeTodoItemRepo();
        _service = new TodoListService(_listRepo, _collectionRepo, _todoItemRepo);
    }

    [TestMethod]
    public async Task InsertList_ReturnsId()
    {
        // Arrange
        var list = new TodoList { Name = "Morning routine", UserId = 1 };

        // Act
        var id = await _service.Insert(list);

        // Assert
        Assert.IsTrue(id > 0);
    }

    [TestMethod]
    public async Task GetLists_ReturnsOnlyUserLists()
    {
        // Arrange
        await _service.Insert(new TodoList { Name = "User 1 list", UserId = 1 });
        await _service.Insert(new TodoList { Name = "User 2 list", UserId = 2 });
        await _service.Insert(new TodoList { Name = "User 1 second list", UserId = 1 });

        // Act
        var results = (await _service.GetLists(1)).ToList();

        // Assert
        Assert.AreEqual(2, results.Count);
    }

    [TestMethod]
    public async Task Rename_WithUniqueName_ReturnsTrue()
    {
        // Arrange
        var id = await _service.Insert(new TodoList { Name = "Old name", UserId = 1 });

        // Act
        var result = await _service.Rename(id, "New name");

        // Assert
        Assert.IsTrue(result);
    }

    [TestMethod]
    public async Task Rename_WithDuplicateName_ReturnsFalse()
    {
        // Arrange
        await _service.Insert(new TodoList { Name = "Taken name", UserId = 1 });
        var id = await _service.Insert(new TodoList { Name = "Other list", UserId = 1 });

        // Act
        var result = await _service.Rename(id, "Taken name");

        // Assert
        Assert.IsFalse(result);
    }

    [TestMethod]
    public async Task DeleteList_RemovesList()
    {
        // Arrange
        var id = await _service.Insert(new TodoList { Name = "To delete", UserId = 1 });

        // Act
        await _service.DeleteList(id);
        var results = (await _service.GetLists(1)).ToList();

        // Assert
        Assert.AreEqual(0, results.Count);
    }

    [TestMethod]
    public async Task AddAndGetCollectionItems()
    {
        // Arrange
        var listId = await _service.Insert(new TodoList { Name = "Workout", UserId = 1 });
        await _service.AddCollectionItem(new CollectionItem { CollectionItemId = 1, Title = "Warm up", TodoListId = listId });
        await _service.AddCollectionItem(new CollectionItem { CollectionItemId = 2, Title = "Run", TodoListId = listId });

        // Act
        var items = (await _service.GetCollectionItems(listId)).ToList();

        // Assert
        Assert.AreEqual(2, items.Count);
    }

    [TestMethod]
    public async Task DeleteCollectionItem_RemovesItem()
    {
        // Arrange
        var listId = await _service.Insert(new TodoList { Name = "Workout", UserId = 1 });
        await _service.AddCollectionItem(new CollectionItem { CollectionItemId = 1, Title = "Warm up", TodoListId = listId });

        // Act
        await _service.DeleteCollectionItem(1);
        var items = (await _service.GetCollectionItems(listId)).ToList();

        // Assert
        Assert.AreEqual(0, items.Count);
    }
}
