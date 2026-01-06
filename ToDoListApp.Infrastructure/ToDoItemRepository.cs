using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ToDoListApp.AppLogic;
using ToDoListApp.Domain;

namespace ToDoListApp.Infrastructure
{
    public class ToDoItemRepository : IToDoItemRepository
    {
        private readonly ToDoListContext _context;

        public ToDoItemRepository(ToDoListContext toDoListContext) 
        {
            _context = toDoListContext;
        }
        public int GetTotalOfItemsThatAreNotDone()
        {
            var notDoneQuery = from items in _context.Set<ToDoItem>()
                               where items.IsDone == false
                               select items;
            return notDoneQuery.Count();
        }
        public ToDoItem Update(Guid id, bool isDone) 
        {
            var updateQuery = from items in _context.Set<ToDoItem>()
                               where items.Id.Equals(id)
                               select items;
            ToDoItem item = (ToDoItem)updateQuery;
            item.IsDone = isDone;
            _context.SaveChanges();

            return item;
        }
    }
}
