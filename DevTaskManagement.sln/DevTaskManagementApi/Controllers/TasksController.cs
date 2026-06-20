using Bussiness.Abstract;
using Entities.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace DevTaskManagementApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TasksController : ControllerBase
{
    private readonly ITaskService _taskService;

    public TasksController(ITaskService taskService)
    {
        _taskService = taskService;
    }

    [HttpGet]
    public IActionResult GetAll([FromQuery] bool? isCompleted)
    {
        var result = _taskService.GetAll(isCompleted);
        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public IActionResult GetById(Guid id)
    {
        var result = _taskService.GetById(id);
        return result.Success ? Ok(result) : NotFound(result);
    }

    [HttpPost]
    public IActionResult Add(CreateTaskDto dto)
    {
        var result = _taskService.Add(dto);
        return result.Success ? CreatedAtAction(nameof(GetById), new { id = result.Data!.Id }, result) : BadRequest(result);
    }

    [HttpPut("{id:guid}")]
    public IActionResult Update(Guid id, UpdateTaskDto dto)
    {
        var result = _taskService.Update(id, dto);
        return result.Success ? Ok(result) : NotFound(result);
    }

    [HttpPatch("{id:guid}/completion")]
    public IActionResult UpdateCompletion(Guid id, UpdateTaskCompletionDto dto)
    {
        var result = _taskService.UpdateCompletion(id, dto.IsCompleted);
        return result.Success ? Ok(result) : NotFound(result);
    }

    [HttpDelete("{id:guid}")]
    public IActionResult Delete(Guid id)
    {
        var result = _taskService.Delete(id);
        return result.Success ? NoContent() : NotFound(result);
    }
}
