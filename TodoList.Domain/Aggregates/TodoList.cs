using TodoList.Domain.Repositories;
using TodoList.Domain.Interfaces;
using TodoList.Domain.Exceptions;

namespace TodoList.Domain.Aggregates
{
    public class TodoList : ITodoList
    {
        private readonly ITodoListRepository _repository;

        public TodoList(ITodoListRepository repository)
        {
            _repository = repository;
        }

        private TodoItem GetItem(int id)
        {
            var item = _repository.GetById(id);
            if (item == null)
            {
                throw new DomainException($"Todo item {id} not found.");
            }
            return item;
        }

        public void AddItem(int id, string title, string description, string category)
        {
            var validCategories = _repository.GetAllCategories();
            if (!validCategories.Contains(category))
            {
                throw new DomainException($"Category '{category}' not valid. Valid categories: {string.Join(", ", validCategories)}");
            }

            if (_repository.GetById(id) != null)
            {
                throw new DomainException($"A TodoItem with ID {id} already exist.");
            }

            var newItem = new TodoItem(id, title, description, category);
            _repository.Save(newItem);
        }

        public void UpdateItem(int id, string description)
        {
            var item = GetItem(id);
            item.UpdateDescription(description);
        }

        public void RemoveItem(int id)
        {
            var item = GetItem(id);

            if (item.CurrentProgress > 50M)
            {
                throw new DomainException($"No se puede borrar el item {id}. Progreso actual: {item.CurrentProgress:0}%.");
            }

            _repository.Delete(id);
        }

        public void RegisterProgression(int id, DateTime dateTime, decimal percent)
        {
            var item = GetItem(id);
            item.RegisterProgression(dateTime, percent);
        }

        public void PrintItems()
        {
            var orderedItems = _repository.GetAll().OrderBy(i => i.Id).ToList();

            Console.WriteLine("\n--- TODO ITEMS LIST ---");

            foreach (var item in orderedItems)
            {
                Console.WriteLine($"{item.Id}) {item.Title} - {item.Description} ({item.Category}) Completed:{item.IsCompleted}");

                decimal accumulatedPercent = 0M;

                foreach (var p in item.Progressions)
                {
                    accumulatedPercent += p.Percent;

                    int barLength = 50;
                    int fillCount = (int)Math.Round(accumulatedPercent / 100M * barLength);

                    string progressBar = new string('O', fillCount).PadRight(barLength, ' ');

                    Console.WriteLine($"{p.Date:M/d/yyyy hh:mm:ss tt} - {accumulatedPercent:0}% |{progressBar}|");
                }
            }
            Console.WriteLine("---------------------------\n");
        }
    }
}

