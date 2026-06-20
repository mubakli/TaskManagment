using Bussiness.Concrete;
using Entities.DTOs;

namespace DevTaskManagement.Tests;

public class TaskValidatorTests
{
    private readonly TaskValidator _validator = new();

    [Fact]
    public void Validate_WhenTitleIsTooLong_ReturnsError()
    {
        var result = _validator.Validate(new CreateTaskDto { Title = new string('a', 121) });

        Assert.False(result.Success);
    }

    [Fact]
    public void Validate_WhenDescriptionIsTooLong_ReturnsError()
    {
        var result = _validator.Validate(new UpdateTaskDto
        {
            Title = "Geçerli",
            Description = new string('a', 1001)
        });

        Assert.False(result.Success);
    }

    [Fact]
    public void Validate_WhenFieldsAreValid_ReturnsSuccess()
    {
        var result = _validator.Validate(new CreateTaskDto
        {
            Title = "Geçerli",
            Description = "Geçerli açıklama"
        });

        Assert.True(result.Success);
    }
}
