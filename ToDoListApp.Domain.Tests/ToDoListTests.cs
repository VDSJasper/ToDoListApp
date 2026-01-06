namespace ToDoListApp.Domain.Tests;

[TestFixture]
public class ToDoListTests
{
    [Test]
    public void CreateNew_ValidTitle_ShouldReturnNewListWithIdAndTitle()
    {
        ToDoList toDoList = ToDoList.CreateNew("Task title");

        bool idPresent = !toDoList.Id.Equals(null);
        bool titlePresent = !toDoList.Title.Equals(null);

        Assert.That(toDoList, Is.Not.Null);
        Assert.That(titlePresent);
        Assert.That(idPresent);
    }

    [Test]
    public void CreateNew_TitleIsNullOrEmpty_ShouldThrowArgumentException()
    {
        Assert.That(() => ToDoList.CreateNew(""), Throws.ArgumentException);
        Assert.That(() => ToDoList.CreateNew(null), Throws.ArgumentException);
    }
}