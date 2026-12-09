using Microsoft.AspNetCore.Identity;

namespace TodoListApp.WebApp.Models.Entities;

public class ApplicationUser : IdentityUser
{
    public ICollection<TodoList> OwnedLists { get; }
        = new List<TodoList>();

    public ICollection<TodoTask> AssignedTasks { get; }
        = new List<TodoTask>();

    public ICollection<Comment> Comments { get; }
        = new List<Comment>();

    public ICollection<TodoListAccess> SharedLists { get; }
        = new List<TodoListAccess>();
}