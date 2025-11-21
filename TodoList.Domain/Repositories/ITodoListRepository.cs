using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TodoList.Domain.Repositories
{
    public interface ITodoListRepository
    {
        int GetNextId();
        List<string> GetAllCategories();
        void Save(TodoItem item);
        TodoItem? GetById(int id);
        void Delete(int id);
        List<TodoItem> GetAll();
    }   
}
