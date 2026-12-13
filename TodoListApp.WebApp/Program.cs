using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TodoListApp.WebApp.Data;
using TodoListApp.WebApp.Models.Entities;
using TodoListApp.WebApp.Repositories;
using TodoListApp.WebApp.Repositories.Interfaces;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration
    .GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException(
        "Connection string 'DefaultConnection' not found.");

builder.Services.AddDbContext<TodoListDbContext>(options =>
    options.UseNpgsql(connectionString));

builder.Services
    .AddIdentity<ApplicationUser, IdentityRole>(options =>
    {
        options.Lockout.DefaultLockoutTimeSpan =
            TimeSpan.FromMinutes(5);

        options.Lockout.MaxFailedAccessAttempts = 5;

        options.Lockout.AllowedForNewUsers = true;
    })
    .AddEntityFrameworkStores<TodoListDbContext>()
    .AddDefaultTokenProviders();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";

    options.LogoutPath = "/Account/Logout";

    options.AccessDeniedPath = "/Account/AccessDenied";

    options.Cookie.Name = "TodoListApp.Auth";

    options.Cookie.HttpOnly = true;

    options.Cookie.SecurePolicy =
        CookieSecurePolicy.Always;

    options.Cookie.SameSite = SameSiteMode.Lax;

    options.ExpireTimeSpan = TimeSpan.FromDays(7);

    options.SlidingExpiration = true;
});

builder.Services.AddScoped<
    ITodoListRepository,
    TodoListRepository>();

builder.Services.AddControllersWithViews();

var app = builder.Build();

if (app.Environment.IsDevelopment()
    && app.Configuration.GetValue<bool>("SeedData:Enabled"))
{
    var seedPassword = app.Configuration["SeedData:Password"]
        ?? throw new InvalidOperationException(
            "SeedData:Password is not configured.");

    await DbInitializer.InitializeAsync(
        app.Services, seedPassword);
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");

    app.UseHsts();
}

if (app.Environment.IsDevelopment()
    && app.Configuration.GetValue<bool>(
        "RepositoryTest:Enabled"))
{
    await using var scope =
        app.Services.CreateAsyncScope();

    var repository = scope.ServiceProvider
        .GetRequiredService<ITodoListRepository>();

    const string ownerId = "seed-alice";

    var lists = await repository.GetByOwnerIdAsync(ownerId);

    Console.WriteLine("ALICE'S LISTS:");

    foreach (var list in lists)
    {
        Console.WriteLine(
            $"{list.Id}: {list.Title}");
    }

    var testList = new TodoList
    {
        Title = $"Repository test {Guid.NewGuid():N}",
        Description = "Temporary CRUD test.",
        OwnerId = ownerId,
    };

    await repository.AddAsync(testList);

    Console.WriteLine(
        $"CREATE: ID = {testList.Id}");

    try
    {
        var found = await repository.GetByIdAsync(
            testList.Id);

        if (found is null)
        {
            throw new InvalidOperationException(
                "READ failed.");
        }

        Console.WriteLine(
            $"READ: {found.Title}");

        found.Title = "Updated repository test";

        await repository.UpdateAsync(found);

        var updatedLists = await repository
            .GetByOwnerIdAsync(ownerId);

        var updated = updatedLists.Single(
            x => x.Id == testList.Id);

        if (updated.Title != "Updated repository test")
        {
            throw new InvalidOperationException(
                "UPDATE failed.");
        }

        Console.WriteLine(
            $"UPDATE: {updated.Title}");
    }
    finally
    {
        await repository.DeleteAsync(testList);
    }

    var deleted = await repository.GetByIdAsync(
        testList.Id);

    if (deleted is not null)
    {
        throw new InvalidOperationException(
            "DELETE failed.");
    }

    Console.WriteLine("DELETE: successful");
    Console.WriteLine("Repository CRUD test passed.");
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
