using TodoListApp.WebApp.Models.Entities;

namespace TodoListApp.WebApp.Repositories.Interfaces;

/// <summary>
/// Defines data access operations for to-do lists.
/// </summary>
public interface ITodoListRepository
{
    /// <summary>
    /// Gets all lists owned by the specified user.
    /// Returned entities are not tracked.
    /// </summary>
    /// <param name="ownerId">The owner's identifier.</param>
    /// <param name="cancellationToken">
    /// The operation cancellation token.
    /// </param>
    /// <returns>A collection of the user's lists.</returns>
    Task<IReadOnlyList<TodoList>> GetByOwnerIdAsync(
        string ownerId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Finds a list by its identifier.
    /// The returned entity is tracked.
    /// </summary>
    /// <param name="id">The list identifier.</param>
    /// <param name="cancellationToken">
    /// The operation cancellation token.
    /// </param>
    /// <returns>The list, or null if not found.</returns>
    Task<TodoList?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Adds and saves a new to-do list.
    /// </summary>
    /// <param name="todoList">The list to add.</param>
    /// <param name="cancellationToken">
    /// The operation cancellation token.
    /// </param>
    /// <returns>A task representing the operation.</returns>
    Task AddAsync(
        TodoList todoList,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Saves changes to an existing tracked list.
    /// </summary>
    /// <param name="todoList">The tracked list to update.</param>
    /// <param name="cancellationToken">
    /// The operation cancellation token.
    /// </param>
    /// <returns>A task representing the operation.</returns>
    Task UpdateAsync(
        TodoList todoList,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Deletes an existing tracked to-do list.
    /// </summary>
    /// <param name="todoList">The tracked list to delete.</param>
    /// <param name="cancellationToken">
    /// The operation cancellation token.
    /// </param>
    /// <returns>A task representing the operation.</returns>
    Task DeleteAsync(
        TodoList todoList,
        CancellationToken cancellationToken = default);
}