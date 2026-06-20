using Core.Results;
using Entities.Concrete;
using Entities.DTOs;

namespace Bussiness.Abstract;

public interface ITaskService
{
    IDataResult<IReadOnlyList<TodoTask>> GetAll(bool? isCompleted = null);
    IDataResult<TodoTask> GetById(Guid id);
    IDataResult<TodoTask> Add(CreateTaskDto dto);
    IDataResult<TodoTask> Update(Guid id, UpdateTaskDto dto);
    IDataResult<TodoTask> UpdateCompletion(Guid id, bool isCompleted);
    IResult Delete(Guid id);
}
