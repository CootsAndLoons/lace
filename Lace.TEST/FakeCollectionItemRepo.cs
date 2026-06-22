using Lace.BLL;
using Lace.Domain.Todo;

public class FakeCollectionItemRepo : ICollectionItemRepository
{
    private List<CollectionItem> _items = new();

    public Task Insert(CollectionItem item)
    {
        _items.Add(item);
        return Task.CompletedTask;
    }

    public Task<IEnumerable<CollectionItem>> GetItems(int todoListId)
    {
        var result = _items.Where(i => i.TodoListId == todoListId);
        return Task.FromResult(result);
    }

    public Task Delete(int collectionItemId)
    {
        _items.RemoveAll(i => i.CollectionItemId == collectionItemId);
        return Task.CompletedTask;
    }
}
