namespace ASPCoreAPICRUD.Models
{
    public class TodoModel
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public bool IsCompleted { get; set; }

        public TodoModel() { }
        public TodoModel(ToDoRequest request)
        {
            this.Title = request.Title;
            this.IsCompleted = request.IsCompleted;
        }
        public TodoModel(int id, string title, bool isCompleted)
        {
            Id = id;
            Title = title;
            IsCompleted = isCompleted;
        }

        public void UpdateItemWithRequest(ToDoRequest request)
        {
            this.Title = request.Title;
            this.IsCompleted = request.IsCompleted;
        }
    }

}
