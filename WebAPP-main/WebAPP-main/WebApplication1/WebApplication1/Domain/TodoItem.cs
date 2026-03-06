namespace WebApplication1.Domain
{
    public class TodoItem 
    {
        public int Id { get; set;}
        public string Title  { get; set;}
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public bool IsCompleted { get; set; } = false;

    }
}
