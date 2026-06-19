using Lace.BLL;
using Lace.Domain.Todo;

public class TodoListService
{
    private readonly ITodoListRepository _todoListRepository;
    private readonly ICollectionItemRepository _collectionItemRepository;
    private readonly ITodoItemRepository _todoItemRepository;

    public TodoListService(
        ITodoListRepository todoListRepository,
        ICollectionItemRepository collectionItemRepository,
        ITodoItemRepository todoItemRepository)
    {
        _todoListRepository = todoListRepository;
        _collectionItemRepository = collectionItemRepository;
        _todoItemRepository = todoItemRepository;
    }

    public async Task<int> Insert(TodoList todoList)
    {
        return await _todoListRepository.Insert(todoList);
    }

    public async Task<IEnumerable<TodoList>> GetLists(int UserId)
    {
        return await _todoListRepository.GetAllLists(UserId);
    }

    public async Task<bool> Rename(int ListId, string newName)
    {
        if (await _todoListRepository.CheckName(newName) > 0)
        {
            return false;
        }

        await _todoListRepository.Rename(ListId, newName);
        return true;
    }

    public async Task DeleteList(int listId)
    {
        await _todoListRepository.Delete(listId);
    }

    public async Task AddCollectionItem(CollectionItem item)
    {
        await _collectionItemRepository.Insert(item);
    }

    public async Task<IEnumerable<CollectionItem>> GetCollectionItems(int todoListId)
    {
        return await _collectionItemRepository.GetItems(todoListId);
    }

    public async Task DeleteCollectionItem(int collectionItemId)
    {
        await _collectionItemRepository.Delete(collectionItemId);
    }

    public async Task ApplyCollectionToDate(int todoListId, DateOnly date, TimeOnly? startTime, int userId)
    {
        var items = (await _collectionItemRepository.GetItems(todoListId)).ToList();

        var withDuration = items.Where(i => i.Duration.HasValue).ToList();
        var withoutDuration = items.Where(i => !i.Duration.HasValue).ToList();

        var clock = startTime;

        foreach (var item in withDuration)
        {
            var task = new TodoItem
            {
                Title = item.Title,
                Description = item.Description,
                DueDate = date,
                Status = Status.Pending,
                CreatedAt = DateTime.Now,
                UserId = userId,
            };

            if (clock.HasValue && item.Duration.HasValue)
            {
                task.StartTime = clock.Value;
                task.DueTime = clock.Value.Add(item.Duration.Value);
                clock = task.DueTime;
            }

            await _todoItemRepository.Insert(task);
        }

        foreach (var item in withoutDuration)
        {
            var task = new TodoItem
            {
                Title = item.Title,
                Description = item.Description,
                DueDate = date,
                Status = Status.Pending,
                CreatedAt = DateTime.Now,
                UserId = userId,
            };

            await _todoItemRepository.Insert(task);
        }
    }
}
