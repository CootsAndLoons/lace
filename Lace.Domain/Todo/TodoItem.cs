using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Lace.Domain.Todo;

public enum Status
{
    Pending,
    Completed,
    PastDue
}

public class TodoItem
{
    public int TodoTaskId { get; set; }
    [Required]
    public string Title { get; set; } = null!;

    public string? Description { get; set; }

    public DateOnly? DueDate { get; set; }
    public TimeOnly? StartTime { get; set; }
    public TimeOnly? DueTime { get; set; }
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public Status Status { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateOnly? CompletedAt { get; set; }
    public int UserId { get; set; }
    public int? TodoListId { get; set; }
}
