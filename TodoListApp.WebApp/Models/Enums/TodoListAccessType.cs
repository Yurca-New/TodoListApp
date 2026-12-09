namespace TodoListApp.WebApp.Models.Enums;

/// <summary>Defines the access levels for a shared to-do list.</summary>
public enum TodoListAccessType
{
    /// <summary>Can view the shared list.</summary>
    Viewer = 0,

    /// <summary>Can edit the shared list.</summary>
    Editor = 1,
}
