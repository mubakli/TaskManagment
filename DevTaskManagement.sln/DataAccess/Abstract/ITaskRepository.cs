using Entities.Concrete;

namespace DataAccess.Abstract;

public interface ITaskRepository
{
    IReadOnlyList<TodoTask> GetAll();
    TodoTask? GetById(Guid id);
    TodoTask Add(TodoTask task);
    bool Update(TodoTask task);
    bool Delete(Guid id);
}
