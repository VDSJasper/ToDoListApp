using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ToDoListApp.Web.Models;

[BindProperties]
public class AddNewToDoListModel : PageModel
{
    [Required, MinLength(4)]
    public string Title { get; set; } = null!;
}