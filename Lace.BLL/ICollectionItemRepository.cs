using Lace.Domain.Todo;

namespace Lace.BLL;

public interface ICollectionItemRepository
{
    Task Insert(CollectionItem item);
    Task<IEnumerable<CollectionItem>> GetItems(int todoListId);
    Task Delete(int collectionItemId);
}
