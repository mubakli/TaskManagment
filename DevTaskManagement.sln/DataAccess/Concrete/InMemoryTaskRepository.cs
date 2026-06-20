using DataAccess.Abstract;
using Entities.Concrete;

namespace DataAccess.Concrete;

public class InMemoryTaskRepository : ITaskRepository
{
    private readonly object _lock = new();
    private readonly List<TodoTask> _tasks;

    public InMemoryTaskRepository()
        : this(
        [
            new TodoTask
            {
                Title = "ASP.NET kurulumu",
                Description = "Katmanli baslangic projesini calistir.",
                IsCompleted = false
            }
        ])
    {
    }

    public InMemoryTaskRepository(IEnumerable<TodoTask> initialTasks)
    {
        ArgumentNullException.ThrowIfNull(initialTasks);
        _tasks = initialTasks.Select(Clone).ToList();
    }

    public IReadOnlyList<TodoTask> GetAll()
    {
        lock (_lock)
        {
            return _tasks
                .OrderByDescending(task => task.CreatedAt)
                .Select(Clone)
                .ToList();
        }
    }

    public TodoTask? GetById(Guid id)
    {
        lock (_lock)
        {
            var task = _tasks.FirstOrDefault(task => task.Id == id);
            return task is null ? null : Clone(task);
        }
    }

    public TodoTask Add(TodoTask task)
    {
        lock (_lock)
        {
            var storedTask = Clone(task);
            _tasks.Add(storedTask);
            return Clone(storedTask);
        }
    }

    public bool Update(TodoTask task)
    {
        lock (_lock)
        {
            var index = _tasks.FindIndex(current => current.Id == task.Id);
            if (index < 0)
            {
                return false;
            }

            _tasks[index] = Clone(task);
            return true;
        }
    }

    public bool Delete(Guid id)
    {
        lock (_lock)
        {
            var index = _tasks.FindIndex(task => task.Id == id);
            if (index < 0)
            {
                return false;
            }

            _tasks.RemoveAt(index);
            return true;
        }
    }

    private static TodoTask Clone(TodoTask task) => new()
    {
        Id = task.Id,
        Title = task.Title,
        Description = task.Description,
        IsCompleted = task.IsCompleted,
        CreatedAt = task.CreatedAt,
        UpdatedAt = task.UpdatedAt
    };
}
