using Bussiness.Abstract;
using Core.Results;
using Entities.DTOs;

namespace Bussiness.Concrete;

public sealed class TaskValidator : ITaskValidator
{
    private const int MaximumTitleLength = 120;
    private const int MaximumDescriptionLength = 1000;

    public IResult Validate(CreateTaskDto dto) =>
        Validate(dto.Title, dto.Description);

    public IResult Validate(UpdateTaskDto dto) =>
        Validate(dto.Title, dto.Description);

    private static IResult Validate(string title, string? description)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            return new ErrorResult("Başlık zorunludur.");
        }

        if (title.Trim().Length > MaximumTitleLength)
        {
            return new ErrorResult($"Başlık en fazla {MaximumTitleLength} karakter olabilir.");
        }

        if (description?.Trim().Length > MaximumDescriptionLength)
        {
            return new ErrorResult($"Açıklama en fazla {MaximumDescriptionLength} karakter olabilir.");
        }

        return new SuccessResult();
    }
}
