using Microsoft.AspNetCore.Identity;

namespace TodoListApp.WebApp.Models.Entities;

/// <summary>Represents an Identity user who can own lists, receive tasks, and comment.</summary>
public class ApplicationUser : IdentityUser
{
    /// <summary>Gets the lists owned by this user.</summary>
    public ICollection<TodoList> OwnedLists { get; }
        = new List<TodoList>();

    /// <summary>Gets the tasks assigned to this user.</summary>
    public ICollection<TodoTask> AssignedTasks { get; }
        = new List<TodoTask>();

    /// <summary>Gets the related comments.</summary>
    public ICollection<Comment> Comments { get; }
        = new List<Comment>();

    /// <summary>Gets the access grants for lists shared with this user.</summary>
    public ICollection<TodoListAccess> SharedLists { get; }
        = new List<TodoListAccess>();
}
