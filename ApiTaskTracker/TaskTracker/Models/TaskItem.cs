using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
namespace TaskTracker.Models
{
    public class TaskItem
    {
        public int Id { get; set; }
        [Required]
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        [JsonConverter(typeof(JsonStringEnumConverter))]
        public Status Status { get; set; } = Status.New;
        [JsonConverter(typeof(JsonStringEnumConverter))]
        public Priority Priority { get; set; } = Priority.Medium;
        public DateTime? DueDate { get; set; }
        public DateTime CreatedAt { get; set; }
    }
    public enum Status
    {
        New,
        InProgress,
        Done
    }
    public enum Priority
    {
        Low,
        Medium,
        High
    }
}
