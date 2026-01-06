using Microsoft.AspNetCore.Mvc;
using ToDoListApp.AppLogic;

namespace ToDoListApp.Web.Controllers.ViewComponents
{
    public class BadgeViewComponent : ViewComponent
    {
        private readonly IToDoItemRepository _toDoItemRepository;

        public BadgeViewComponent(IToDoItemRepository toDoItemRepository)
        {
            _toDoItemRepository = toDoItemRepository;
        }

        public IViewComponentResult Invoke() 
        {
            return View(_toDoItemRepository.GetTotalOfItemsThatAreNotDone());
        }
    }
}
