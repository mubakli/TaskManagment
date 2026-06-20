using DataAccess.Concrete;
using Entities.Concrete;

namespace DevTaskManagement.Tests;

public class InMemoryTaskRepositoryTests
{
    [Fact]
    public void Add_StoresAndReturnsTask()
    {
        var repository = EmptyRepository();
        var task = new TodoTask { Title = "Görev" };

        var added = repository.Add(task);

        Assert.Equal(task.Id, added.Id);
        Assert.Equal(task.Title, repository.GetById(task.Id)!.Title);
    }

    [Fact]
    public void GetAll_ReturnsNewestTaskFirst()
    {
        var older = new TodoTask { Title = "Eski", CreatedAt = new DateTime(2026, 1, 1) };
        var newer = new TodoTask { Title = "Yeni", CreatedAt = new DateTime(2026, 1, 2) };
        var repository = new InMemoryTaskRepository([older, newer]);

        var result = repository.GetAll();

        Assert.Equal([newer.Id, older.Id], result.Select(task => task.Id));
    }

    [Fact]
    public void ReadResults_AreCopiesAndCannotMutateStoredState()
    {
        var original = new TodoTask { Title = "Orijinal" };
        var repository = new InMemoryTaskRepository([original]);

        var returned = repository.GetById(original.Id)!;
        returned.Title = "Dışarıdan değiştirildi";

        Assert.Equal("Orijinal", repository.GetById(original.Id)!.Title);
    }

    [Fact]
    public void Update_WhenTaskExists_ReplacesStoredTask()
    {
        var task = new TodoTask { Title = "Eski" };
        var repository = new InMemoryTaskRepository([task]);
        task.Title = "Yeni";

        var updated = repository.Update(task);

        Assert.True(updated);
        Assert.Equal("Yeni", repository.GetById(task.Id)!.Title);
    }

    [Fact]
    public void Update_WhenTaskDoesNotExist_ReturnsFalse()
    {
        Assert.False(EmptyRepository().Update(new TodoTask { Title = "Yok" }));
    }

    [Fact]
    public void Delete_WhenTaskExists_RemovesTask()
    {
        var task = new TodoTask { Title = "Silinecek" };
        var repository = new InMemoryTaskRepository([task]);

        var deleted = repository.Delete(task.Id);

        Assert.True(deleted);
        Assert.Null(repository.GetById(task.Id));
    }

    private static InMemoryTaskRepository EmptyRepository() => new([]);
}
