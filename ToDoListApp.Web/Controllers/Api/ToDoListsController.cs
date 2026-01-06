using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using ToDoListApp.AppLogic;
using ToDoListApp.Domain;
using ToDoListApp.Web.Models;

namespace ToDoListApp.Web.Controllers.Api
{
    [Route("/api/todolists")]
    [ApiController]
    public class ToDoListsController : ControllerBase
    {
        private readonly IToDoItemRepository _itemRepository;
        private readonly IToDoListRepository _listRepository;

        public ToDoListsController(IToDoListRepository toDoListRepository, IToDoItemRepository itemRepository) 
        {
            _itemRepository = itemRepository;
            _listRepository = toDoListRepository;
        }

        [HttpGet("{id:guid}")]
        public IActionResult GetListWithItemsById(Guid id)
        {
            try
            {
                ToDoList? list = _listRepository.GetById(id);
                return Ok(list);
            }
            catch (ArgumentException) 
            {
                return NotFound();
            }
        }

        [HttpPost]
        public IActionResult AddNewList([FromBody] JsonElement body) 
        {
            string description = body.GetProperty("description").GetString();
            ToDoList list = _listRepository.AddNew(description);
            return Created(list.Id.ToString(), list); 
        }

        [HttpPut("items/{id:guid}")]
        public IActionResult EditItemDoneStatus(Guid id, bool status) 
        { 
            ToDoItem item = _itemRepository.Update(id, status);
            return Ok(item);
        }

    }
}
