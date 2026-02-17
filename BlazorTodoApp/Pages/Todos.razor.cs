using System.ComponentModel.DataAnnotations;
using BlazorTodoApp.Entities;
using Microsoft.AspNetCore.Components.Forms;

namespace BlazorTodoApp.Pages;

public partial class Todos
{
    public TodoForm Form { get; set; } = new();
    public EditContext EditFormContext { get; set; } = default!;

    public string LabelText { get; set; } = "Neue Todo:";

    public bool IsEditing { get; set; } = false;

    public Todo EditTodo { get; set; }

    public List<Todo> TodoList { get; set; } = new();

    protected override void OnInitialized()
    {
        EditFormContext = new EditContext(Form);
    }

    public void HandleValidSubmit()
    {
        if (IsEditing)
        {
            TodoList = TodoList
            .Select(t => t.Id == EditTodo.Id ? t with { Text = Form.TodoText } : t)
            .ToList();

            CancelEdit();
        }
        else
        {
            TodoList.Add(new Todo(Guid.NewGuid(), Form.TodoText, false));
            Form.TodoText = "";
        }
    }

    public void DeleteTodo(Todo todo)
    {
        TodoList.Remove(todo);
    }

    public void BeginEdit(Todo todo)
    {
        IsEditing = true;
        LabelText = "Todo bearbeiten:";
        EditTodo = todo;
        Form.TodoText = todo.Text;
        EditFormContext.MarkAsUnmodified();
    }

    public void CancelEdit()
    {
        IsEditing = false;
        LabelText = "Neue Todo:";
        Form.TodoText = string.Empty;
        EditFormContext.MarkAsUnmodified();
    }

    public Task SetDone((Todo Todo, bool IsDone) args)
    {
        TodoList = TodoList
        .Select(t => t.Id == args.Todo.Id ? t with { IsDone = args.IsDone } : t)
        .ToList();

        return Task.CompletedTask;
    }

    public class TodoForm
    {
        [Required(ErrorMessage = "Bitte gib ein Todo text ein.")]
        [StringLength(80, MinimumLength = 2, ErrorMessage = "2-80 Zeichen.")]
        public string TodoText { get; set; } = string.Empty;
    }
}
