using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using TodoListApp.WebApp.Models.Entities;
using TodoListApp.WebApp.Models.ViewModels.Account;

namespace TodoListApp.WebApp.Controllers;

#pragma warning disable CA1515 // MVC discovers public controllers.

/// <summary>
/// Handles user authentication operations.
/// </summary>
[Authorize]
public class AccountController : Controller
{
    private readonly SignInManager<ApplicationUser> signInManager;

    private readonly ILogger<AccountController> logger;

    /// <summary>
    /// Initializes a new instance of the
    /// <see cref="AccountController"/> class.
    /// </summary>
    /// <param name="signInManager">
    /// The Identity sign-in manager.
    /// </param>
    /// <param name="logger">
    /// The controller logger.
    /// </param>
    public AccountController(
        SignInManager<ApplicationUser> signInManager,
        ILogger<AccountController> logger)
    {
        this.signInManager = signInManager;
        this.logger = logger;
    }

    /// <summary>
    /// Displays the login page.
    /// </summary>
    /// <param name="returnUrl">
    /// The requested local destination.
    /// </param>
    /// <returns>The login view or a redirect.</returns>
    [HttpGet]
    [AllowAnonymous]
    public IActionResult Login(string? returnUrl = null)
    {
        if (this.User.Identity?.IsAuthenticated == true)
        {
            return this.RedirectToLocal(returnUrl);
        }

        return this.View(new LoginViewModel
        {
            ReturnUrl = returnUrl,
        });
    }

    /// <summary>
    /// Authenticates a user using the submitted credentials.
    /// </summary>
    /// <param name="model">The login form data.</param>
    /// <returns>The login view or a redirect.</returns>
    [HttpPost]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    [ActionName("Login")]
    public async Task<IActionResult> LoginAsync(
        LoginViewModel model)
    {
        if (!this.ModelState.IsValid)
        {
            return this.View(model);
        }

        var result = await this.signInManager
            .PasswordSignInAsync(
                model.UserName,
                model.Password,
                model.RememberMe,
                lockoutOnFailure: true);

        if (result.Succeeded)
        {
            this.logger.LogInformation(
                "User signed in successfully.");

            return this.RedirectToLocal(model.ReturnUrl);
        }

        if (result.IsLockedOut)
        {
            this.logger.LogWarning(
                "A login attempt was blocked by account lockout.");
        }
        else
        {
            this.logger.LogWarning(
                "An unsuccessful login attempt occurred.");
        }

        this.ModelState.AddModelError(
            string.Empty,
            "Unable to sign in. Check your credentials or try again later.");

        return this.View(model);
    }

    /// <summary>
    /// Signs out the current user.
    /// </summary>
    /// <returns>A redirect to the login page.</returns>
    [HttpPost]
    [ValidateAntiForgeryToken]
    [ActionName("Logout")]
    public async Task<IActionResult> LogoutAsync()
    {
        await this.signInManager.SignOutAsync();

        this.logger.LogInformation(
            "User signed out successfully.");

        return this.RedirectToAction(nameof(Login));
    }

    /// <summary>
    /// Displays the access denied page.
    /// </summary>
    /// <returns>The access denied view.</returns>
    [HttpGet]
    public IActionResult AccessDenied()
    {
        this.Response.StatusCode =
            StatusCodes.Status403Forbidden;

        return this.View();
    }

    private IActionResult RedirectToLocal(
        string? returnUrl)
    {
        if (!string.IsNullOrEmpty(returnUrl)
            && this.Url.IsLocalUrl(returnUrl))
        {
            return this.LocalRedirect(returnUrl);
        }

        return this.RedirectToAction(
            "Index",
            "Home");
    }
}

#pragma warning restore CA1515