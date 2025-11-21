using TodoList.Domain.Exceptions;
using TodoList.Domain.ValueObjects;

namespace TodoList.Domain
{
    public class TodoItem
    {
        private readonly List<Progression> _progressions = new List<Progression>();

        public int Id { get; }
        public string Title { get; private set; }
        public string Description { get; private set; }
        public string Category { get; }

        public IReadOnlyList<Progression> Progressions => _progressions.AsReadOnly();

        public decimal CurrentProgress => _progressions.Sum(p => p.Percent);

        public bool IsCompleted => CurrentProgress >= 100M;

        // Constructor para crear un nuevo TodoItem
        public TodoItem(int id, string title, string description, string category)
        {
            if (string.IsNullOrWhiteSpace(title))
                throw new DomainException("Item title is mandatory.");
            if (string.IsNullOrWhiteSpace(description))
                throw new DomainException("Item description is mandatory.");
            if (string.IsNullOrWhiteSpace(category))
                throw new DomainException("Item category is mandatory.");

            this.Id = id;
            this.Title = title;
            this.Description = description;
            this.Category = category;
        }

        public void UpdateDescription(string newDescription)
        {
            if (CurrentProgress > 50M)
            {
                throw new DomainException("An item with more than 50% completed cannot be updated.");
            }
            this.Description = newDescription;
        }

        public void RegisterProgression(DateTime date, decimal percent)
        {
            if (_progressions.Count != 0 && date <= _progressions.Max(p => p.Date))
            {
                throw new DomainException("The date of the new progression must be newer than the last registered.");
            }

            if (CurrentProgress + percent > 100M)
            {
                throw new DomainException($"The progression {percent}% excedes 100% of item total.");
            }

            var newProgression = new Progression(date, percent);
            _progressions.Add(newProgression);
        }
    }
}