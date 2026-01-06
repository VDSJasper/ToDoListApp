using System.ComponentModel.DataAnnotations;

namespace ToDoListApp.Domain;

public class ToDoItem
{
    public Guid Id { get; private set; } // private set for EF (EF can set properties with a private setter)

    public string Description { get; private set; } // private set for EF (EF can set properties with a private setter)

    public bool IsDone { get; set; }

    private ToDoItem() // private constructor for EF
    {
        Id = Guid.Empty;
        Description = string.Empty;
        IsDone = false;
    }

    public static ToDoItem CreateNew(string description)
    {
        if (description == null) { throw new ArgumentException(); }
        else if (description.Length == 0) { throw new ArgumentException(); }
        else
        {
            ToDoItem toDoItem = new ToDoItem();
            toDoItem.Description = description;
            toDoItem.Id = new Guid();
            return toDoItem;
        }
    }
}