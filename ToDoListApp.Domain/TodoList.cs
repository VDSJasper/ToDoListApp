namespace ToDoListApp.Domain;

public class ToDoList
{
    public Guid Id { get; private set; } // private set for EF (EF can set properties with a private setter)

    public string Title { get; set; }

    public IList<ToDoItem> Items { get; set; }

    private ToDoList(Guid id, string title) // EF can use constructors of which the parameter names match the property names
    {
        Id = id;
        Title = title;
        Items = new List<ToDoItem>();
    }

    public static ToDoList CreateNew(string title)
    {
        if (title == null) { throw new ArgumentException(); }
        else if (title.Length == 0) { throw new ArgumentException(); }
        else 
        {         
        ToDoList toDoList = new ToDoList(new Guid(), title);
        return toDoList;
        }
    }
}