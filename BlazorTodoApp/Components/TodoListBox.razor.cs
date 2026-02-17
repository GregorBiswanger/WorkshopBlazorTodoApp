using BlazorTodoApp.Entities;
using Microsoft.AspNetCore.Components;

namespace BlazorTodoApp.Components;

public partial class TodoListBox
{
    [Parameter, EditorRequired]
    public IReadOnlyList<Todo> TodoList { get; set; } = Array.Empty<Todo>();

    [Parameter] public EventCallback<Todo> OnEdit { get; set; }
    [Parameter] public EventCallback<Todo> OnDelete { get; set; }
    [Parameter] public EventCallback<(Todo todo, bool isDone)> OnDoneChanged { get; set; }
}
