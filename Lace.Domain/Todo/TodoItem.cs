using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Lace.Domain.Todo;

public enum Status
{
    Pending,
    Completed
}

public partial class TodoItem
{
    public int TodoTaskID { get; set; }
    [Required]
    public string Title { get; set; } = null!;

    public string? Description { get; set; }

    public DateOnly? DueDate { get; set; }
    public TimeOnly? DueTime { get; set; }
    [Required]
    public bool IsAllDay { get; set; }
    [Required]
    public Status Status { get; set; }
    [Required]
    public DateTime CreatedAt { get; set; }
    [Required]
    public int UserID { get; set; }
    public int? TodoListId { get; set; }
}
