namespace BlazorTodoApp.Entities;

public sealed record Todo(Guid Id, string Text, bool IsDone);