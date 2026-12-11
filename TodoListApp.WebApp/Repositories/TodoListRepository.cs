using Microsoft.EntityFrameworkCore;
using TodoListApp.WebApp.Data;
using TodoListApp.WebApp.Models.Entities;
using TodoListApp.WebApp.Repositories.Interfaces;

namespace TodoListApp.WebApp.Repositories;

/// <summary>
/// Implements to-do list data access using Entity Framework Core.
/// </summary>
internal sealed class TodoListRepository : ITodoListRepository
{
    private readonly TodoListDbContext context;

    /// <summary>
    /// Initializes a new instance of the
    /// <see cref="TodoListRepository"/> class.
    /// </summary>
    /// <param name="context">The database context.</param>
    public TodoListRepository(TodoListDbContext context)
    {
        this.context = context;
    }

    /// <inheritdoc/>
    public async Task<IReadOnlyList<TodoList>> GetByOwnerIdAsync(
        string ownerId,
        CancellationToken cancellationToken = default)
    {
        return await this.context.TodoLists
            .AsNoTracking()
            .Where(x => x.OwnerId == ownerId)
            .OrderBy(x => x.Title)
            .ThenBy(x => x.Id)
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<TodoList?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        return await this.context.TodoLists
            .AsTracking()
            .SingleOrDefaultAsync(
                x => x.Id == id,
                cancellationToken);
    }

    /// <inheritdoc/>
    public async Task AddAsync(
        TodoList todoList,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(todoList);

        this.context.TodoLists.Add(todoList);

        await this.context.SaveChangesAsync(
            cancellationToken);
    }

    /// <inheritdoc/>
    public async Task UpdateAsync(
        TodoList todoList,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(todoList);

        this.EnsureTracked(todoList);

        await this.context.SaveChangesAsync(
            cancellationToken);
    }

    /// <inheritdoc/>
    public async Task DeleteAsync(
        TodoList todoList,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(todoList);

        this.EnsureTracked(todoList);

        this.context.TodoLists.Remove(todoList);

        await this.context.SaveChangesAsync(
            cancellationToken);
    }

    private void EnsureTracked(TodoList todoList)
    {
        var state = this.context.Entry(todoList).State;

        if (state is not
            (EntityState.Unchanged or EntityState.Modified))
        {
            throw new InvalidOperationException(
                "The to-do list must be an existing tracked entity.");
        }
    }
}