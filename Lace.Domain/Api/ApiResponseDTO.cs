using System.Text.Json.Serialization;

namespace Lace.Domain.Api;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum UserIntent
{
    CreateTasks,
    CreateCollection,
    CreateAndApplyCollection
}

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum TaskType
{
    Simple,
    Scheduled
}

public class ApiTaskDTO
{
    public string Title { get; set; } = null!;
    public string? Description { get; set; }
    public TaskType Type { get; set; }
    public string? Date { get; set; }
    public string? StartTime { get; set; }
    public string? EndTime { get; set; }
}

public class ApiCollectionEntryDTO
{
    public string Title { get; set; } = null!;
    public string? Description { get; set; }
    public int? DurationMinutes { get; set; }
}

public class ApiCollectionDTO
{
    public string Name { get; set; } = null!;
    public List<ApiCollectionEntryDTO> Items { get; set; } = new();
    public string? ApplyDate { get; set; }
    public string? ApplyStartTime { get; set; }
}

public class ApiResponseDTO
{
    public UserIntent Intent { get; set; }
    public List<ApiTaskDTO>? Tasks { get; set; }
    public ApiCollectionDTO? Collection { get; set; }
}
