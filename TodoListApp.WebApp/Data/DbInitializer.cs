using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TodoListApp.WebApp.Models.Entities;
using TodoListApp.WebApp.Models.Enums;

namespace TodoListApp.WebApp.Data;

/// <summary>Populates a development database with sample users and lists.</summary>
internal static class DbInitializer
{
    private const string AliceId = "seed-alice";
    private const string BobId = "seed-bob";
    private const string CharlieId = "seed-charlie";

    /// <summary>Initializes the database with development test data.</summary>
    /// <param name="serviceProvider">The application service provider.</param>
    /// <param name="password">The initial password for development users.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    public static async Task InitializeAsync(
        IServiceProvider serviceProvider,
        string password)
    {
        await using var scope =
            serviceProvider.CreateAsyncScope();

        var context = scope.ServiceProvider
            .GetRequiredService<TodoListDbContext>();

        var userManager = scope.ServiceProvider
            .GetRequiredService<UserManager<ApplicationUser>>();

        var logger = scope.ServiceProvider
            .GetRequiredService<ILoggerFactory>()
            .CreateLogger(nameof(DbInitializer));

        await using var transaction =
            await context.Database.BeginTransactionAsync();

        var existingUsers = await context.Users.CountAsync(
            user => user.Id == AliceId
                || user.Id == BobId
                || user.Id == CharlieId);

        if (existingUsers == 3)
        {
            logger.LogInformation(
                "Database seeding has already been completed.");

            return;
        }

        if (existingUsers != 0)
        {
            throw new InvalidOperationException(
                "Incomplete seed data detected.");
        }

        var alice = await CreateUserAsync(
            userManager,
            AliceId,
            "seed.alice",
            "alice@example.test",
            password);

        var bob = await CreateUserAsync(
            userManager,
            BobId,
            "seed.bob",
            "bob@example.test",
            password);

        var charlie = await CreateUserAsync(
            userManager,
            CharlieId,
            "seed.charlie",
            "charlie@example.test",
            password);

        await SeedApplicationDataAsync(
            context, alice, bob, charlie);

        await transaction.CommitAsync();

        logger.LogInformation(
            "Database seeding completed successfully.");
    }

    private static async Task<ApplicationUser> CreateUserAsync(
        UserManager<ApplicationUser> userManager,
        string id,
        string userName,
        string email,
        string password)
    {
        var user = new ApplicationUser
        {
            Id = id,
            UserName = userName,
            Email = email,
            EmailConfirmed = true,
        };

        var result = await userManager.CreateAsync(
            user, password);

        if (!result.Succeeded)
        {
            var errors = string.Join(
                "; ",
                result.Errors.Select(error => error.Description));

            throw new InvalidOperationException(
                $"Cannot create user {userName}: {errors}");
        }

        return user;
    }

    private static async Task SeedApplicationDataAsync(
        TodoListDbContext context,
        ApplicationUser alice,
        ApplicationUser bob,
        ApplicationUser charlie)
    {
        var now = DateTime.UtcNow;

        var university = new TodoList
        {
            Title = "University",
            Description = "University assignments and projects.",
            OwnerId = alice.Id,
        };

        var work = new TodoList
        {
            Title = "Work",
            Description = "Work-related tasks.",
            OwnerId = bob.Id,
        };

        var personal = new TodoList
        {
            Title = "Personal",
            Description = "Personal tasks and daily activities.",
            OwnerId = charlie.Id,
        };

        context.TodoLists.AddRange(
            university, work, personal);

        var urgent = new Tag { Name = "Urgent" };
        var study = new Tag { Name = "Study" };
        var development = new Tag { Name = "Development" };

        context.Tags.AddRange(
            urgent, study, development);

        var sqlTask = CreateTask(
            university,
            alice,
            "Submit SQL homework",
            now,
            -3,
            TodoTaskStatus.NotStarted);

        var presentationTask = CreateTask(
            university,
            bob,
            "Prepare presentation",
            now,
            5,
            TodoTaskStatus.InProgress);

        var documentationTask = CreateTask(
            university,
            alice,
            "Read documentation",
            now,
            -1,
            TodoTaskStatus.Completed);

        var websiteTask = CreateTask(
            work,
            bob,
            "Update website",
            now,
            -2,
            TodoTaskStatus.NotStarted);

        var validationTask = CreateTask(
            work,
            alice,
            "Fix validation errors",
            now,
            4,
            TodoTaskStatus.InProgress);

        var reviewTask = CreateTask(
            work,
            bob,
            "Review pull request",
            now,
            -1,
            TodoTaskStatus.Completed);

        var groceriesTask = CreateTask(
            personal,
            charlie,
            "Buy groceries",
            now,
            -1,
            TodoTaskStatus.NotStarted);

        var cleaningTask = CreateTask(
            personal,
            charlie,
            "Clean apartment",
            now,
            2,
            TodoTaskStatus.InProgress);

        var bookTask = CreateTask(
            personal,
            charlie,
            "Read a book",
            now,
            -2,
            TodoTaskStatus.Completed);

        context.TodoTasks.AddRange(
            sqlTask,
            presentationTask,
            documentationTask,
            websiteTask,
            validationTask,
            reviewTask,
            groceriesTask,
            cleaningTask,
            bookTask);

        context.Comments.AddRange(
            new Comment
            {
                TodoTask = sqlTask,
                AuthorId = alice.Id,
                Text = "This assignment is overdue.",
            },
            new Comment
            {
                TodoTask = sqlTask,
                AuthorId = bob.Id,
                Text = "I can help with the SQL queries.",
            },
            new Comment
            {
                TodoTask = presentationTask,
                AuthorId = bob.Id,
                Text = "The presentation is in progress.",
            },
            new Comment
            {
                TodoTask = websiteTask,
                AuthorId = bob.Id,
                Text = "The website needs an update.",
            },
            new Comment
            {
                TodoTask = validationTask,
                AuthorId = alice.Id,
                Text = "Validation issues are being fixed.",
            },
            new Comment
            {
                TodoTask = bookTask,
                AuthorId = charlie.Id,
                Text = "The book is finished.",
            });

        context.TodoTaskTags.AddRange(
            new TodoTaskTag
            {
                TodoTask = sqlTask,
                Tag = urgent,
            },
            new TodoTaskTag
            {
                TodoTask = sqlTask,
                Tag = study,
            },
            new TodoTaskTag
            {
                TodoTask = presentationTask,
                Tag = study,
            },
            new TodoTaskTag
            {
                TodoTask = documentationTask,
                Tag = study,
            },
            new TodoTaskTag
            {
                TodoTask = websiteTask,
                Tag = development,
            },
            new TodoTaskTag
            {
                TodoTask = validationTask,
                Tag = urgent,
            },
            new TodoTaskTag
            {
                TodoTask = validationTask,
                Tag = development,
            },
            new TodoTaskTag
            {
                TodoTask = reviewTask,
                Tag = development,
            },
            new TodoTaskTag
            {
                TodoTask = groceriesTask,
                Tag = urgent,
            });

        context.TodoListAccesses.AddRange(
            new TodoListAccess
            {
                TodoList = university,
                UserId = bob.Id,
                AccessType = TodoListAccessType.Editor,
            },
            new TodoListAccess
            {
                TodoList = university,
                UserId = charlie.Id,
                AccessType = TodoListAccessType.Viewer,
            },
            new TodoListAccess
            {
                TodoList = work,
                UserId = alice.Id,
                AccessType = TodoListAccessType.Editor,
            });

        await context.SaveChangesAsync();
    }

    private static TodoTask CreateTask(
        TodoList list,
        ApplicationUser assignee,
        string title,
        DateTime now,
        int daysUntilDue,
        TodoTaskStatus status)
    {
        return new TodoTask
        {
            Title = title,
            Description = $"Development test task: {title}.",
            CreatedAt = now.AddDays(-7),
            DueDate = now.AddDays(daysUntilDue),
            Status = status,
            TodoList = list,
            AssigneeId = assignee.Id,
        };
    }
}
