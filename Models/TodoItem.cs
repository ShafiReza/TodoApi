namespace TodoApi.Models
{
    public class TodoItem
    {
        public int Id { get; set; }          // Unique ID
        public string Title { get; set; }    // Task title
        public bool IsCompleted { get; set; } // Status
    }
}
