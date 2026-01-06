using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using ToDoListApp.AppLogic;
using ToDoListApp.Domain;

namespace ToDoListApp.Infrastructure
{
    public class ToDoListRepository : IToDoListRepository
    {
        private readonly ToDoListContext _context;

        public ToDoListRepository(ToDoListContext toDoListContext) 
        {
            _context = toDoListContext;
        }
        public IList<ToDoList> Find(string? titleFilter) 
        {
            if (!string.IsNullOrWhiteSpace(titleFilter)) 
            {
                var toDoListFilterQuery = from lists in _context.ToDoLists
                                          where lists.Title.Contains(titleFilter)
                                          select lists;
                return toDoListFilterQuery.ToList();
            }
            else 
            {
                var toDoListFilterQuery = _context.ToDoLists;
                return toDoListFilterQuery.ToList();
            }
                                            
        }
        public ToDoList? GetById(Guid id) 
        {
            return _context.ToDoLists
                .Include(l => l.Items)
                .FirstOrDefault(l => l.Id == id);

        }
        public ToDoList AddNew(string title) 
        {
            ToDoList toDoList = ToDoList.CreateNew(title);
            _context.ToDoLists.Add(toDoList);
            _context.SaveChanges();
            return toDoList;
            
        }
        public void AddItemToExistingList(Guid listId, string itemDescription) 
        {
            ToDoItem toDoItem = ToDoItem.CreateNew(itemDescription);
            GetById(listId).Items.Add(toDoItem);
            _context.SaveChanges();
        }
    }
}
