using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using TodoListApp.WebApp.Models.Entities;
using TodoListApp.WebApp.Models.Enums;

namespace TodoListApp.WebApp.Data;

#pragma warning disable CA1515 // Keep the DbContext publicly accessible for tooling and callers.

/// <summary>Provides access to to-do list and ASP.NET Core Identity data.</summary>
public class TodoListDbContext : IdentityDbContext<ApplicationUser>
#pragma warning restore CA1515
{
    /// <summary>Initializes a new instance of the <see cref="TodoListDbContext"/> class.</summary>
    /// <param name="options">The database context configuration.</param>
    public TodoListDbContext(DbContextOptions<TodoListDbContext> options)
        : base(options)
    {
    }

    /// <summary>Gets or sets the set of to-do lists.</summary>
    public DbSet<TodoList> TodoLists { get; set; } = null!;

    /// <summary>Gets or sets the set of tasks.</summary>
    public DbSet<TodoTask> TodoTasks { get; set; } = null!;

    /// <summary>Gets or sets the set of tags.</summary>
    public DbSet<Tag> Tags { get; set; } = null!;

    /// <summary>Gets or sets the related comments.</summary>
    public DbSet<Comment> Comments { get; set; } = null!;

    /// <summary>Gets or sets the associations between tasks and tags.</summary>
    public DbSet<TodoTaskTag> TodoTaskTags { get; set; } = null!;

    /// <summary>Gets or sets the set of list access grants.</summary>
    public DbSet<TodoListAccess> TodoListAccesses { get; set; } = null!;

    /// <inheritdoc/>
    protected override void OnModelCreating(
        ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.Entity<TodoList>()
            .HasOne(x => x.Owner)
            .WithMany(x => x.OwnedLists)
            .HasForeignKey(x => x.OwnerId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.Entity<TodoTask>()
            .HasOne(x => x.TodoList)
            .WithMany(x => x.Tasks)
            .HasForeignKey(x => x.TodoListId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.Entity<TodoTask>()
            .HasOne(x => x.Assignee)
            .WithMany(x => x.AssignedTasks)
            .HasForeignKey(x => x.AssigneeId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.Entity<TodoTask>()
            .Property(x => x.Title)
            .IsRequired()
            .HasMaxLength(200);
        builder.Entity<TodoTaskTag>()
            .HasKey(x => new
            {
                x.TodoTaskId,
                x.TagId
            });
        builder.Entity<TodoTaskTag>()
            .HasOne(x => x.TodoTask)
            .WithMany(x => x.TodoTaskTags)
            .HasForeignKey(x => x.TodoTaskId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.Entity<TodoTaskTag>()
            .HasOne(x => x.Tag)
            .WithMany(x => x.TodoTaskTags)
            .HasForeignKey(x => x.TagId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.Entity<TodoListAccess>()
            .HasKey(x => new
            {
                x.TodoListId,
                x.UserId
            });
        builder.Entity<TodoListAccess>()
            .HasOne(x => x.TodoList)
            .WithMany(x => x.SharedAccess)
            .HasForeignKey(x => x.TodoListId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.Entity<TodoListAccess>()
            .HasOne(x => x.User)
            .WithMany(x => x.SharedLists)
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.Entity<Comment>()
            .HasOne(x => x.TodoTask)
            .WithMany(x => x.Comments)
            .HasForeignKey(x => x.TodoTaskId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.Entity<TodoList>()
            .Property(x => x.Title)
            .IsRequired()
            .HasMaxLength(200);
        builder.Entity<Comment>()
            .HasOne(x => x.Author)
            .WithMany(x => x.Comments)
            .HasForeignKey(x => x.AuthorId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.Entity<Comment>()
            .Property(x => x.Text)
            .IsRequired()
            .HasMaxLength(2000);
        builder.Entity<Tag>()
            .Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(100);
        builder.Entity<TodoListAccess>()
            .Property(x => x.AccessType)
            .IsRequired()
            .HasDefaultValue(TodoListAccessType.Viewer);
    }
}
