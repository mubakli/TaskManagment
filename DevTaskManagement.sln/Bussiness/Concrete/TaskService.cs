using Bussiness.Abstract;
using Core.Results;
using Core.Time;
using DataAccess.Abstract;
using Entities.Concrete;
using Entities.DTOs;

namespace Bussiness.Concrete;

public class TaskService : ITaskService
{
    private readonly ITaskRepository _taskRepository;
    private readonly ITaskValidator _taskValidator;
    private readonly IClock _clock;

    public TaskService(ITaskRepository taskRepository, ITaskValidator taskValidator, IClock clock)
    {
        _taskRepository = taskRepository ?? throw new ArgumentNullException(nameof(taskRepository));
        _taskValidator = taskValidator ?? throw new ArgumentNullException(nameof(taskValidator));
        _clock = clock ?? throw new ArgumentNullException(nameof(clock));
    }

    public IDataResult<IReadOnlyList<TodoTask>> GetAll(bool? isCompleted = null)
    {
        var tasks = _taskRepository.GetAll();
        if (isCompleted.HasValue)
        {
            tasks = tasks.Where(task => task.IsCompleted == isCompleted.Value).ToList();
        }

        return new SuccessDataResult<IReadOnlyList<TodoTask>>(tasks);
    }

    public IDataResult<TodoTask> GetById(Guid id)
    {
        var task = _taskRepository.GetById(id);
        return task is null
            ? new ErrorDataResult<TodoTask>("Task bulunamadi.")
            : new SuccessDataResult<TodoTask>(task);
    }

    public IDataResult<TodoTask> Add(CreateTaskDto dto)
    {
        var validationResult = _taskValidator.Validate(dto);
        if (!validationResult.Success)
        {
            return new ErrorDataResult<TodoTask>(validationResult.Message);
        }

        var task = new TodoTask
        {
            Title = dto.Title.Trim(),
            Description = dto.Description?.Trim()
        };

        return new SuccessDataResult<TodoTask>(_taskRepository.Add(task), "Task olusturuldu.");
    }

    public IDataResult<TodoTask> Update(Guid id, UpdateTaskDto dto)
    {
        var validationResult = _taskValidator.Validate(dto);
        if (!validationResult.Success)
        {
            return new ErrorDataResult<TodoTask>(validationResult.Message);
        }

        var existingTask = _taskRepository.GetById(id);
        if (existingTask is null)
        {
            return new ErrorDataResult<TodoTask>("Task bulunamadi.");
        }

        existingTask.Title = dto.Title.Trim();
        existingTask.Description = dto.Description?.Trim();
        existingTask.IsCompleted = dto.IsCompleted;
        existingTask.UpdatedAt = _clock.UtcNow;

        if (!_taskRepository.Update(existingTask))
        {
            return new ErrorDataResult<TodoTask>("Task bulunamadı.");
        }
        return new SuccessDataResult<TodoTask>(existingTask, "Task guncellendi.");
    }

    public IDataResult<TodoTask> UpdateCompletion(Guid id, bool isCompleted)
    {
        var existingTask = _taskRepository.GetById(id);
        if (existingTask is null)
        {
            return new ErrorDataResult<TodoTask>("Task bulunamadi.");
        }

        existingTask.IsCompleted = isCompleted;
        existingTask.UpdatedAt = _clock.UtcNow;
        if (!_taskRepository.Update(existingTask))
        {
            return new ErrorDataResult<TodoTask>("Task bulunamadı.");
        }

        return new SuccessDataResult<TodoTask>(existingTask, "Task durumu guncellendi.");
    }

    public IResult Delete(Guid id)
    {
        return _taskRepository.Delete(id)
            ? new SuccessResult("Task silindi.")
            : new ErrorResult("Task bulunamadi.");
    }
}
