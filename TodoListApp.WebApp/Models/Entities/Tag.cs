namespace TodoListApp.WebApp.Models.Entities;

public class Tag
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public ICollection<TodoTaskTag> TodoTaskTags { get; }
        = new List<TodoTaskTag>();
}