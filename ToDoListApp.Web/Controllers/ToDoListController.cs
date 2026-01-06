using Microsoft.AspNetCore.Mvc;
using ToDoListApp.AppLogic;
using ToDoListApp.Domain;
using ToDoListApp.Infrastructure;
using ToDoListApp.Web.Models;

namespace ToDoListApp.Web.Controllers
{
    [Route("[controller]/[action]/{id:guid?}")]
    public class ToDoListController : Controller
    {
        private readonly IToDoListRepository _toDoListRepository;
        private readonly IToDoItemRepository _toDoItemRepository;

        public ToDoListController(IToDoListRepository toDoListRepository, IToDoItemRepository toDoItemRepository) 
        {
            _toDoItemRepository = toDoItemRepository;
            _toDoListRepository = toDoListRepository;
        }

        [HttpGet]
        public IActionResult Search()
        { 
            return View(new ToDoListSearchViewModel());
        }

        [HttpPost]
        public IActionResult Search(string titleFilter) 
        {
            IList<ToDoList> foundToDoLists = _toDoListRepository.Find(titleFilter);

            ToDoListSearchViewModel viewModel = new ToDoListSearchViewModel();
            viewModel.TitleFilter = titleFilter;
            viewModel.ToDoLists = foundToDoLists;

            return View(viewModel);
        }

        [HttpGet]
        public IActionResult Detail(Guid id) 
        {
            ToDoList? toDoList = _toDoListRepository.GetById(id);

            if (toDoList == null)
            {
                return RedirectToAction("Index", "Home");
            }

            ToDoListDetailViewModel viewModel = new ToDoListDetailViewModel(toDoList);

            return View(viewModel);           
        }

        [HttpPost]
        public IActionResult Detail(ToDoListDetailViewModel toDoListDetailViewModel)
        {
            if (ModelState.IsValid)
            {             
            _toDoListRepository.AddItemToExistingList(
                toDoListDetailViewModel.ListId, 
                toDoListDetailViewModel.NewItemDescription);
            }

            return RedirectToAction(nameof(Detail), new { id = toDoListDetailViewModel.ListId });
        }


        public IActionResult Error()
        {
            return View(new ErrorViewModel());
        }
    }
}
