namespace ASPCoreAPICRUD.Models
{
    public class ToDoRequest
    {
        public string Title { get; set; } = string.Empty;
        public bool IsCompleted { get; set; }
    }
}
