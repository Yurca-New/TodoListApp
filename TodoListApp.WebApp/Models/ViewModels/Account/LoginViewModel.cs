using System.ComponentModel.DataAnnotations;

namespace TodoListApp.WebApp.Models.ViewModels.Account;

/// <summary>
/// Represents the data required to sign in.
/// </summary>
public sealed class LoginViewModel
{
    /// <summary>
    /// Gets or sets the username.
    /// </summary>
    [Required]
    [StringLength(256)]
    [Display(Name = "Username")]
    public string UserName { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the user's password.
    /// </summary>
    [Required]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets whether to remember the user.
    /// </summary>
    [Display(Name = "Remember me")]
    public bool RememberMe { get; set; }

    /// <summary>
    /// Gets or sets the local return URL.
    /// </summary>
    public string? ReturnUrl { get; set; }
}