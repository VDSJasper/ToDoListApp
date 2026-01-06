using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using ToDoListApp.Domain;

namespace ToDoListApp.Web.Models;

[BindProperties]
public class ToDoListDetailViewModel
{
    public ToDoList? List { get; }

    public Guid ListId { get; set; }

    [StringLength(20, MinimumLength = 4, ErrorMessage = "Minimum 4 letters")]
    [RegularExpression("[a-zA-Z]", ErrorMessage = "Enkel letters gebruiken")]
    [Required]
    public string NewItemDescription { get; set; }

    public ToDoListDetailViewModel()
    {
        NewItemDescription = string.Empty;
    }

    public ToDoListDetailViewModel(ToDoList? list)
    {
        List = list;
        ListId = list?.Id ?? Guid.Empty;
        NewItemDescription = string.Empty;
    }
}