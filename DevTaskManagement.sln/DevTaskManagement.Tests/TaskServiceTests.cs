using Bussiness.Concrete;
using Core.Time;
using DataAccess.Concrete;
using Entities.Concrete;
using Entities.DTOs;

namespace DevTaskManagement.Tests;

public class TaskServiceTests
{
    private static readonly DateTime FixedUtcNow = new(2026, 6, 20, 10, 0, 0, DateTimeKind.Utc);

    [Fact]
    public void Add_WithValidDto_TrimsAndStoresTask()
    {
        var service = CreateService();

        var result = service.Add(new CreateTaskDto
        {
            Title = "  Test yaz  ",
            Description = "  Servis davranışını doğrula  "
        });

        Assert.True(result.Success);
        Assert.NotNull(result.Data);
        Assert.Equal("Test yaz", result.Data!.Title);
        Assert.Equal("Servis davranışını doğrula", result.Data.Description);
        Assert.Single(service.GetAll().Data!);
    }

    [Fact]
    public void Add_WithWhitespaceTitle_ReturnsErrorAndDoesNotStoreTask()
    {
        var service = CreateService();

        var result = service.Add(new CreateTaskDto { Title = "   " });

        Assert.False(result.Success);
        Assert.Null(result.Data);
        Assert.Empty(service.GetAll().Data!);
    }

    [Fact]
    public void GetAll_WithCompletionFilter_ReturnsMatchingTasksOnly()
    {
        var service = CreateService(
            new TodoTask { Title = "Açık", IsCompleted = false },
            new TodoTask { Title = "Bitti", IsCompleted = true });

        var result = service.GetAll(isCompleted: true);

        var task = Assert.Single(result.Data!);
        Assert.Equal("Bitti", task.Title);
    }

    [Fact]
    public void GetById_WhenTaskDoesNotExist_ReturnsError()
    {
        var result = CreateService().GetById(Guid.NewGuid());

        Assert.False(result.Success);
        Assert.Null(result.Data);
    }

    [Fact]
    public void Update_WhenTaskExists_UpdatesFieldsAndTimestamp()
    {
        var existing = new TodoTask { Title = "Eski" };
        var service = CreateService(existing);

        var result = service.Update(existing.Id, new UpdateTaskDto
        {
            Title = "Yeni",
            Description = "Açıklama",
            IsCompleted = true
        });

        Assert.True(result.Success);
        Assert.NotNull(result.Data);
        Assert.Equal("Yeni", result.Data!.Title);
        Assert.True(result.Data.IsCompleted);
        Assert.Equal(FixedUtcNow, result.Data.UpdatedAt);
    }

    [Fact]
    public void Update_WhenTaskDoesNotExist_ReturnsError()
    {
        var result = CreateService().Update(Guid.NewGuid(), new UpdateTaskDto { Title = "Yeni" });

        Assert.False(result.Success);
        Assert.Null(result.Data);
    }

    [Fact]
    public void UpdateCompletion_ChangesOnlyCompletionStateAndTimestamp()
    {
        var existing = new TodoTask { Title = "Görev", Description = "Açıklama" };
        var service = CreateService(existing);

        var result = service.UpdateCompletion(existing.Id, true);

        Assert.True(result.Success);
        Assert.NotNull(result.Data);
        Assert.True(result.Data!.IsCompleted);
        Assert.Equal("Görev", result.Data.Title);
        Assert.Equal("Açıklama", result.Data.Description);
        Assert.Equal(FixedUtcNow, result.Data.UpdatedAt);
    }

    [Fact]
    public void Delete_WhenTaskExists_RemovesTask()
    {
        var existing = new TodoTask { Title = "Silinecek" };
        var service = CreateService(existing);

        var result = service.Delete(existing.Id);

        Assert.True(result.Success);
        Assert.Empty(service.GetAll().Data!);
    }

    [Fact]
    public void Delete_WhenTaskDoesNotExist_ReturnsError()
    {
        var result = CreateService().Delete(Guid.NewGuid());

        Assert.False(result.Success);
    }

    private static TaskService CreateService(params TodoTask[] tasks) =>
        new(
            new InMemoryTaskRepository(tasks),
            new TaskValidator(),
            new FakeClock(FixedUtcNow));

    private sealed class FakeClock(DateTime utcNow) : IClock
    {
        public DateTime UtcNow { get; } = utcNow;
    }
}
