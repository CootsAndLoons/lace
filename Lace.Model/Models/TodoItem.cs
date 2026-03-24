using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Lace.Models;

public partial class TodoItem
{
    public int TaskId { get; set; }
    [Required]
    public string Title { get; set; } = null!;

    public string? Description { get; set; }

    public DateTime? DueDate { get; set; }
    [Required]
    public string Status { get; set; } = null!;
    [Required]
    public DateTime CreatedAt { get; set; }
}
