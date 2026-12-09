namespace TodoListApp.WebApp.Models;

/// <summary>Provides request details for the error view.</summary>
internal sealed class ErrorViewModel
{
    /// <summary>Gets or sets the identifier of the failed request.</summary>
    public string? RequestId { get; set; }

    /// <summary>Gets a value indicating whether the request identifier is available.</summary>
    public bool ShowRequestId => !string.IsNullOrEmpty(this.RequestId);
}
