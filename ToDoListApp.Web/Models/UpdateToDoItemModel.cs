using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ToDoListApp.Web.Models;

[BindProperties]
public class UpdateToDoItemModel
{
    public bool IsDone { get; set; }
}