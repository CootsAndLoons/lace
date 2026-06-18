using System;
using System.ComponentModel.DataAnnotations;

namespace Lace.Domain.Todo;

public class CollectionItem
{
    public int CollectionItemId { get; set; }
    [Required]
    public string Title { get; set; } = null!;
    public string? Description { get; set; }
    public TimeSpan? Duration { get; set; }
    public int TodoListId { get; set; }
}
