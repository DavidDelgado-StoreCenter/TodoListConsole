using TodoList.Domain;
using TodoList.Domain.Repositories;

namespace TodoList.Infrastructure.Repositories
{
    public class InMemoryTodoListRepository : ITodoListRepository
    {
        private readonly List<TodoItem> _items = new List<TodoItem>();

        private readonly List<string> _availableCategories = new List<string>
        {
            "Work", "Personal", "Study", "Health", "Finance"
        };

        public int GetNextId()
        {
            if (!_items.Any())
            {
                return 1;
            }

            return _items.Max(i => i.Id) + 1;
        }

        public List<string> GetAllCategories()
        {
            return _availableCategories;
        }

        public void Save(TodoItem item)
        {
            var existingItem = _items.FirstOrDefault(i => i.Id == item.Id);

            if (existingItem == null)
            {
                _items.Add(item);
            }
        }

        public TodoItem? GetById(int id)
        {
            return _items.FirstOrDefault(i => i.Id == id);
        }

        public void Delete(int id)
        {
            var item = _items.FirstOrDefault(i => i.Id == id);
            if (item != null)
                _items.Remove(item);
        }

        public List<TodoItem> GetAll()
        {
            return _items.ToList();
        }
    }
}