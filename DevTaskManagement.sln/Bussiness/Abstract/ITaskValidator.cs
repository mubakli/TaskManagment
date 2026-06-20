using Core.Results;
using Entities.DTOs;

namespace Bussiness.Abstract;

public interface ITaskValidator
{
    IResult Validate(CreateTaskDto dto);
    IResult Validate(UpdateTaskDto dto);
}
