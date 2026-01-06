namespace ToDoListApp.Domain.Tests;

[TestFixture]
public class ToDoItemTests
{
    [Test]
    public void CreateNew_ValidDescription_ShouldReturnNewItem_ThatIsNotDone_AndWithIdAndDescription()
    {
        ToDoItem toDoItem = ToDoItem.CreateNew("Valid description format");

        bool doneStatus = toDoItem.IsDone;
        bool idPresent = !toDoItem.Id.Equals(null);
        bool descriptionPresent = !toDoItem.Description.Equals(null);

        Assert.That(toDoItem, Is.Not.Null);
        Assert.That(doneStatus == false);
        Assert.That(idPresent == true);
        Assert.That(descriptionPresent == true);
    }

    [Test]
    public void CreateNew_DescriptionIsNullOrEmpty_ShouldThrowArgumentException()
    {
        Assert.That(() => ToDoItem.CreateNew(""), Throws.ArgumentException);
        Assert.That(() => ToDoItem.CreateNew(null), Throws.ArgumentException);
    }
}