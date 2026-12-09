using Microsoft.AspNetCore.Identity;

namespace TodoListApp.WebApp.Models.Entities;

public class ApplicationUser : IdentityUser
{
    public ICollection<TodoList> OwnedLists { get; set; }
        = new List<TodoList>();

    public ICollection<TodoTask> AssignedTasks { get; set; }
        = new List<TodoTask>();

    public ICollection<Comment> Comments { get; set; }
        = new List<Comment>();

    public ICollection<TodoListAccess> SharedLists { get; set; }
        = new List<TodoListAccess>();
}