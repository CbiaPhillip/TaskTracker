using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using TaskTracker.Models;


public interface ITaskDto
{
    string? Title { get; }
    string? Description { get; }
    Status? Status { get; }
    Priority? Priority { get; }
    DateTime? DueDate { get; }
}


public class TaskCreateDto : ITaskDto
{
    public string? Title { get; set; }
    public string? Description { get; set; }


    [JsonConverter(typeof(JsonStringEnumConverter))]
    public Status? Status { get; set; }


    [JsonConverter(typeof(JsonStringEnumConverter))]
    public Priority? Priority { get; set; }


    // Expect ISO-8601; model-binding will try to parse into DateTime
    public DateTime? DueDate { get; set; }
}


public class TaskUpdateDto : TaskCreateDto { }